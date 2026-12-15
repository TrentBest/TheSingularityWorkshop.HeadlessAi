<!-- The Singularity Workshop moniker -->
<p align="center">
  <a href="https://github.com/TrentBest">
    <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop — animated workshop moniker" width="720" />
  </a>
</p>

# Alpha Readiness — HeadlessAi

## Current checkpoint — 2026-12-15 UTC

The credential-query denylist now includes normalized provider aliases for `x-api-key`, `x-goog-api-key`, `Ocp-Apim-Subscription-Key`, `subscription_key`, and `x-amz-security-token`, alongside the existing generic key/token, AWS signature/credential, access-token, and secret forms. The Azure alias normalization defect found by regression testing was corrected in source commit `6c5f2bc765937bce4edf2a40caa90d3fe9daa286`.

- **Implementation/test verification:** [Build/Test/Coverage/Pack run #49433688588](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49433688588) has completed its `verify` job successfully against exact source SHA `6c5f2bc765937bce4edf2a40caa90d3fe9daa286`. The build, test suite, package verification, quickstart compilation, and clean-consumer check passed.
- **Package artifact:** `headlessai-package` artifact `16830037460` was produced by that run. It is a verification artifact only; no NuGet publication.
- **Pages packaging:** the `pages-package` job is still queued; no new Pages artifact is claimed. The previously inspected offline Signal Laboratory artifact remains the last known Pages artifact and is not deployed.
- **Sith Policy:** the branch-policy gate remains blocked by four branches: `development`, `master`, `docs/headlessai-ecosystem-adoption-assessment`, and `feature/resumable-agent-turn-integration`. The two surplus branches require owner disposition; none were deleted.
- **Publication and deployment:** no merge, release, NuGet publication, Pages deployment, or branch deletion is authorized or claimed.

The source correction and regression tests are verified. Documentation has been refreshed to enumerate the provider aliases. The exact source SHA above is the verified implementation checkpoint; subsequent documentation-only commits must not be represented as having the same exact-head verification until their own run completes.

> **Purpose:** prepare a first release that is genuinely useful, understandable, and testable. “Alpha” describes maturity and the need for real-world feedback; it is not a reason to artificially withhold coherent functionality.



## Current development checkpoint — 2026-12-14 UTC

The latest verified implementation head is `6709b91b02a7fe86adbf54e19eed02d09e4183b3`, validated by exact-head [Build, Test, Coverage, and Pack run #49228449733](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49228449733). The run passed build, tests, coverage, package verification, clean-consumer checks, and Pages packaging. The profile security boundary now rejects credential-bearing query aliases after up to eight percent-decoding passes and rejects ambiguous excessive nesting; regression tests cover multiply encoded API-key, access-token, signature aliases, and over-limit nesting.

The run produced package artifact `16725030639` and Pages artifact `16725180040`. The Pages ZIP and nested TAR were unpacked; `build.json` and `experience.json` both match source SHA `6709b91b02a7fe86adbf54e19eed02d09e4183b3` and run `49228449733`. This remains an offline review artifact, not a public deployment. NuGet publication and Pages deployment remain disabled/skipped; a packed package is not a published release.

[Sith Policy run #49228449482](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49228449482) failed because four branches remain: `development`, `master`, `docs/headlessai-ecosystem-adoption-assessment`, and `feature/resumable-agent-turn-integration`. The permanent branch pair remains `development` + `master`; surplus branches require owner disposition and were not deleted.

A follow-up security candidate expands the credential-query denylist to common `x-api-key`, Google API-key, subscription-key, and AWS security-token aliases, with dedicated regression fixtures and aligned security/domain documentation. Current candidate: `2a0108f03d15f67df299dd534d0c55d6f9d259f5`; exact-head CI is pending, so the preceding green run does not yet verify this addition.

The built-in OpenAI Responses, Gemini generateContent, and Anthropic Messages adapters now reject non-completed/refusal/tool-action outcomes and malformed response shapes rather than treating partial text as a successful answer. Gemini's accepted `finish_reason` is exposed as normalized metadata. The Signal Laboratory shows each protocol's illustrative request and accepted response envelope, with its completion gate. The browser experience remains deterministic and offline; it does not call live providers or execute tools.

Human API/contract/security/package review remains required. PR #13 is still a separate draft candidate, 349 commits ahead and materially divergent; its behind count changes as development advances. See the [live compare](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/compare/development...feature/resumable-agent-turn-integration). It is not suitable for wholesale integration. StoryBuilder issue #26 received refreshed exact-head evidence in [comment #7719138773](https://github.com/TrentBest/StoryBuilder/issues/26#issuecomment-7719138773); destination-register ownership remains with StoryBuilder. Readiness remains `partial` and `canonicalRoute: null` pending browser/device review, separately authorized deployment, and independent public-route observation.

A green CI run is not release approval. No NuGet publication, public Pages deployment, PR merge, or branch deletion was performed.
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
