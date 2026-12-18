<!-- The Singularity Workshop moniker -->
<p align="center">
  <a href="https://github.com/TrentBest">
    <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop — animated workshop moniker" width="720" />
  </a>
</p>

# Provider Failure Contract

A successful HTTP status is not proof that a provider returned a usable answer. HeadlessAi must distinguish transport success from a valid, meaningful provider result.

This document records the currently tested failure behavior. It is intentionally narrower than the full provider API specifications; each adapter's accepted success variants must continue to be checked against the provider's current official schema.

## Current adapter parsing behavior

The built-in OpenAI Responses, Gemini generateContent, and Anthropic Messages adapters share these tested expectations:

| Response body | Expected behavior | Why |
|---|---|---|
| Valid JSON with a supported, completed text response | Extract supported text and available metadata | Normalize only fields the adapter understands. |
| Valid JSON such as `{}` with no usable text | Throw `HeadlessAiProviderResponseException` with `ErrorCode = invalid_provider_response` | A structurally valid JSON document can still be unusable. |
| Valid JSON with malformed item/candidate/content-block shapes | Throw `HeadlessAiProviderResponseException` with `ErrorCode = invalid_provider_response` | Unexpected JSON value kinds must fail closed instead of leaking parser implementation exceptions. |
| OpenAI output message missing a status or with status other than `completed`, refusal block, or function/action call | Throw `HeadlessAiProviderResponseException` with `ErrorCode = invalid_provider_response` | Every accepted output message must explicitly be complete; partial output, refusal, and tool execution are not represented as a completed text answer. The top-level response status remains optional in the current SDK schema. |
| Gemini candidate missing `finishReason` or with a reason other than `STOP`, or a function-call part | Throw `HeadlessAiProviderResponseException` with `ErrorCode = invalid_provider_response` | Google documents an empty finish reason as generation that has not stopped; token-limited, blocked, and tool-call outcomes are not accepted as completed plain text. |
| Anthropic non-streaming response missing `stop_reason`, or with a reason other than `end_turn` / `stop_sequence`, or a tool-use block | Throw `HeadlessAiProviderResponseException` with `ErrorCode = invalid_provider_response` | Non-streaming responses must have a stop reason; truncated, refused, paused, and tool-mediated turns require explicit host/provider handling. |
| Malformed JSON | Throw `HeadlessAiProviderResponseException` with `ErrorCode = malformed_provider_json` | Do not convert malformed payloads into successful empty content. |
| Empty body | Throw `HeadlessAiProviderResponseException` with `ErrorCode = malformed_provider_json` | An empty body is not a valid JSON response. |

The completion-state and non-text outcome cases are covered by deterministic fixtures in `ProviderAdapterTests.cs`; malformed and empty-body expectations are covered by `ProviderAdapterFailureTests.cs`. Both parse and shape failures use a stable public `HeadlessAiProviderResponseException` taxonomy. The exception retains no raw provider body, avoiding accidental disclosure of credential-shaped content. These tests establish a bounded text-adapter contract, not exhaustive compatibility with every provider response variant, content block, error envelope, or API version.

## Invocation failures and host response

The broader invocation contract also distinguishes important operational cases:

- **Caller cancellation:** preserve the caller's cancellation signal; do not reinterpret it as a provider answer.
- **Profile timeout:** surface timeout as a timeout failure rather than successful empty output.
- **Transport failure:** allow `HttpRequestException` to propagate so the host can distinguish network failure from an HTTP response.
- **Non-success HTTP status:** surface `HeadlessAiHttpException` with a bounded response excerpt and optional typed `RetryAfter` metadata copied from the HTTP `Retry-After` response header. The excerpt is limited to 2048 bytes and can still contain sensitive provider text; redact it before persistence. `RetryAfter` is server guidance only: HeadlessAi never sleeps or retries automatically, and the host still owns idempotency, deadlines, budgets, and the decision to repeat a request.
- **Response too large:** enforce the configured `MaxResponseBytes` limit rather than buffering an unbounded successful body.
- **Invalid configuration:** reject unusable profile settings before relying on a remote endpoint. Missing required settings and malformed typed settings fail during request construction with an `ArgumentException` that identifies the profile and setting; malformed values are not sent to the provider.

Callers should handle failures at the host boundary, where they can decide whether to report, retry, abandon, or request human intervention. Do not automatically retry billable POST operations without a policy that accounts for idempotency, possible duplicate charges, cancellation, and partial results.

`HeadlessAiHttpException.RetryAfter` preserves the endpoint's optional `Retry-After` delta or date value for host policy. It is deliberately not a retry command. A regression fixture verifies that a 429 response exposes the 30-second delta and that the agent performs exactly one HTTP attempt. The original three-argument exception constructor remains available for source/binary API compatibility.

## Recommended host handling

1. Keep credentials and prompts out of ordinary logs.
2. Record a safe correlation identifier and coarse failure category where diagnostics are needed.
3. Preserve the distinction between caller cancellation and an endpoint timeout.
4. Treat provider output as untrusted data; validate required fields and semantics before consequential use.
5. Add fixture tests whenever an adapter changes its accepted request or response schema.
6. Verify fixtures against current official provider documentation instead of treating a sample payload as a complete schema.

## Content-free invocation diagnostics

An optional `IHeadlessAiDiagnostics` observer receives one `HeadlessAiInvocationDiagnostic` after each `SendAsync` attempt. The record contains a fresh correlation ID, profile and adapter identifiers, an outcome category, elapsed duration, optional HTTP status, and a stable error code. It intentionally excludes prompts, normalized output, provider response excerpts, endpoint URIs, request headers, credentials, and exception messages. Observer exceptions are suppressed so telemetry cannot replace or mask the invocation result. Hosts remain responsible for thread safety, persistence, retention, access control, and any broader audit trail. A correlation ID identifies a local invocation attempt; it does not prove provider execution, response correctness, or authorization.

## Deliberate gaps

The fake-endpoint example is implemented at [samples/TheSingularityWorkshop.HeadlessAi.FakeEndpoint](../samples/TheSingularityWorkshop.HeadlessAi.FakeEndpoint/README.md). It injects an in-memory `HttpMessageHandler`, exercises a completed Responses-shaped success and a synthetic HTTP 429, prints typed `Retry-After` metadata, and reports the exact request count. It makes no network calls and requires no credentials. The sample and provider-failure contract remain covered by exact-head Build/Test/Coverage/Pack run [#1308](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/50200280128), which passed on source `c6f895b7ff8e492630f2031315361df752463f30`; the run also passed package audit, quickstart compilation, clean-consumer verification, and Pages artifact packaging. This closes the example gap only; it is not a live-provider compatibility test. Remaining release-hardening work includes comprehensive official-schema fixtures for success variants and error envelopes, plus host-owned correlation-aware diagnostic persistence and retention. Stop-state handling is intentionally conservative: these adapters accept plain-text completions only and do not execute provider tools, continue paused turns, or reinterpret refusals as ordinary text.

See [Provider Adapters](provider-adapters.md), [Security Model](security.md), [Architecture Boundaries](architecture-boundaries.md), and the [Roadmap](roadmap.md).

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
