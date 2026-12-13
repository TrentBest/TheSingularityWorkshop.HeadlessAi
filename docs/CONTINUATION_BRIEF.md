<!-- The Singularity Workshop moniker -->
<p align="center">
  <a href="https://github.com/TrentBest">
    <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop — animated workshop moniker" width="720" />
  </a>
</p>

# Continuation Brief — HeadlessAi

## Purpose

HeadlessAi is a standalone .NET HTTP-agent toolkit. It configures endpoint-specific HTTP requests and responses and lets hosts create lightweight agent instances from reusable profiles/templates. It is not itself a model, workflow engine, permission system, memory store, or execution loop.

## Architecture invariants

- Keep endpoint-specific schemas explicit; do not force all providers into one JSON body.
- Share an injected HttpClient; agent instances must not own independent connection pools.
- Keep ProtocolAi and GrammarAi optional. HeadlessAi must work without them and must not depend on TheForge, FSM_COS, or FSM_API.
- The host owns roles, memory, scheduling, permissions, budgets, validation, tool mediation, and consequential actions.
- Treat model output as untrusted data, never as permission to execute.
- Use request-time header providers for rotating secrets; avoid secret-bearing diagnostics.
- Bound response bodies, timeouts, and cancellation behavior.
- Never claim token savings, accuracy, hallucination reduction, or performance improvement without reproducible measurements.
- Never publish to NuGet without explicit user approval. CI publication must remain disabled by default.

## Current repository structure

- src/TheSingularityWorkshop.HeadlessAi/: library contracts and provider adapters.
- tests/TheSingularityWorkshop.HeadlessAi.Tests/: deterministic fixture-based tests.
- benchmarks/TheSingularityWorkshop.HeadlessAi.Benchmarks/: local BenchmarkDotNet baselines.
- docs/: problem domain, theory, architecture, usage, provider adapter, security, performance, use cases, measurement, and roadmap documentation.
- .github/workflows/build.yml: restore, Release build, tests, coverage/Codecov, package pack, and artifact upload; no publish step enabled.

## Current implementation slice

- Endpoint profiles and reusable agent templates.
- Additive `HeadlessAi.Configure(...)` fluent facade; `BuildTemplate()` and `Build(HttpClient)` compose the same validated profile/template contracts. The host still owns and injects `HttpClient`; request-time secrets remain behind `IHeadlessAiRequestHeaderProvider`.
- Raw text, delegate-based, and JSON adapter extension points.
- Direct HTTP adapters for OpenAI Responses, Gemini generateContent, and Anthropic Messages.
- Request-time header resolution, cancellation, timeouts, and bounded response bodies.
- Usage metadata extraction for supported response fields.
- Fixture-based provider request/response tests.
- BenchmarkDotNet project and CI coverage/pack workflow.

The built-in adapters currently focus on basic text requests. Streaming, rich multimodal inputs, full provider tool semantics, broad error-envelope normalization, explicit redirect policy, retry policy, and host-level rate/cost budgets remain future work or host responsibilities.

## Current branch and review posture

Canonical implementation work remains on `development`; the permanent branch model is exactly `development` and `master`. The live inventory currently contains four branches: `development`, `master`, `feature/resumable-agent-turn-integration`, and `docs/headlessai-ecosystem-adoption-assessment`. Sith Policy correctly reports non-compliance until the two extra branches are dispositioned by the owner. No branch has been deleted.

- **PR #13** is a draft/open review candidate for the resumable agent-turn contracts and Signal Laboratory experience. It is not part of canonical `development`. As of 2026-12-12 it spans 47 changed files and compares 349 commits ahead / 1 behind current `development`; do not treat it as a routine merge or merge the entire snapshot without deliberate reconciliation.
- **PR #16** is the draft/open ecosystem adoption assessment. Its recommendations are advisory; they do not authorize consumer dependency changes or implementation in other repositories.
- The PR #13 candidate's exact-head build/test/coverage, non-publishing package audit, clean-consumer build, and Pages artifact validation have passed. This does not make the candidate merged, released, or deployed.
- The canonical `development` Pages entrypoint now uses the Signal Laboratory experience: cinematic opening, animated signal path, deterministic interactive protocol fixtures, trust-boundary explanation, and links to the actual implementation. The page is self-contained and explicitly makes no live provider calls or credential use. Its content was selectively adapted from the draft PR experience; agent-turn/provenance/binary-frame claims were removed because those contracts are not canonical `development` implementation. StoryBuilder coordination is tracked in [issue #21](https://github.com/TrentBest/StoryBuilder/issues/21).

Canonical `development` Pages pushes may validate and upload an artifact, but they do not publish the public site. Deployment requires an explicit `workflow_dispatch` with `deploy_pages=true`; the input defaults to false. NuGet publication remains disabled by default and still requires explicit owner authorization.

Latest code + Pages implementation checkpoint (before this continuation-brief-only follow-up): `aaa2b329c5e8dd0be6e90af87c0b458f467d6f9a`. Build/test/coverage/pack run [#49075933940](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49075933940) is queued; the prior verified baseline is `a9c2011772b90f7bcfc3823948d7556018c350f6` / [run #48948641850](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/48948641850). Do not mark the fluent API or new Pages artifact verified until the exact latest head completes CI.

Do not merge, publish, deploy, delete branches, or rewrite refs without the owner's explicit authorization for that operation. After every meaningful batch, verify CI against the exact current branch head and report what did and did not run.

## Next logical work

1. Run CI on exact latest head `aaa2b329c5e8dd0be6e90af87c0b458f467d6f9a` and fix all warnings/errors; confirm `pages-deploy` remains skipped.
2. Audit provider adapters against current official endpoint schemas and add malformed/error-envelope fixtures.
3. Audit package metadata, XML docs, license, changelog, repository links, and packed package contents.
4. Expand benchmark cases and capture a baseline; do not convert intended performance into claims.
5. Design optional ProtocolAi/GrammarAi evaluation harness and collect reproducible token/quality results.
6. Decide and document retry, redirect, concurrency, and budget boundaries before implementation.
7. Keep NuGet publication disabled until the user explicitly approves a release.

---

## Latest canonical checkpoint — 2026-12-13 UTC

- **Canonical development HEAD:** `107e7fef68bded67d8280651799a6e553b3b84f2`, commit message: `Clarify fluent example credential provider reuse`.
- **Exact-head verification:** [Build, Test, Coverage, and Pack run #993](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49076195877) completed successfully. The verification and Pages artifact packaging jobs passed; NuGet publication and public Pages deployment were skipped. The clean .NET 10 consumer build completed with zero warnings and zero errors. The uploaded package is a review artifact, not a published release.
- **Sith Policy:** [run #395](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49076195741) failed because four persistent branches remain. The current inventory and owner-controlled dispositions are recorded in [BRANCH_RECONCILIATION.md](BRANCH_RECONCILIATION.md). No branch was deleted.
- **PR #13:** draft/open, head `c8d4002d17754f9c68331d4c8042c08109a97168`; currently 349 commits ahead / 19 behind canonical development. Its earlier exact-head evidence does not verify the current canonical development head. The branch is divergent and must not be merged wholesale.
- **PR #16:** draft/open, head `c01cdc024e39695ea70fbbc88ce275e2dcd54dc1`; currently 8 commits ahead / 19 behind development. Its ecosystem recommendations remain advisory.
- **StoryBuilder coordination:** HeadlessAi's public identity remains the Signal Laboratory: a repository-owned instrument for explaining provider invocation, protocol adaptation, trust boundaries, and failure behavior. The shared Workshop Pages grammar is tracked in [StoryBuilder issue #26](https://github.com/TrentBest/StoryBuilder/issues/26); HeadlessAi's role-specific request is [issue #19](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/issues/19). StoryBuilder owns shared navigation and roster registration; HeadlessAi owns its source-grounded content and evidence. The current workflow only validates and packages the static Pages artifact. Do not claim a new public deployment or canonical visitor-map registration until those actions are separately verified.
- **Next engineering focus:** keep the provider invocation boundary small and provider-neutral; audit adapter protocol/error edge cases and security constraints against source and deterministic fixtures; then reconcile any useful PR #13 contracts in small reviewed slices. Durable workflow lifecycle, independent evidence acceptance, authorization, budgets, idempotency, repository operations, and consequential actions remain host / FSM_Execution responsibilities.

No merge, release, NuGet publication, Pages deployment, branch deletion, or canonical-ref rewrite has been performed.
  
<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>
