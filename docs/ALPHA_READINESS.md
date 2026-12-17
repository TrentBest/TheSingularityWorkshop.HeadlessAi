<!-- The Singularity Workshop moniker -->
<p align="center">
  <a href="https://github.com/TrentBest">
    <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop — animated workshop moniker" width="720" />
  </a>
</p>

# Alpha Readiness — HeadlessAi

## Current checkpoint — 2026-12-16 UTC

Canonical `development` candidate is `ecaa93dc00279265abeb0dcd0b3d94aae12b240d`. The latest fully passing exact-head checkpoint is `8adb16fb07ff870e340c3af37a0f283b52d32214`, [Build/Test/Coverage/Pack #1266](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49717663428). The new offline fake-provider sample is included in the solution; its first candidate build (#1274 on `5847a47`) exposed a nullable-flow compiler error, corrected in `ecaa93d`. Exact-head validation of the corrected candidate is still pending.

- Package artifact [16962840662](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49716381927) is a 184,721-byte verification artifact; it was not published.
- Pages artifact [16962232139](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49716381927) is a 14,593-byte offline review artifact; deployment was skipped.
- The current source includes typed optional HTTP `Retry-After` metadata on `HeadlessAiHttpException`; the 429 regression verifies a 30-second delta and exactly one provider invocation. The host retains all retry decisions.
- Development Sith Policy [run #49717663130](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49717663130) fails closed on the five live branches. PR #21's separate read-only workflow passed its intended behavioral test: exact-head [run #49695875661](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49695875661) failed on the five-branch inventory while successfully uploading inspectable evidence artifact [16954386159](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49695875661). This is not Sith compliance.
- PR #13 remains draft/open/unmerged and divergent (349 ahead / 308 behind); do not merge wholesale.
- NuGet publication and Pages deployment were skipped. Browser/device acceptance and independent public-route observation remain open. Readiness remains `partial` and `canonicalRoute: null`.

A passing verification run and review artifacts are not release or deployment approval.
> **Purpose:** prepare a first release that is genuinely useful, understandable, and testable. “Alpha” describes maturity and the need for real-world feedback; it is not a reason to artificially withhold coherent functionality.



## Current development checkpoint — 2026-12-16 UTC

The verified implementation and Pages candidate is `c8ecfdc20d2b3d09d1406cb8a031358bb277613d`, validated by exact-head [run #1259](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49695827339). The latest canonical development source `5d77fef55885837c5717f4353a87738e495b874b` adds two documentation-only commits and passed exact-head [run #1262](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49716381927). The package and offline Pages artifacts from #1262 were uploaded for review; neither is a published package or public deployment.

The profile security boundary rejects credential-bearing query aliases after separator normalization and up to eight percent-decoding passes, and rejects ambiguous excessive nesting. The built-in OpenAI Responses, Gemini generateContent, and Anthropic Messages adapters remain text-oriented. They reject non-completed/refusal/tool-action outcomes and malformed response shapes rather than treating partial text as a successful answer. The Signal Laboratory shows protocol-specific deterministic fixtures and the host-authority boundary; it remains offline and does not call live providers or execute tools.

PR #13 remains a separate draft candidate, 349 commits ahead and 308 behind, with divergent history. Continue selective review rather than wholesale integration. StoryBuilder issue #26 has the technical evidence handoff; its destination register and roster still need a StoryBuilder-owned refresh from the latest validated HeadlessAi evidence. Readiness remains `partial` and `canonicalRoute: null` pending browser/device review, separately authorized deployment, and independent public-route observation.

Sith Policy still fails closed because five branches remain. PR #21's read-only workflow correctly uploads evidence on a non-compliant inventory but remains draft/open/unmerged. No merge, NuGet publication, public Pages deployment, PR merge, or branch deletion was performed.

## Release ambition

HeadlessAi addresses a major integration limitation: developers should be able to add AI capabilities to applications and services without adopting a heavyweight framework, GUI, application runtime, or single-provider architecture. The first release should deliver as much of that useful domain as can be implemented coherently and supported by tests and documentation.

The standard is **broad usefulness with honest boundaries**:

- Prefer a coherent end-to-end capability over a shallow collection of APIs.
- Keep the core independently usable and provider-extensible.
- Make provider differences explicit instead of pretending they are identical.
- Test normal operation and failure behavior using deterministic fixtures; do not make CI depend on paid live endpoints.
- Describe what is implemented today separately from experimental features, known limitations, and roadmap ambitions.
- Do not promise security, semantic correctness, performance, token savings, accuracy, or cost savings without evidence.

## What exists in the current foundation

The current implementation includes:

- Reusable endpoint profiles and agent templates.
- A lightweight invocation surface using a host-injected `HttpClient`.
- Raw-text, delegate-based, JSON, OpenAI Responses, Gemini `generateContent`, and Anthropic Messages adapters.
- Request-time header providers, cancellation, timeouts, and bounded response bodies.
- Normalized content and provider usage metadata where the response supplies it.
- Deterministic fixture tests, a BenchmarkDotNet baseline project, coverage reporting, and package packing in CI.

The profile security boundary also rejects credential-bearing query parameter names after separator normalization and up to eight percent-decoding rounds; excessive nested escapes are rejected as ambiguous. This is defense in depth, not a substitute for host-owned endpoint allowlists or outbound-network policy. The built-in provider adapters are currently text-focused and non-streaming. The list above describes the present foundation, not a claim that the whole useful HeadlessAi domain is finished.

## Domain-completeness questions

Before treating the first release as ready, assess whether a developer can:

1. **Connect:** configure an endpoint, authentication headers, provider adapter, and request without guessing.
2. **Use:** send a request and consume a clear result while retaining important provider-specific details.
3. **Recover:** distinguish configuration, transport, HTTP, cancellation/timeout, response-size, and provider-payload failures.
4. **Extend:** add an adapter or customize request/response behavior without forking the package.
5. **Control:** understand which controls are provided by HeadlessAi and which remain the host application's responsibility.
6. **Secure:** handle credentials, outbound endpoints, untrusted output, and authorization boundaries intentionally.
7. **Learn:** follow a working example, understand the architecture, and find provider-specific setup and troubleshooting guidance.

If a missing capability materially prevents these outcomes, evaluate implementing it before the first release rather than deferring it solely because the package is labelled alpha. If a capability is too broad to complete safely, define its boundary and document it explicitly.

## Release gates

Use this checklist against the exact candidate commit. Do not infer readiness from an older successful run.

### 1. Build and package

- [x] Restore and Release build succeed with warnings treated as errors (run #1039).
- [x] Unit tests pass without live provider calls or credentials (run #1039).
- [x] Coverage report is produced and uploaded successfully (run #1039).
- [x] Package is packed and the workflow's packed-package audit succeeds (run #1039).
- [x] CI audit checks the assembly, XML docs, README, license, package ID/version, README portability, architecture visual, and internal README links inside the packed `.nupkg`; manually confirm any packaging details not covered by the audit.
- [x] Verified candidate SHA recorded and package artifact retained: `2c0a7746c05aa5ce3ef3cbe9334a5f60d38bc3d4`, artifact `headlessai-package` from run #1039.

### 2. Contract and failure-path tests

- [ ] Profile validation covers absolute URI, HTTPS-by-default, explicit local HTTP opt-in, positive response limit, and timeout rules.
- [ ] Transport tests cover caller cancellation, configured timeout, non-success HTTP status, oversized success body, and bounded error excerpts.
- [ ] Header tests cover request-time resolution and dynamic override behavior without leaking values.
- [x] Deterministic adapter fixtures cover valid completion states, refusal/tool-action outcomes, malformed response shapes, malformed/empty JSON, missing text, request mapping, and usage metadata; full provider-version/option matrices remain open.
- [ ] Tests use deterministic fixtures and fake HTTP handlers; CI does not depend on paid endpoints.
- [ ] Any newly added capability has explicit tests for cancellation, disposal, errors, and partial results where applicable.

### 3. Documentation and usability

- [ ] README follows the Workshop reader journey and links to the canonical documentation map.
- [ ] First-use examples match current public API signatures and clearly distinguish fixture-based examples from live-provider execution.
- [ ] Provider guides list required settings, authentication headers, known limitations, and official API references.
- [ ] Security documentation explains secret handling, untrusted model output, outbound endpoint policy, and host-owned authorization.
- [ ] Roadmap and changelog distinguish implemented behavior from planned work.
- [ ] A new user can diagnose common configuration and request failures from documentation and error behavior.
- [ ] Claims about performance, token savings, accuracy, hallucinations, drift, and cost are backed by reproducible evidence or explicitly described as hypotheses.

### 4. Version and release control

- [ ] Confirm package ID, version, license, repository URL, package README, and dependency list.
- [ ] Confirm no unsupported compatibility promise is implied. The current project targets .NET 10.
- [x] Confirmed the current workflow uses `if: ${{ false }}`; the publication job is deliberately disabled regardless of manual-dispatch inputs.
- [ ] Do not publish until the repository owner explicitly approves the release. Re-enabling publication must be a separate, deliberate change after approval; do not weaken the gate as part of ordinary CI or documentation work.

## Known limitations to disclose

The following are known boundaries of the current foundation and should be reassessed as implementation evolves:

- Built-in provider adapters implement a text-focused subset of their APIs, not every provider feature; they reject incomplete/refusal/tool-action outcomes and do not execute tools or automatically continue paused/truncated turns.
- Streaming, rich multimodal payloads, provider-specific tool semantics, orchestration, retries, and global budgets are not promised by the current implementation.
- Direct HTTP does not bypass provider authentication, billing, quotas, rate limits, or access policies.
- A syntactically valid or successful response is not proof of semantic correctness or permission to act.
- No measured performance or token-efficiency claim should be made until benchmark and end-to-end experiments have been run and recorded.

## How to report a candidate

For each candidate, record:

1. Commit SHA and branch.
2. Build/test/coverage result and test count.
3. Package artifact name and package metadata inspection.
4. Known failures, limitations, and deferred gates.
5. Whether the candidate is merely packed, approved for release, or actually published.

**Packed is not published. CI passing is not release approval.** Keep those states explicit.

---

The Singularity Workshop — Tools for the curious, the bold, and the systemically inclined.

*Because state shouldn't be a mess.*

*And because static boundaries are invitations to cause trouble.*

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
