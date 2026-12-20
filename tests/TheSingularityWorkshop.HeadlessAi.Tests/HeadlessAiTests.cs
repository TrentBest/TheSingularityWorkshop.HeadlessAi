using System.Net;
using TheSingularityWorkshop.HeadlessAi;
using Xunit;

namespace TheSingularityWorkshop.HeadlessAi.Tests;

public sealed class HeadlessAiTests
{
    [Fact]
    public void Input_RejectsContentAboveTheContractLimit()
    {
        Assert.Throws<ArgumentException>(() =>
            new HeadlessAiInput(new string('x', HeadlessAiInput.MaxContentCharacters + 1)));
    }

    [Fact]
    public void Input_CopiesAndBoundsMetadata()
    {
        var metadata = new Dictionary<string, string> { ["source"] = "host" };
        var input = new HeadlessAiInput("task", metadata);
        metadata["source"] = "changed";
        Assert.Equal("host", input.Metadata["source"]);
        Assert.Throws<NotSupportedException>(() =>
            ((IDictionary<string, string>)input.Metadata)["source"] = "mutated");
        Assert.Throws<ArgumentException>(() => new HeadlessAiInput("task",
            Enumerable.Range(0, HeadlessAiInput.MaxMetadataEntries + 1)
                .ToDictionary(i => $"key-{i}", _ => "value")));
        Assert.Throws<ArgumentException>(() => new HeadlessAiInput("task",
            new Dictionary<string, string> { ["source"] = new string('x', HeadlessAiInput.MaxMetadataValueCharacters + 1) }));

        var copy = input with { Content = "updated" };
        Assert.Equal("updated", copy.Content);
        Assert.Equal("host", copy.Metadata["source"]);
        Assert.Throws<ArgumentException>(() => input with
        {
            Content = new string('x', HeadlessAiInput.MaxContentCharacters + 1)
        });
        var replacementMetadata = new Dictionary<string, string> { ["origin"] = "copied" };
        var metadataCopy = input with { Metadata = replacementMetadata };
        replacementMetadata["origin"] = "mutated";
        Assert.Equal("copied", metadataCopy.Metadata["origin"]);
    }

    [Fact]
    public void Profile_BoundsConfigurationAndResponseResources()
    {
        Assert.Throws<ArgumentException>(() => new HeadlessAiProfile(
            new string('x', HeadlessAiProfile.MaxIdCharacters + 1), new Uri("https://example.test")));
        Assert.Throws<ArgumentException>(() => new HeadlessAiProfile("long-uri",
            new Uri("https://example.test/" + new string('x', HeadlessAiProfile.MaxEndpointCharacters))));
        Assert.Throws<ArgumentException>(() => new HeadlessAiProfile("userinfo", new Uri("https://user:pass@example.test")));
        Assert.Throws<ArgumentException>(() => new HeadlessAiProfile("fragment", new Uri("https://example.test/path#fragment")));
        Assert.Throws<ArgumentException>(() => new HeadlessAiProfile("headers", new Uri("https://example.test"),
            headers: Enumerable.Range(0, HeadlessAiProfile.MaxHeaders + 1).ToDictionary(i => $"x-{i}", _ => "v")));
        Assert.Throws<ArgumentException>(() => new HeadlessAiProfile("settings", new Uri("https://example.test"),
            settings: new Dictionary<string, string> { ["model"] = new string('x', HeadlessAiProfile.MaxConfigurationValueCharacters + 1) }));
        Assert.Throws<ArgumentOutOfRangeException>(() => new HeadlessAiProfile("response", new Uri("https://example.test"),
            maxResponseBytes: HeadlessAiProfile.MaxResponseBytesLimit + 1));
        Assert.Throws<ArgumentException>(() => new HeadlessAiProfile("duplicate", new Uri("https://example.test"),
            headers: new Dictionary<string, string> { ["X-Key"] = "one", ["x-key"] = "two" }));
    }

    [Theory]
    [InlineData("https://example.test/invoke?api_key=secret")]
    [InlineData("https://example.test/invoke?accessToken=secret")]
    [InlineData("https://example.test/invoke?x-amz-signature=secret")]
    [InlineData("https://example.test/invoke?%61ccess_token=secret")]
    [InlineData("https://example.test/invoke?client.secret=secret")]
    [InlineData("https://example.test/invoke?key=secret")]
    [InlineData("https://example.test/invoke?api%252Ekey=secret")]
    [InlineData("https://example.test/invoke?x-api-key=secret")]
    [InlineData("https://example.test/invoke?x-goog-api-key=secret")]
    [InlineData("https://example.test/invoke?Ocp-Apim-Subscription-Key=secret")]
    [InlineData("https://example.test/invoke?subscription_key=secret")]
    [InlineData("https://example.test/invoke?x-amz-security-token=secret")]
    [InlineData("https://example.test/invoke?access%252Btoken=secret")]
    [InlineData("https://example.test/invoke?%2561pi%255Fkey=secret")]
    [InlineData("https://example.test/invoke?x-amz-%2573ignature=secret")]
    public void Profile_RejectsCredentialBearingQueryParameters(string endpoint)
    {
        Assert.Throws<ArgumentException>(() => new HeadlessAiProfile("credential-query", new Uri(endpoint)));
    }

    [Fact]
    public void Profile_RejectsExcessivelyNestedCredentialQueryEncoding()
    {
        var encodedName = "api%2Ekey";
        for (var i = 0; i < 9; i++)
            encodedName = Uri.EscapeDataString(encodedName);

        var endpoint = new Uri($"https://example.test/invoke?{encodedName}=secret");
        Assert.Throws<ArgumentException>(() => new HeadlessAiProfile("nested-credential-query", endpoint));
    }

    [Fact]
    public void Profile_AllowsOrdinaryEndpointQueryParameters()
    {
        var profile = new HeadlessAiProfile("query", new Uri("https://example.test/invoke?region=west&version=2"));

        Assert.Equal("?region=west&version=2", profile.Endpoint.Query);
    }

    [Fact]
    public void Profile_RequiresHttpsUnlessExplicitlyOverridden()
    {
        Assert.Throws<ArgumentException>(() => new HeadlessAiProfile("test", new Uri("http://example.test")));
        var local = new HeadlessAiProfile("local", new Uri("http://localhost:8080"), allowInsecureHttp: true);
        Assert.Equal("local", local.Id);
    }


    [Fact]
    public void Profile_CopiesProviderSettingsIntoReadOnlyConfiguration()
    {
        var settings = new Dictionary<string, string> { ["model"] = "model-a" };
        var profile = new HeadlessAiProfile("fixture", new Uri("https://example.test"), settings: settings);
        settings["model"] = "model-b";

        Assert.Equal("model-a", profile.Settings["model"]);
        Assert.Throws<NotSupportedException>(() =>
            ((IDictionary<string, string>)profile.Settings)["model"] = "model-c");
    }

    [Fact]
    public void Profile_RejectsZeroTimeout()
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new HeadlessAiProfile("test", new Uri("https://example.test"), timeout: TimeSpan.Zero));
    }


    [Fact]
    public void Template_CreatesMultipleAgentsFromOneConfiguration()
    {
        using var client = new HttpClient(new StubHandler((_, _) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("ok") })));
        var profile = new HeadlessAiProfile("shared-profile", new Uri("https://example.test"));
        var template = new HeadlessAiAgentTemplate(profile, new RawTextHeadlessAiAdapter());

        var first = template.CreateAgent(client);
        var second = template.CreateAgent(client);

        Assert.NotSame(first, second);
        Assert.Equal(first.ProfileId, second.ProfileId);
        Assert.Equal(first.AdapterId, second.AdapterId);
    }

    [Fact]
    public void Output_SnapshotsAndBoundsMetadata()
    {
        var metadata = new Dictionary<string, string> { ["total_tokens"] = "15" };
        var output = new HeadlessAiOutput("answer", HttpStatusCode.OK, "text/plain", metadata);
        metadata["total_tokens"] = "99";
        Assert.Equal("15", output.Metadata!["total_tokens"]);
        Assert.Throws<NotSupportedException>(() =>
            ((IDictionary<string, string>)output.Metadata!)["total_tokens"] = "changed");
        Assert.Throws<ArgumentException>(() => new HeadlessAiOutput("answer", HttpStatusCode.OK, "text/plain",
            Enumerable.Range(0, HeadlessAiOutput.MaxMetadataEntries + 1).ToDictionary(i => $"key-{i}", _ => "v")));
        Assert.Throws<ArgumentException>(() => new HeadlessAiOutput("answer", HttpStatusCode.OK, "text/plain",
            new Dictionary<string, string> { ["usage"] = new string('x', HeadlessAiOutput.MaxMetadataValueCharacters + 1) }));
        Assert.Throws<ArgumentException>(() => new HeadlessAiOutput("answer", HttpStatusCode.OK, "text/plain\nunsafe"));
        Assert.Throws<ArgumentNullException>(() => new HeadlessAiOutput(null!, HttpStatusCode.OK, null));

        var aggregate = Enumerable.Range(0, HeadlessAiOutput.MaxTotalMetadataValueCharacters / HeadlessAiOutput.MaxMetadataValueCharacters + 1)
            .ToDictionary(i => $"metric-{i}", _ => new string('x', HeadlessAiOutput.MaxMetadataValueCharacters));
        Assert.Throws<ArgumentException>(() => new HeadlessAiOutput("answer", HttpStatusCode.OK, "text/plain", aggregate));

        var copy = output with { Metadata = new Dictionary<string, string> { ["total_tokens"] = "20" } };
        Assert.Equal("20", copy.Metadata!["total_tokens"]);
        Assert.Equal("15", output.Metadata["total_tokens"]);
    }

    [Fact]
    public async Task Agent_RejectsNullAdapterOutput()
    {
        using var client = new HttpClient(new StubHandler((_, _) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("ok") })));
        var adapter = new DelegateHeadlessAiAdapter("null-output",
            (_, _) => new HttpRequestMessage(HttpMethod.Post, new Uri("https://example.test")),
            (_, _) => ValueTask.FromResult<HeadlessAiOutput>(null!));
        var agent = new HeadlessAiAgent(client,
            new HeadlessAiProfile("fixture", new Uri("https://example.test")), adapter);

        await Assert.ThrowsAsync<InvalidDataException>(() => agent.SendAsync(new HeadlessAiInput("task")));
    }

    [Fact]
    public async Task Agent_UsesInjectedTransportAndNormalizesOutput()
    {
        using var client = new HttpClient(new StubHandler((request, _) =>
        {
            Assert.Equal(HttpMethod.Post, request.Method);
            Assert.Equal("https://example.test/invoke", request.RequestUri!.ToString());
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("reply") });
        }));
        var profile = new HeadlessAiProfile("fixture", new Uri("https://example.test/invoke"));
        var agent = new HeadlessAiAgent(client, profile, new RawTextHeadlessAiAdapter());
        var output = await agent.SendAsync(new HeadlessAiInput("prompt"));
        Assert.Equal("reply", output.Content);
        Assert.Equal(HttpStatusCode.OK, output.StatusCode);
    }

    [Fact]
    public async Task DelegateAdapter_AllowsEndpointSpecificRequestAndResponseMapping()
    {
        using var client = new HttpClient(new StubHandler(async (request, _) =>
        {
            Assert.Equal("https://example.test/provider", request.RequestUri!.ToString());
            Assert.Equal(HttpMethod.Post, request.Method);
            Assert.Equal("application/custom+json", request.Content!.Headers.ContentType!.MediaType);
            Assert.Equal("{\"task\":\"compress\"}", await request.Content.ReadAsStringAsync());
            return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("{\"result\":\"done\"}") };
        }));
        var adapter = new DelegateHeadlessAiAdapter(
            "fixture-json",
            (_, input) => new HttpRequestMessage(HttpMethod.Put, "https://ignored.invalid")
            {
                Content = new StringContent("{\"task\":\"" + input.Content + "\"}", System.Text.Encoding.UTF8, "application/custom+json")
            },
            async (response, token) =>
            {
                var body = await response.Content.ReadAsStringAsync(token);
                var value = System.Text.Json.JsonDocument.Parse(body).RootElement.GetProperty("result").GetString()!;
                return new HeadlessAiOutput(value, response.StatusCode, response.Content.Headers.ContentType?.MediaType);
            });
        var profile = new HeadlessAiProfile("fixture", new Uri("https://example.test/provider"), method: HttpMethod.Post);
        var agent = new HeadlessAiAgent(client, profile, adapter);

        var output = await agent.SendAsync(new HeadlessAiInput("compress"));

        Assert.Equal("done", output.Content);
    }


    [Fact]
    public async Task Agent_ResolvesRequestHeadersAtInvocationTime()
    {
        using var client = new HttpClient(new StubHandler((request, _) =>
        {
            Assert.Equal("rotated-token", request.Headers.GetValues("Authorization").Single());
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("ok") });
        }));
        var agent = new HeadlessAiAgent(client,
            new HeadlessAiProfile("fixture", new Uri("https://example.test"),
                headers: new Dictionary<string, string> { ["Authorization"] = "old-token" }),
            new RawTextHeadlessAiAdapter(),
            new FixedHeaderProvider());

        var output = await agent.SendAsync(new HeadlessAiInput("prompt"));

        Assert.Equal("ok", output.Content);
    }


    [Fact]
    public async Task Agent_ConvertsProfileTimeoutToTimeoutException()
    {
        using var client = new HttpClient(new StubHandler(async (_, token) =>
        {
            await Task.Delay(Timeout.InfiniteTimeSpan, token);
            return new HttpResponseMessage(HttpStatusCode.OK);
        }));
        var agent = new HeadlessAiAgent(client,
            new HeadlessAiProfile("fixture", new Uri("https://example.test"), timeout: TimeSpan.FromMilliseconds(100)),
            new RawTextHeadlessAiAdapter());

        await Assert.ThrowsAsync<TimeoutException>(() => agent.SendAsync(new HeadlessAiInput("prompt")));
    }

    [Fact]
    public async Task Agent_DoesNotMisreportHttpClientTimeoutAsProfileTimeout()
    {
        using var client = new HttpClient(new StubHandler(async (_, token) =>
        {
            await Task.Delay(Timeout.InfiniteTimeSpan, token);
            return new HttpResponseMessage(HttpStatusCode.OK);
        }))
        {
            Timeout = TimeSpan.FromMilliseconds(50)
        };
        var agent = new HeadlessAiAgent(client,
            new HeadlessAiProfile("fixture", new Uri("https://example.test"), timeout: TimeSpan.FromSeconds(5)),
            new RawTextHeadlessAiAdapter());

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => agent.SendAsync(new HeadlessAiInput("prompt")));
    }

    [Fact]
    public async Task Agent_PreservesCallerCancellation()
    {
        using var client = new HttpClient(new StubHandler(async (_, token) =>
        {
            await Task.Delay(Timeout.InfiniteTimeSpan, token);
            return new HttpResponseMessage(HttpStatusCode.OK);
        }));
        var agent = new HeadlessAiAgent(client,
            new HeadlessAiProfile("fixture", new Uri("https://example.test"), timeout: TimeSpan.FromSeconds(10)),
            new RawTextHeadlessAiAdapter());
        using var cancellation = new CancellationTokenSource(TimeSpan.FromMilliseconds(30));

        await Assert.ThrowsAnyAsync<OperationCanceledException>(
            () => agent.SendAsync(new HeadlessAiInput("prompt"), cancellation.Token));
    }

    [Fact]
    public async Task Agent_RejectsResponseBodiesOverProfileLimit()
    {
        using var client = new HttpClient(new StubHandler((_, _) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("123456789")
            })));
        var profile = new HeadlessAiProfile("fixture", new Uri("https://example.test"), maxResponseBytes: 4);
        var agent = new HeadlessAiAgent(client, profile, new RawTextHeadlessAiAdapter());

        await Assert.ThrowsAsync<InvalidDataException>(() => agent.SendAsync(new HeadlessAiInput("prompt")));
    }

    [Fact]
    public async Task Agent_ReportsNonSuccessStatusAndBoundsTheResponseExcerpt()
    {
        using var client = new HttpClient(new StubHandler((_, _) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.TooManyRequests)
            {
                Content = new StringContent(new string('x', 3000))
            })));
        var agent = new HeadlessAiAgent(client,
            new HeadlessAiProfile("fixture", new Uri("https://example.test/invoke")),
            new RawTextHeadlessAiAdapter());

        var error = await Assert.ThrowsAsync<HeadlessAiHttpException>(
            () => agent.SendAsync(new HeadlessAiInput("prompt")));

        Assert.Equal("fixture", error.ProfileId);
        Assert.Equal(HttpStatusCode.TooManyRequests, error.StatusCode);
        Assert.Equal(2048, error.ResponseExcerpt.Length);
        Assert.All(error.ResponseExcerpt, character => Assert.Equal('x', character));
    }

    private sealed class FixedHeaderProvider : IHeadlessAiRequestHeaderProvider
    {
        public ValueTask<IReadOnlyDictionary<string, string>> GetHeadersAsync(
            HeadlessAiProfile profile, CancellationToken cancellationToken = default)
            => ValueTask.FromResult<IReadOnlyDictionary<string, string>>(
                new Dictionary<string, string> { ["Authorization"] = "rotated-token" });
    }

    private sealed class DictionaryHeaderProvider(IReadOnlyDictionary<string, string> headers) : IHeadlessAiRequestHeaderProvider
    {
        public ValueTask<IReadOnlyDictionary<string, string>> GetHeadersAsync(
            HeadlessAiProfile profile, CancellationToken cancellationToken = default)
            => ValueTask.FromResult(headers);
    }

    [Fact]
    public async Task Agent_BoundsDynamicHeaderProviderOutput()
    {
        using var client = new HttpClient(new StubHandler((_, _) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("unexpected") })));
        var headers = Enumerable.Range(0, HeadlessAiProfile.MaxHeaders + 1)
            .ToDictionary(index => $"x-header-{index}", _ => "value");
        var agent = new HeadlessAiAgent(client,
            new HeadlessAiProfile("fixture", new Uri("https://example.test")),
            new RawTextHeadlessAiAdapter(), new DictionaryHeaderProvider(headers));

        await Assert.ThrowsAsync<InvalidOperationException>(() => agent.SendAsync(new HeadlessAiInput("task")));
    }

    [Fact]
    public async Task Agent_RejectsNewlinesInDynamicHeaderValues()
    {
        using var client = new HttpClient(new StubHandler((_, _) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("unexpected") })));
        var headers = new Dictionary<string, string> { ["Authorization"] = "Bearer token\r\nX-Injected: true" };
        var agent = new HeadlessAiAgent(client,
            new HeadlessAiProfile("fixture", new Uri("https://example.test")),
            new RawTextHeadlessAiAdapter(), new DictionaryHeaderProvider(headers));

        await Assert.ThrowsAsync<InvalidOperationException>(() => agent.SendAsync(new HeadlessAiInput("task")));
    }


    [Theory]
    [InlineData("Host")]
    [InlineData("Content-Length")]
    [InlineData("Transfer-Encoding")]
    [InlineData("Connection")]
    [InlineData("Proxy-Authorization")]
    [InlineData("Upgrade")]
    public async Task Agent_RejectsTransportControlledProfileHeaders(string headerName)
    {
        var handlerInvoked = false;
        using var client = new HttpClient(new StubHandler((_, _) =>
        {
            handlerInvoked = true;
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("unexpected") });
        }));
        var profile = new HeadlessAiProfile("fixture", new Uri("https://example.test"),
            headers: new Dictionary<string, string> { [headerName] = "attacker-controlled" });
        var agent = new HeadlessAiAgent(client, profile, new RawTextHeadlessAiAdapter());

        var error = await Assert.ThrowsAsync<InvalidOperationException>(
            () => agent.SendAsync(new HeadlessAiInput("task")));

        Assert.Contains("transport-controlled", error.Message, StringComparison.OrdinalIgnoreCase);
        Assert.False(handlerInvoked);
    }

    [Theory]
    [InlineData("Host")]
    [InlineData("Content-Length")]
    [InlineData("Transfer-Encoding")]
    [InlineData("Connection")]
    [InlineData("Proxy-Authorization")]
    [InlineData("Upgrade")]
    public async Task Agent_RejectsTransportControlledDynamicHeaders(string headerName)
    {
        var handlerInvoked = false;
        using var client = new HttpClient(new StubHandler((_, _) =>
        {
            handlerInvoked = true;
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent("unexpected") });
        }));
        var agent = new HeadlessAiAgent(client,
            new HeadlessAiProfile("fixture", new Uri("https://example.test")),
            new RawTextHeadlessAiAdapter(),
            new DictionaryHeaderProvider(new Dictionary<string, string> { [headerName] = "attacker-controlled" }));

        var error = await Assert.ThrowsAsync<InvalidOperationException>(
            () => agent.SendAsync(new HeadlessAiInput("task")));

        Assert.Contains("transport-controlled", error.Message, StringComparison.OrdinalIgnoreCase);
        Assert.False(handlerInvoked);
    }

    [Fact]
    public async Task JsonAdapter_MapsProviderSpecificRequestAndResponse()
    {
        using var client = new HttpClient(new StubHandler(async (request, _) =>
        {
            Assert.Equal("https://example.test/json", request.RequestUri!.ToString());
            Assert.Equal("application/json", request.Content!.Headers.ContentType!.MediaType);
            using var body = System.Text.Json.JsonDocument.Parse(await request.Content.ReadAsStringAsync());
            Assert.Equal("model-z", body.RootElement.GetProperty("model").GetString());
            Assert.Equal("task", body.RootElement.GetProperty("input").GetString());
            return new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("{\"output\":\"mapped\",\"usage\":{\"total_tokens\":17}}",
                    System.Text.Encoding.UTF8, "application/json")
            };
        }));
        var adapter = new JsonHeadlessAiAdapter(
            "fixture-json",
            (profile, input) => new System.Text.Json.Nodes.JsonObject
            {
                ["model"] = profile.Settings["model"],
                ["input"] = input.Content
            },
            root => root.GetProperty("output").GetString()!,
            root => new Dictionary<string, string>
            {
                ["total_tokens"] = root.GetProperty("usage").GetProperty("total_tokens").GetInt32().ToString()
            });
        var profile = new HeadlessAiProfile("fixture", new Uri("https://example.test/json"),
            settings: new Dictionary<string, string> { ["model"] = "model-z" });
        var agent = new HeadlessAiAgent(client, profile, adapter);

        var output = await agent.SendAsync(new HeadlessAiInput("task"));

        Assert.Equal("mapped", output.Content);
        Assert.Equal("17", output.Metadata!["total_tokens"]);
    }

    [Fact]
    public async Task Agent_PreservesTransportFailures()
    {
        using var client = new HttpClient(new StubHandler((_, _) =>
            Task.FromException<HttpResponseMessage>(new HttpRequestException("network unavailable"))));
        var agent = new HeadlessAiAgent(client,
            new HeadlessAiProfile("fixture", new Uri("https://example.test")),
            new RawTextHeadlessAiAdapter());

        var error = await Assert.ThrowsAsync<HttpRequestException>(
            () => agent.SendAsync(new HeadlessAiInput("task")));

        Assert.Equal("network unavailable", error.Message);
    }

    [Fact]
    public async Task Agent_BoundsHttpErrorExcerpt()
    {
        using var client = new HttpClient(new StubHandler((_, _) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.BadRequest)
            {
                Content = new StringContent(new string('x', 3000))
            })));
        var agent = new HeadlessAiAgent(client,
            new HeadlessAiProfile("fixture", new Uri("https://example.test")),
            new RawTextHeadlessAiAdapter());
        var exception = await Assert.ThrowsAsync<HeadlessAiHttpException>(
            () => agent.SendAsync(new HeadlessAiInput("prompt")));
        Assert.Equal(2048, exception.ResponseExcerpt.Length);
        Assert.Equal(HttpStatusCode.BadRequest, exception.StatusCode);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    public void Profile_RejectsNonPositiveResponseLimit(int maxResponseBytes)
    {
        Assert.Throws<ArgumentOutOfRangeException>(() =>
            new HeadlessAiProfile("test", new Uri("https://example.test"), maxResponseBytes: maxResponseBytes));
    }

    [Fact]
    public void Profile_RejectsRelativeEndpointUri()
    {
        var endpoint = new Uri("/invoke", UriKind.Relative);

        Assert.Throws<ArgumentException>(() => new HeadlessAiProfile("test", endpoint));
    }

    [Fact]
    public void Profile_AllowsExplicitInfiniteTimeout()
    {
        var profile = new HeadlessAiProfile(
            "test",
            new Uri("https://example.test"),
            timeout: System.Threading.Timeout.InfiniteTimeSpan);

        Assert.Equal(System.Threading.Timeout.InfiniteTimeSpan, profile.Timeout);
    }

    private sealed class StubHandler(
        Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> send) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
            => send(request, cancellationToken);
    }
}
