using System.Net;
using System.Net.Http.Headers;
using System.Text;
using TheSingularityWorkshop.HeadlessAi;

// This sample uses a deterministic in-memory HTTP handler. It makes no network calls,
// needs no provider credentials, and demonstrates one successful invocation plus one
// explicit HTTP failure. HeadlessAi never retries the failed request.
const string completedResponse = """
{
  "id": "resp_fake_001",
  "model": "fake-model",
  "status": "completed",
  "output": [
    {
      "type": "message",
      "status": "completed",
      "content": [
        { "type": "output_text", "text": "The fake provider completed the request." }
      ]
    }
  ]
}
""";

var profile = new HeadlessAiProfile(
    id: "offline-demo",
    endpoint: new Uri("https://fake-provider.invalid/v1/responses"),
    settings: new Dictionary<string, string> { ["model"] = "fake-model" });

var successHandler = new FakeProviderHandler(HttpStatusCode.OK, completedResponse);
using (var successClient = new HttpClient(successHandler))
{
    var agent = new HeadlessAiAgentTemplate(profile, new OpenAiResponsesAdapter())
        .CreateAgent(successClient);
    var output = await agent.SendAsync(new HeadlessAiInput("Demonstrate a successful provider turn."));
    Console.WriteLine($"SUCCESS: {output.Content}");
    Console.WriteLine($"HTTP attempts: {successHandler.RequestCount}");
}

var failureHandler = new FakeProviderHandler(
    HttpStatusCode.TooManyRequests,
    """{"error":{"message":"Synthetic rate limit for the offline example."}}""",
    retryAfter: TimeSpan.FromSeconds(30));
using (var failureClient = new HttpClient(failureHandler))
{
    var agent = new HeadlessAiAgentTemplate(profile, new OpenAiResponsesAdapter())
        .CreateAgent(failureClient);

    try
    {
        await agent.SendAsync(new HeadlessAiInput("Demonstrate an HTTP failure."));
    }
    catch (HeadlessAiHttpException exception)
    {
        var status = exception.StatusCode is { } statusCode
            ? ((int)statusCode).ToString()
            : "unknown";
        Console.WriteLine($"EXPECTED FAILURE: HTTP {status}");
        Console.WriteLine($"Retry-After metadata: {(exception.RetryAfter is { } retryAfter ? retryAfter.ToString() : "not supplied")}");
        Console.WriteLine($"HTTP attempts: {failureHandler.RequestCount}");
        Console.WriteLine("No retry was attempted; the host owns any retry decision.");
    }
}

sealed class FakeProviderHandler(
    HttpStatusCode statusCode,
    string responseBody,
    TimeSpan? retryAfter = null) : HttpMessageHandler
{
    private int _requestCount;

    public int RequestCount => Volatile.Read(ref _requestCount);

    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        cancellationToken.ThrowIfCancellationRequested();
        Interlocked.Increment(ref _requestCount);

        var response = new HttpResponseMessage(statusCode)
        {
            Content = new StringContent(responseBody, Encoding.UTF8, "application/json"),
            RequestMessage = request
        };

        if (retryAfter is { } delay)
            response.Headers.RetryAfter = new RetryConditionHeaderValue(delay);

        return Task.FromResult(response);
    }
}
