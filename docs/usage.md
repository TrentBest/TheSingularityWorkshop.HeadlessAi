<!-- The Singularity Workshop moniker -->
<p align="center">
  <a href="https://github.com/TrentBest">
    <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop — animated workshop moniker" width="720" />
  </a>
</p>

# Usage guide

**The basic operation is prompt in, response out—without a browser or GUI.** The host supplies input, HeadlessAi sends an HTTP request to a configured endpoint, and the host receives the returned content.

The public API uses a `HeadlessAiProfile` and `HeadlessAiAgentTemplate` to configure that interaction.

This example uses **one specific protocol: OpenAI's Responses API**. That is an example choice, not a requirement or a generic endpoint. The URL, adapter, authentication headers, and settings must match the service you intend to call. This code calls the provider API directly; it does **not** automate the ChatGPT website or submit into the same signed-in web session. Provider APIs and their website experiences can have different features and conversation state.

The example expects a real API key in the host environment and makes a live network request; it is not an offline test. The same example is maintained as a compile-checked project at [samples/TheSingularityWorkshop.HeadlessAi.Quickstart](../samples/TheSingularityWorkshop.HeadlessAi.Quickstart/Program.cs). CI builds the sample against both the source project and the packed NuGet artifact; it does not run the sample or contact a live provider.

## Current constructor-based API

```csharp
using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using TheSingularityWorkshop.HeadlessAi;

var profile = new HeadlessAiProfile(
    id: "research",
    endpoint: new Uri("https://api.openai.com/v1/responses"),
    settings: new Dictionary<string, string>
    {
        ["model"] = "your-model",
        ["instructions"] = "Answer in one concise paragraph.",
        ["max_output_tokens"] = "256"
    });

using var httpClient = new HttpClient();
var template = new HeadlessAiAgentTemplate(
    profile,
    new OpenAiResponsesAdapter(),
    headerProvider: new EnvironmentBearerHeaderProvider());

var agent = template.CreateAgent(httpClient);
var result = await agent.SendAsync(new HeadlessAiInput("Explain what an HTTP endpoint is."));
Console.WriteLine(result.Content);

sealed class EnvironmentBearerHeaderProvider : IHeadlessAiRequestHeaderProvider
{
    public ValueTask<IReadOnlyDictionary<string, string>> GetHeadersAsync(
        HeadlessAiProfile profile,
        CancellationToken cancellationToken = default)
    {
        var token = Environment.GetEnvironmentVariable("OPENAI_API_KEY");
        if (string.IsNullOrWhiteSpace(token))
            throw new InvalidOperationException("Set OPENAI_API_KEY before running this example.");

        IReadOnlyDictionary<string, string> headers =
            new Dictionary<string, string> { ["Authorization"] = $"Bearer {token}" };
        return ValueTask.FromResult(headers);
    }
}
```

Before running it, replace `your-model` with a model available to your account and set `OPENAI_API_KEY` in the process environment. Keep credentials out of source control.

## Offline fake-provider example

To exercise the adapter and transport path without credentials or network access, run the deterministic [FakeEndpoint sample](../samples/TheSingularityWorkshop.HeadlessAi.FakeEndpoint/README.md):

```bash
dotnet run --project samples/TheSingularityWorkshop.HeadlessAi.FakeEndpoint
```

It injects an in-memory HTTP handler, demonstrates one successful response and one synthetic HTTP 429, and prints the typed `Retry-After` guidance and one-attempt count. It does not contact a provider, and HeadlessAi does not retry automatically.

In plain language, the profile records where and how to call; the adapter speaks the endpoint's request/response protocol; the template packages that reusable configuration; and the agent sends an individual request. Reuse the injected `HttpClient`; do not create a separate connection pool for every logical caller.

**Changing providers means changing the protocol configuration, not just swapping the URL.** Use a matching adapter when available, or provide a custom adapter for the endpoint's documented HTTP contract. HeadlessAi's core contracts do not need to know which model a service runs. A provider-specific adapter may need a model identifier as endpoint configuration, but that identifier remains data—not a HeadlessAi model type.

## Fluent configuration API

The fluent facade composes the same validated profile and template contracts while making the endpoint and protocol explicit. It does not create an HTTP transport or store credentials. The snippet reuses the `EnvironmentBearerHeaderProvider` implementation shown in the constructor-based example above.

```csharp
using var httpClient = new HttpClient();

var agent = HeadlessAi.Configure(
        "research",
        new Uri("https://api.openai.com/v1/responses"),
        new OpenAiResponsesAdapter())
    .WithSetting("model", "your-model")
    .WithSetting("instructions", "Answer in one concise paragraph.")
    .WithSetting("max_output_tokens", "256")
    .WithHeaderProvider(new EnvironmentBearerHeaderProvider())
    .WithTimeout(TimeSpan.FromSeconds(30))
    .WithMaxResponseBytes(1_000_000)
    .Build(httpClient);

var result = await agent.SendAsync(new HeadlessAiInput("Explain an HTTP endpoint."));
Console.WriteLine(result.Content);
```

`BuildTemplate()` is available when you want to reuse the composed configuration to create multiple lightweight callers. `Build(httpClient)` is shorthand for building a template and creating one caller. The supplied `HttpClient` remains host-owned and should be reused. `WithDefaultHeader` is intended for non-secret defaults; use `WithHeaderProvider` for credentials or rotating values. HTTP endpoints are rejected unless `AllowInsecureHttp()` is explicitly selected, which is intended for trusted local/test services.

The original constructor-based API shown above remains supported; the fluent facade is additive.

## Built-in direct-HTTP adapters

- `OpenAiResponsesAdapter` targets the OpenAI Responses API and reads model and optional generation settings from the profile.
- `GeminiGenerateContentAdapter` targets the exact model-specific Gemini generateContent URL and reads optional generation settings from the profile.
- `AnthropicMessagesAdapter` targets the Anthropic Messages endpoint and requires model and max_tokens settings.

All three use direct HTTP and System.Text.Json; no provider SDK is required. Configure each endpoint's required headers and settings as documented in [Provider adapters](provider-adapters.md). These are explicit protocol adapters; the core API remains independent of provider SDKs and model classes. Direct HTTP does not bypass provider authentication, billing, rate limits, or access policy.

## Custom endpoint protocols

Use `JsonHeadlessAiAdapter` with a request factory that constructs the exact JSON body and a response selector that extracts the endpoint's useful field. It supports an optional metadata selector for provider usage fields. `DelegateHeadlessAiAdapter` remains available when an endpoint needs custom HTTP behavior beyond JSON mapping.

## Credentials and safety

Use `IHeadlessAiRequestHeaderProvider` to retrieve authorization headers at request time from a host-owned secret store or token refresh mechanism. Static profile headers are suitable for non-secret defaults; dynamic headers override same-named profile headers. HeadlessAi does not log header values. Never hardcode production credentials in source or checked-in configuration.

The host is responsible for validating outbound endpoint configuration for its deployment, including any server-side request forgery (SSRF) concerns. Review redirect behavior and credential forwarding when choosing endpoints and transport settings.

## Transport and limits

The profile timeout applies in addition to the caller's cancellation token. Successful response bodies are bounded by `MaxResponseBytes`, and non-success excerpts are bounded to 2048 bytes. The host owns conversation state, role policy, budgets, permissions, semantic validation, and tool mediation. Shared adapters and header providers should be stateless or thread-safe.

## Build and test

From the repository root:

```sh
dotnet restore TheSingularityWorkshop.HeadlessAi.slnx
dotnet build TheSingularityWorkshop.HeadlessAi.slnx --configuration Release --no-restore
dotnet test TheSingularityWorkshop.HeadlessAi.slnx --configuration Release --no-build
```

These commands verify the repository's code and tests; they do not validate a live provider credential or prove that a provider's current service accepts your account's configuration. Live examples require an authorized endpoint and credentials. Keep deterministic fixture tests as the normal way to test request mapping and response parsing.

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>

<p align="center">
  <a href="https://github.com/TrentBest">GitHub</a> ·
  <a href="https://coderlegion.com/">Coder Legion</a> ·
  <a href="https://www.patreon.com/c/TheSingularityWorkshop">Patreon</a> ·
  <a href="https://www.paypal.com/donate/?hosted_button_id=3Z7263LCQMV9J">PayPal</a>
  <br>
  <a href="https://github.com/TrentBest/FSM_API">FSM_API</a> ·
  <a href="https://github.com/TrentBest/TheSingularityWorkshop.FSM_Serialization">FSM_Serialization</a> ·
  <a href="https://github.com/TrentBest/WebPage">WebPage</a>
</p>

<p align="center"><em>The Singularity Workshop — Tools for the curious, the bold, and the systemically inclined.</em><br><strong>Because state shouldn't be a mess.</strong><br><em>And because static boundaries are invitations to cause trouble.</em></p>


## Content-free invocation diagnostics

Hosts that need operational visibility can supply an optional `IHeadlessAiDiagnostics` observer. It receives a single immutable diagnostic record after each invocation attempt; it does not receive prompt or response content.

```csharp
var agent = HeadlessAi.Configure(
        "research",
        new Uri("https://api.openai.com/v1/responses"),
        new OpenAiResponsesAdapter())
    .WithSetting("model", "your-model")
    .WithHeaderProvider(new EnvironmentBearerHeaderProvider())
    .WithDiagnostics(new ConsoleInvocationDiagnostics())
    .Build(httpClient);

sealed class ConsoleInvocationDiagnostics : IHeadlessAiDiagnostics
{
    public void OnInvocationCompleted(HeadlessAiInvocationDiagnostic diagnostic)
    {
        Console.WriteLine(
            $"{diagnostic.CorrelationId} {diagnostic.ProfileId}/{diagnostic.AdapterId} " +
            $"{diagnostic.Outcome} {diagnostic.Duration.TotalMilliseconds:F0}ms " +
            $"HTTP={(int?)diagnostic.StatusCode} code={diagnostic.ErrorCode ?? "none"}");
    }
}
```

The diagnostic includes a fresh correlation ID, profile/adapter identifiers, outcome category, elapsed duration, optional HTTP status, and stable error code. It excludes prompts, normalized output, provider error excerpts, endpoint URIs, headers, credentials, and exception messages. Observer exceptions are suppressed so telemetry cannot mask the invocation result. The host owns observer thread safety, persistence, retention, and access control. A correlation ID identifies a local attempt; it is not proof of provider execution or authorization.

See [HeadlessAiInvocationDiagnostic](types/HeadlessAiInvocationDiagnostic.md) and the [provider failure contract](provider-failure-contract.md).
