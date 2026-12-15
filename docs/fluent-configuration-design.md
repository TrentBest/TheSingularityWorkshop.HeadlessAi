<!-- The Singularity Workshop moniker -->
<p align="center">
  <a href="https://github.com/TrentBest">
    <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop — animated workshop moniker" width="720" />
  </a>
</p>

# Fluent endpoint configuration

> **Status: implemented on `development`; exact-head CI verification is required before treating this checkpoint as validated.** `HeadlessAi.Configure(...)` is a fluent facade over the existing profile, adapter, template, and host-owned transport contracts. The constructor-based API remains supported.

## The simple promise

A host should be able to say, in its own application language:

1. where the request should go;
2. which wire protocol describes that endpoint;
3. which non-secret options are needed;
4. how credentials are supplied securely;
5. what limits apply to the request; and
6. then send input and receive output.

The core interaction remains **input in, response out**. Configuration should be easy to read and reuse; the request/response protocol should be replaceable; and the host retains control over interpretation, validation, permissions, memory, budgets, and actions.

## Keep the model out of the core

HeadlessAi should not require an LLM brand, model catalogue, model SDK, or model-specific object graph to exist in its core abstraction. A model identifier, when a remote protocol requires one, is endpoint configuration data—not a HeadlessAi type or an implicit promise that the model exists.

A provider protocol is a separate concern from a model identity:

- **Endpoint** says where the HTTP request is sent.
- **Protocol adapter** says how that endpoint expects a request and represents its response.
- **Settings** carry endpoint-specific, non-secret values without forcing them into the core domain.
- **Credential source** supplies headers at invocation time and remains host-owned.
- **Transport policy** covers HTTP method, timeout, cancellation, response bounds, and host-level outbound restrictions.

A URL alone cannot reliably select a protocol. A fluent API must make the protocol explicit, or use a registered protocol definition with an unambiguous identity. It must not silently infer that different providers share the same request body.

## Current fluent API

The following is the implemented public API shape. It makes the endpoint and protocol explicit while leaving transport and credentials under host control:

```csharp
var caller = HeadlessAi.Configure("research", endpointUri, protocolAdapter)
    .WithSetting("model", configuredModelId)
    .WithHeaderProvider(hostCredentialSource)
    .WithDiagnostics(hostDiagnostics)
    .WithTimeout(TimeSpan.FromSeconds(30))
    .WithMaxResponseBytes(1_000_000)
    .Build(httpClient);

var response = await caller.SendAsync(input, cancellationToken);
```

The builder also exposes `WithHttpMethod`, `WithDefaultHeader`, `AllowInsecureHttp`, and `BuildTemplate`. Each build creates a fresh validated profile snapshot. The builder is mutable and intended for single-threaded configuration.

## Relationship to the current implementation

Today, callers compose the same concepts explicitly:

- `HeadlessAiProfile` contains the absolute endpoint URI, HTTP method, default headers, timeout, response-size bound, and non-secret settings.
- `IHeadlessAiAdapter` maps normalized input to the endpoint's protocol and extracts the response.
- `HeadlessAiAgentTemplate` reuses the profile, adapter, and optional request-time header provider.
- `CreateAgent(HttpClient)` creates a lightweight caller using transport owned by the host.

The fluent facade composes these contracts rather than replacing or forking their behavior. `BuildTemplate()` returns the same reusable template abstraction; `Build(HttpClient)` delegates to that template and never creates or disposes a transport. Existing constructors remain fully supported.

## FSM_REST and authoring-time configuration

FSM_REST may be useful to an editor or authoring tool that helps people describe, validate, or compose endpoint request recipes. That is an authoring-time opportunity, not a reason to make HeadlessAi runtime depend on FSM_REST. A saved recipe can describe configuration; credentials, active transport, request execution, and response data remain runtime concerns owned by their respective components.

HeadlessAi should remain usable as a small standalone .NET library. Neither FSM_REST, FSM_COS, FSM_API, ProtocolAi, nor GrammarAi should be required just to configure an endpoint and send a request.

## Implemented contract and verification

- Deterministic tests cover profile composition, injected transport, local-HTTP opt-in, and case-insensitive duplicate-header rejection.
- The builder delegates final validation and immutable snapshots to `HeadlessAiProfile`; endpoint URI, method, timeout, and response bounds retain the existing validation guarantees.
- Protocol selection is explicit; endpoint URL changes alone never imply protocol compatibility.
- `WithHeaderProvider` stores only the provider reference; secret material is resolved at request time. `WithDefaultHeader` is documented for non-secret defaults.
- `WithDiagnostics` stores an optional content-free observer. Each invocation reports a correlation ID, profile/adapter identity, outcome, duration, optional HTTP status, and stable error code; no prompt, response body, endpoint, headers, credentials, or exception text is exposed.
- A host injects and reuses its `HttpClient`; the fluent API does not create a hidden pool per logical caller.
- The core API does not require a provider SDK or a type for any particular LLM/model.
- Provider-specific adapters remain replaceable and can be supplied by a separate optional assembly/package in a future design if that separation proves useful.
- The fluent usage example must remain compile-checked in CI before it is described as runnable.
- The API remains small: no orchestration loop, memory store, permission system, GUI, or automatic tool execution is smuggled into configuration.

---

<p align="center"><em>The Singularity Workshop — Tools for the curious, the bold, and the systemically inclined.</em><br><strong>Because state shouldn't be a mess.</strong></p>

---

<p align="center">
  <a href="https://github.com/TrentBest">
    <img src="https://github.com/TrentBest.png?size=200" alt="The Singularity Workshop on GitHub" width="200">
  </a>
</p>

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
