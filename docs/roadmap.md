<!-- The Singularity Workshop moniker -->
<p align="center">
  <a href="https://github.com/TrentBest">
    <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop — animated workshop moniker" width="720" />
  </a>
</p>

# Roadmap

## Release philosophy

HeadlessAi is intended to solve a real integration limitation, not to demonstrate that a tiny library can send one HTTP request. We should not artificially restrict the first release just because it is called an alpha. If a coherent part—or even most—of the useful HeadlessAi domain can be delivered, tested, and explained in the first release, we should do so.

The target is a **useful first release with honest boundaries**: implement the capabilities that belong together, test the public contract and failure paths, make common provider integrations understandable, and clearly label anything that is still provider-specific, experimental, or deferred. Domain coverage is an ambition; unsupported claims and untested behavior are not acceptable shortcuts.

## Foundation

- [x] Establish .NET solution, library, tests, documentation, and initial transport slice.
- [x] Add provider-specific adapter seam, delegate adapter, and JSON adapter.
- [x] Add immutable profiles, reusable agent templates, request-time headers, timeout/cancellation, and response-size bounds.
- [x] Add direct-HTTP adapters for OpenAI Responses, Gemini generateContent, and Anthropic Messages with fixture tests.
- [x] Add BenchmarkDotNet baseline, Codecov, package README metadata, and build/test/coverage/pack workflow.
- [x] Add an alpha readiness checklist that distinguishes passing CI, package inspection, release approval, and publication.

## Core usability and contract hardening

- [ ] Complete official-schema fixture coverage for provider success variants, error envelopes, and missing fields. Deterministic fixtures now cover malformed/empty/unusable JSON plus non-completed OpenAI, Gemini, and Anthropic stop outcomes, refusal blocks, and tool-call responses; see [Provider Failure Contract](provider-failure-contract.md).
- [x] Document redirect behavior, credential-forwarding risk, and host-owned outbound endpoint validation; see [Security](security.md).
- [x] Define a stable adapter parse-error taxonomy that callers can handle without depending on provider-specific parser internals; `HeadlessAiProviderResponseException` exposes stable malformed-JSON and invalid-response codes without retaining raw bodies.
- [x] Add optional content-free invocation diagnostics with per-attempt correlation IDs, profile/adapter identity, outcome, duration, optional HTTP status, and stable error codes. Observer failures cannot replace invocation results; prompts, response bodies, endpoint URIs, headers, credentials, and exception messages are excluded. See [Invocation Diagnostics](types/HeadlessAiInvocationDiagnostic.md).
- [ ] Document and test configuration defaults, request headers, timeout/cancellation, response bounds, and error handling as one coherent developer journey.
- [x] Implement and test a small fluent configuration facade that composes the existing profile/template contracts; the constructor API remains supported. See [Fluent Configuration](fluent-configuration-design.md).
- [ ] Add end-to-end fake-server examples showing the library from profile creation through normalized result and failure diagnosis.
- [x] Verify package contents, XML docs, examples, provider setup instructions, and clean-install experience. Exact-head run [#1175](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49468645327) passed package audit, quickstart compilation, and clean-consumer restore/build for its source revision. The adapter-capability implementation passed exact-head run [#1201](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49479244594). The subsequent invocation-diagnostics implementation and focused tests are pending exact-head validation.

## CiAi ADP — bounded provider turns

CiAi is the authority overseeing the Workshop Autonomous Development Pipeline. HeadlessAi's assigned capability is the provider-neutral, bounded LLM exchange used by an authenticated host during an explicitly assigned development task.

The intended HeadlessAi turn contract is deliberately smaller than the pipeline around it:

- Accept a bounded host-authored envelope with task/correlation identity, repository and candidate lineage, expiry, limits, and evidence references.
- Snapshot the canonical request immutably and expose a deterministic fingerprint so multiple provider calls can be compared against identical input.
- Execute one provider invocation and return an attributed, bounded, untrusted result.
- Support explicit later turns linked to prior turn/candidate provenance; do not hide an autonomous loop or retry policy inside the library.
- Carry host-accepted CI context only as opaque, bounded data. CiAi/host authenticate and accept evidence; HeadlessAi does not issue a CI verdict.
- Keep generic operation proposals in CommandAi. HeadlessAi must not create a parallel proposal vocabulary or codec.
- Keep durable task/conversation lifecycle, retry/cost budgets, scheduling, authorization, repository operations, and execution in the authenticated host/FSM_Execution.

**Status:** these turn contracts are proposed in [PR #13](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/pull/13), not yet part of canonical `development`. Reconcile them in small independently tested slices. In particular, resolve CommandAi proposal ownership and verify the FSM_Serialization dependency/publication contract before adopting the candidate's binary codec. No end-to-end CODE RED repair loop is claimed; CiAi tracks the coordinated acceptance path in [issue #27](https://github.com/TrentBest/TheSingularityWorkshop.CiAi/issues/27).

## Broader domain assessment

Review each capability by asking: Does it materially help a developer build a useful headless AI integration? Does it belong in this package, or should it remain an adapter/host concern? Can we define and test its contract now?

- [ ] Provider-neutral request/result contracts that preserve provider-specific information when normalization would lose meaning.
- [x] Add optional adapter capability declarations for text, streaming, multimodal input/output, structured output, and provider-native tool-call representation. Current built-in adapters declare text input/output only; unsupported features remain unclaimed.
- [ ] Streaming support where it can be implemented with clear cancellation, disposal, error, and partial-result semantics.
- [ ] Provider-native tool/function-call representation without silently executing tools or granting authority to model output.
- [ ] Structured-output and schema-validation extension points, with no claim that a schema guarantees semantic correctness.
- [ ] Retry policy only after billable-operation, idempotency, cancellation, and partial-stream behavior are specified.
- [ ] Clear separation between library-level request controls and host-owned identity, authorization, concurrency, rate, token, and cost budgets.
- [ ] Extension guidance for custom providers/adapters and optional Forge integration using ProtocolAi/GrammarAi without making either a core dependency.

This is a discovery and implementation queue, not a promise that all items already exist. Prefer completing a capability coherently over adding a superficial API for it.

## Optional ProtocolAi + GrammarAi bridge

The core must remain independently usable. The generic `HeadlessAiInput` and `IHeadlessAiAdapter` contracts already provide the HTTP invocation seam, but they do **not** constitute a typed integration with ProtocolAi or GrammarAi. No first-party bridge is shipped yet.

The intended deliverable is a separate, opt-in **project/package inside this repository** (working name: `TheSingularityWorkshop.HeadlessAi.ProtocolAi`) that references HeadlessAi, ProtocolAi, and GrammarAi. Do not create a new GitHub repository for it. Installing HeadlessAi core alone adds no semantic-package dependencies; users who want the guided bridge install the companion package deliberately.

Bridge acceptance criteria:

- [ ] Build a versioned, human-readable exchange artifact containing protocol self-description, grammar self-description when supplied, host-selected context, and the task/request.
- [ ] Keep clipboard transport and connected HeadlessAi transport as two ways to carry the same exchange contract; clipboard access itself remains a host/UI concern.
- [ ] Provide a deterministic receive path that parses the returned exchange, validates protocol payloads with ProtocolAi, validates structural grammar data where applicable, and returns a result for host policy to accept/reject/clarify.
- [ ] Preserve unknown literals and useful diagnostics; never treat a valid parse or protocol reference as authorization to execute an action.
- [ ] Avoid putting credentials, secrets, or host-private context into copyable artifacts unless the host explicitly selects that content.
- [ ] Add deterministic round-trip tests for valid responses, malformed responses, unknown literals, wrong protocol identity, missing sections, and grammar validation failures.
- [ ] Document what the bridge serializes and validates versus what remains owned by the host; no model/provider-specific grammar support is implied.
- [ ] Keep all NuGet publication gates disabled by default; packing and CI are not release approval.

Do not add ProtocolAi or GrammarAi references to the core HeadlessAi project to implement this. Put those references only in the optional companion project so advanced developers can omit the package entirely. The first milestone is the companion contract and tests, not a new orchestration engine or GUI.

## Production readiness and measurement

- [ ] Benchmarks for adapter construction, JSON parsing, response size, and concurrent agent instances.
- [ ] Reproducible measurements of token use, accuracy, schema validity, hallucination/drift, latency, and cost before making comparative claims.
- [ ] Security review for endpoint configuration, redirects, secret handling, untrusted output, and host-owned authorization.
- [ ] Document supported .NET target, provider/API compatibility assumptions, and versioning policy.

## Alpha release gates

- [ ] CI passes on the exact candidate commit, including build, tests, coverage, and package packing.
- [ ] Review failure-path tests for profiles, transport, credentials, response bounds, and provider adapters.
- [ ] Inspect the generated package from a clean artifact.
- [ ] Confirm documentation distinguishes implemented behavior, provider-specific limitations, experimental work, and future plans.
- [ ] Confirm NuGet publication remains gated by `&& false` until explicit owner approval.

A passing build is necessary but not sufficient. Alpha readiness means a user can understand the intended contract, get a useful integration running without guesswork, recognize limitations, and report a reproducible issue. NuGet publication still requires explicit approval.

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


---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>
