using System.Net;
using System.Net.Http.Headers;
using TheSingularityWorkshop.HeadlessAi;
using Xunit;

namespace TheSingularityWorkshop.HeadlessAi.Tests;

public sealed class HeadlessAiInvocationDiagnosticTests
{
    [Fact]
    public async Task Agent_ReportsContentFreeSuccessDiagnostic()
    {
        var observer = new RecordingDiagnostics();
        using var client = new HttpClient(new StubHandler((_, _) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("response-secret")
            })));
        var agent = new HeadlessAiAgent(client,
            new HeadlessAiProfile("diagnostic-profile", new Uri("https://example.test")),
            new RawTextHeadlessAiAdapter(), diagnostics: observer);

        var output = await agent.SendAsync(new HeadlessAiInput("prompt-secret"));

        var diagnostic = Assert.Single(observer.Diagnostics);
        Assert.Equal("response-secret", output.Content);
        Assert.NotEqual(Guid.Empty, diagnostic.CorrelationId);
        Assert.Equal("diagnostic-profile", diagnostic.ProfileId);
        Assert.Equal("raw-text", diagnostic.AdapterId);
        Assert.Equal(HeadlessAiInvocationOutcome.Succeeded, diagnostic.Outcome);
        Assert.Equal(HttpStatusCode.OK, diagnostic.StatusCode);
        Assert.Null(diagnostic.ErrorCode);
        Assert.True(diagnostic.Duration >= TimeSpan.Zero);
    }

    [Fact]
    public async Task Agent_ReportsHttpFailureWithoutCopyingResponseExcerptIntoDiagnostic()
    {
        var observer = new RecordingDiagnostics();
        using var client = new HttpClient(new StubHandler((_, _) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.TooManyRequests)
            {
                Content = new StringContent("provider-secret-response")
            })));
        var agent = new HeadlessAiAgent(client,
            new HeadlessAiProfile("diagnostic-profile", new Uri("https://example.test")),
            new RawTextHeadlessAiAdapter(), diagnostics: observer);

        var exception = await Assert.ThrowsAsync<HeadlessAiHttpException>(() =>
            agent.SendAsync(new HeadlessAiInput("prompt-secret")));

        var diagnostic = Assert.Single(observer.Diagnostics);
        Assert.Equal("provider-secret-response", exception.ResponseExcerpt);
        Assert.Equal(HeadlessAiInvocationOutcome.HttpError, diagnostic.Outcome);
        Assert.Equal(HttpStatusCode.TooManyRequests, diagnostic.StatusCode);
        Assert.Equal("http_error", diagnostic.ErrorCode);
        Assert.DoesNotContain("secret", diagnostic.ToString(), StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Agent_PreservesRetryAfterAsHostOwnedGuidanceWithoutRetrying()
    {
        var requestCount = 0;
        using var client = new HttpClient(new StubHandler((_, _) =>
        {
            requestCount++;
            var response = new HttpResponseMessage(HttpStatusCode.TooManyRequests)
            {
                Content = new StringContent("rate limited")
            };
            response.Headers.RetryAfter = new RetryConditionHeaderValue(TimeSpan.FromSeconds(17));
            return Task.FromResult(response);
        }));
        var agent = new HeadlessAiAgent(client,
            new HeadlessAiProfile("rate-limit-profile", new Uri("https://example.test")),
            new RawTextHeadlessAiAdapter());

        var exception = await Assert.ThrowsAsync<HeadlessAiHttpException>(() =>
            agent.SendAsync(new HeadlessAiInput("task")));

        Assert.Equal(TimeSpan.FromSeconds(17), exception.RetryAfter?.Delta);
        Assert.Null(exception.RetryAfter?.Date);
        Assert.Equal(1, requestCount);
    }

    [Fact]
    public async Task Agent_PreservesRetryAfterHttpDateAsHostOwnedGuidanceWithoutRetrying()
    {
        var requestCount = 0;
        var retryDate = new DateTimeOffset(2030, 1, 2, 3, 4, 5, TimeSpan.Zero);
        using var client = new HttpClient(new StubHandler((_, _) =>
        {
            requestCount++;
            var response = new HttpResponseMessage(HttpStatusCode.TooManyRequests)
            {
                Content = new StringContent("rate limited")
            };
            response.Headers.RetryAfter = new RetryConditionHeaderValue(retryDate);
            return Task.FromResult(response);
        }));
        var agent = new HeadlessAiAgent(client,
            new HeadlessAiProfile("rate-limit-date-profile", new Uri("https://example.test")),
            new RawTextHeadlessAiAdapter());

        var exception = await Assert.ThrowsAsync<HeadlessAiHttpException>(() =>
            agent.SendAsync(new HeadlessAiInput("task")));

        Assert.Equal(retryDate, exception.RetryAfter?.Date);
        Assert.Null(exception.RetryAfter?.Delta);
        Assert.Equal(1, requestCount);
    }

    [Fact]
    public async Task Agent_ReportsProviderResponseFailureWithStableCode()
    {
        var observer = new RecordingDiagnostics();
        using var client = new HttpClient(new StubHandler((_, _) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("not-json")
            })));
        var adapter = new JsonHeadlessAiAdapter("json-fixture", (_, _) => new System.Text.Json.Nodes.JsonObject(), _ => "reply");
        var agent = new HeadlessAiAgent(client,
            new HeadlessAiProfile("diagnostic-profile", new Uri("https://example.test")),
            adapter, diagnostics: observer);

        var exception = await Assert.ThrowsAsync<HeadlessAiProviderResponseException>(() =>
            agent.SendAsync(new HeadlessAiInput("prompt-secret")));

        var diagnostic = Assert.Single(observer.Diagnostics);
        Assert.Equal(HeadlessAiProviderResponseException.MalformedJsonErrorCode, exception.ErrorCode);
        Assert.Equal(HeadlessAiInvocationOutcome.ProviderResponseError, diagnostic.Outcome);
        Assert.Equal(HeadlessAiProviderResponseException.MalformedJsonErrorCode, diagnostic.ErrorCode);
        Assert.Equal(HttpStatusCode.OK, diagnostic.StatusCode);
    }

    [Fact]
    public async Task Agent_DistinguishesProfileTimeoutFromCallerCancellation()
    {
        var timeoutObserver = new RecordingDiagnostics();
        using var timeoutClient = new HttpClient(new StubHandler(async (_, token) =>
        {
            await Task.Delay(Timeout.InfiniteTimeSpan, token);
            return new HttpResponseMessage(HttpStatusCode.OK);
        }));
        var timeoutAgent = new HeadlessAiAgent(timeoutClient,
            new HeadlessAiProfile("timeout-profile", new Uri("https://example.test"), timeout: TimeSpan.FromMilliseconds(25)),
            new RawTextHeadlessAiAdapter(), diagnostics: timeoutObserver);

        await Assert.ThrowsAsync<TimeoutException>(() => timeoutAgent.SendAsync(new HeadlessAiInput("task")));
        Assert.Equal(HeadlessAiInvocationOutcome.TimedOut, Assert.Single(timeoutObserver.Diagnostics).Outcome);

        var callerObserver = new RecordingDiagnostics();
        using var callerClient = new HttpClient(new StubHandler(async (_, token) =>
        {
            await Task.Delay(Timeout.InfiniteTimeSpan, token);
            return new HttpResponseMessage(HttpStatusCode.OK);
        }));
        var callerAgent = new HeadlessAiAgent(callerClient,
            new HeadlessAiProfile("caller-profile", new Uri("https://example.test")),
            new RawTextHeadlessAiAdapter(), diagnostics: callerObserver);
        using var cancellation = new CancellationTokenSource();
        cancellation.Cancel();

        await Assert.ThrowsAnyAsync<OperationCanceledException>(() =>
            callerAgent.SendAsync(new HeadlessAiInput("task"), cancellation.Token));
        Assert.Equal(HeadlessAiInvocationOutcome.Cancelled, Assert.Single(callerObserver.Diagnostics).Outcome);
    }

    [Fact]
    public async Task Agent_ReportsTransportFailureWithoutExceptionText()
    {
        var observer = new RecordingDiagnostics();
        using var client = new HttpClient(new StubHandler((_, _) =>
            throw new HttpRequestException("sensitive transport detail")));
        var agent = new HeadlessAiAgent(client,
            new HeadlessAiProfile("transport-profile", new Uri("https://example.test")),
            new RawTextHeadlessAiAdapter(), diagnostics: observer);

        await Assert.ThrowsAsync<HttpRequestException>(() => agent.SendAsync(new HeadlessAiInput("task")));

        var diagnostic = Assert.Single(observer.Diagnostics);
        Assert.Equal(HeadlessAiInvocationOutcome.TransportError, diagnostic.Outcome);
        Assert.Equal("transport_error", diagnostic.ErrorCode);
        Assert.DoesNotContain("sensitive", diagnostic.ToString(), StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task Agent_DiagnosticsObserverFailureDoesNotReplaceSuccessfulOutput()
    {
        using var client = new HttpClient(new StubHandler((_, _) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("ok")
            })));
        var agent = new HeadlessAiAgent(client,
            new HeadlessAiProfile("diagnostic-profile", new Uri("https://example.test")),
            new RawTextHeadlessAiAdapter(), diagnostics: new ThrowingDiagnostics());

        var output = await agent.SendAsync(new HeadlessAiInput("task"));

        Assert.Equal("ok", output.Content);
    }

    private sealed class RecordingDiagnostics : IHeadlessAiDiagnostics
    {
        public List<HeadlessAiInvocationDiagnostic> Diagnostics { get; } = [];

        public void OnInvocationCompleted(HeadlessAiInvocationDiagnostic diagnostic)
            => Diagnostics.Add(diagnostic);
    }

    private sealed class ThrowingDiagnostics : IHeadlessAiDiagnostics
    {
        public void OnInvocationCompleted(HeadlessAiInvocationDiagnostic diagnostic)
            => throw new InvalidOperationException("observer failure");
    }

    private sealed class StubHandler(Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> send)
        : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            => send(request, cancellationToken);
    }
}
