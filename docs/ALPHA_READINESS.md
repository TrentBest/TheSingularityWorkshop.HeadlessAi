<!-- The Singularity Workshop moniker -->
<p align="center">
  <a href="https://github.com/TrentBest">
    <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop — animated workshop moniker" width="720" />
  </a>
</p>

# Alpha Readiness — HeadlessAi

> **Purpose:** prepare a first release that is genuinely useful, understandable, and testable. “Alpha” describes maturity and the need for real-world feedback; it is not a reason to artificially withhold coherent functionality.



## Current development checkpoint — 2026-12-13 UTC

The verified canonical development head is `2c0a7746c05aa5ce3ef3cbe9334a5f60d38bc3d4`, validated by exact-head [Build, Test, Coverage, and Pack run #1039](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49149922628). Restore, .NET 10 Release build, tests with coverage, Codecov upload, package pack/audit, quickstart compilation against the packed artifact, clean-consumer verification, and Pages artifact packaging all passed.

The same run packaged a `github-pages` artifact; it did **not** deploy the public site. The preceding documentation candidate was also verified by [run #1044](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49150086462); this readiness refresh will receive its own exact-head CI. NuGet publication remains deliberately disabled by the workflow. The Pages deployment gate and deploy job were skipped. The packed package is a verification artifact, not a published release.

[Sith Policy run #441](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49149922363) failed because four branches remain: `development`, `master`, `feature/resumable-agent-turn-integration`, and `docs/headlessai-ecosystem-adoption-assessment`. The permanent branch pair remains `development` + `master`; surplus branches were preserved for owner review.

The built-in OpenAI Responses, Gemini generateContent, and Anthropic Messages adapters now reject non-completed/refusal/tool-action outcomes and malformed response shapes rather than treating partial text as a successful answer. Gemini's accepted `finish_reason` is exposed as normalized metadata. The Signal Laboratory shows each protocol's illustrative request and accepted response envelope, with its completion gate. The browser experience remains deterministic and offline; it does not call live providers or execute tools.

Human API/contract/security/package review remains required. PR #13 is still a separate draft candidate. GitHub compare last checked 2026-12-13 reports it 349 commits ahead and substantially diverged from development; the behind count changes as development advances. See the [live compare](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/compare/development...feature/resumable-agent-turn-integration). It is not suitable for wholesale integration. StoryBuilder's destination remains `readiness: partial` and `canonicalRoute: null`; its registry evidence must be refreshed to this verified source before any deployment readiness claim.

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

The built-in provider adapters are currently text-focused and non-streaming. The list above describes the present foundation, not a claim that the whole useful HeadlessAi domain is finished.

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
