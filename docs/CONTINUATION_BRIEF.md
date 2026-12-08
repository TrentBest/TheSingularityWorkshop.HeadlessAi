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
- `.github/workflows/build.yml`: development-source checkout, restore, Release build, tests/coverage, exact-candidate package archive audit, clean-consumer verification, and review-artifact upload. No NuGet publication is performed.

## Bounded agent-turn exchange boundary

- `HeadlessAiAgentTurnEnvelope` carries bounded task/conversation identity, isolated branch and commit provenance, expiry, idempotency identity, evidence references, and resource limits. It is a request contract, not a durable scheduler or an authorization token.
- `HeadlessAiAgentTurnRequest` validates and snapshots canonical request JSON once; providers share the immutable request and SHA-256 fingerprint.
- `HeadlessAiAgentTurnExecutor` performs one provider invocation. It does not retry, deduplicate, authorize actions, or own durable conversation state. Structured operation proposals remain untrusted host-reviewed suggestions.
- `HeadlessAiAgentTurnComparison` preserves independent provider results and explicitly attributed assessments; it does not infer consensus or choose a winner.
- `HeadlessAiAgentTurnComparisonSnapshot` captures a bounded canonical comparison payload.
- `HeadlessAiAgentTurnBinaryCodec` frames request and comparison snapshots over the `FSM_Serialization` project reference and `IBinaryStream`.

The binary frame uses a 43-byte header (`HAIB` magic, kind, version, payload length, SHA-256 digest), with a 2,000,000-byte request payload limit and a 40,000,000-byte comparison payload limit. The digest detects corruption; it is not a signature or authentication mechanism. The host owns stream lifetime, storage, encryption, access control, and retention.

**Responsibility split:** Foundry owns lifecycle, durable replay/idempotency, orchestration, authorization, budgets, and action handoff. CiAi supplies CI facts; HeadlessAi preserves evidence references as untrusted, provenance-bearing input. FSM_Serialization supplies the shared binary stream boundary. HeadlessAi must not introduce a competing stream abstraction or depend on Foundry/CiAi.

## Current implementation slice

- Endpoint profiles and reusable agent templates.
- Raw text, delegate-based, and JSON adapter extension points.
- Direct HTTP adapters for OpenAI Responses, Gemini generateContent, and Anthropic Messages.
- Request-time header resolution, cancellation, timeouts, and bounded response bodies.
- Usage metadata extraction for supported response fields.
- Fixture-based provider request/response and agent-turn contract/codec tests.
- BenchmarkDotNet project and CI build/test/coverage plus non-publishing exact-candidate package verification. The candidate workflow can pack and upload a review artifact; it does not publish NuGet or deploy Pages on feature-branch pushes.

The built-in adapters currently focus on basic text requests. Streaming, rich multimodal inputs, full provider tool semantics, broad error-envelope normalization, explicit redirect policy, retry policy, and host-level rate/cost budgets remain future work or host responsibilities.

## Current branch and review posture

- Active integration: [PR #13](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/pull/13), from `feature/resumable-agent-turn-integration` into `development`; it remains draft and unmerged.
- Last exact-head verified checkpoint: `0d52e9115d4842401e4bc64cf521a69c1ff8eae8`, 292 commits ahead / 0 behind `development`. Current PR head: `a8ef88911793766e0f730971efc0ec48e682c464`, 309 commits ahead / 0 behind; exact-head push run [#908](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/47987853002) is queued. The follow-up rejects full Git refs and remote-tracking aliases for `AuthorizedBranch`, adds regression tests, introduces the five-beat silent Pages arrival and CI contract checks, pins remaining Actions references, and removes the undeployed public-route link from README. The new head must not inherit the prior pass.
- Current branch inventory: `master`, `development`, `feature/resumable-agent-turn-integration`, and `docs/headlessai-ecosystem-adoption-assessment`. Sith Policy requires exactly the first two. The two additional branches correspond to open draft PRs #13 and #16; branch disposition remains owner-controlled. No branch has been deleted.
- **PASS** exact-head [push run #879](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/47955355233) and [PR run #880](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/47955364679) on `0d52e9115d4842401e4bc64cf521a69c1ff8eae8`. Both passed source build/tests/coverage, non-publishing package verification, package archive audit, clean-consumer build, and Pages artifact validation.
- Both exact-head runs uploaded `github-pages` (7,716 bytes) and `headlessai-verified-nupkg` (197,501 bytes). The run #879 Pages artifact was downloaded and inspected. Pages deployment was skipped; no public route is claimed.
- **BLOCKED** [Sith Policy run #314](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/47955354887): four branches remain instead of exactly `master` and `development`. This is an owner-controlled branch-governance gate, not a source build/test failure.
- The current follow-up adds short-local-branch validation and regression tests for `refs/heads/*`, `origin/*`, and `refs/remotes/origin/*` aliases. Exact-head validation is pending for these new commits; prior green runs are not evidence for the current head.
- The accepted CiAi report wire schema is `ciai.test-results.v1`, distinct from the `ciai.test-results` capability identifier. HeadlessAi validates exact-byte digest and task/candidate binding but cannot authenticate the host's acceptance of the report.
- The binary frame is genuinely versioned: 43-byte header (`HAIB` magic, kind, version, payload length, SHA-256 digest), with 2,000,000-byte request and 40,000,000-byte comparison payload limits. The digest detects corruption; it is not authentication.
- The repository's Pages surface is now the **Signal Laboratory**: animated host → adapter → endpoint signal path, deterministic OpenAI Responses / Gemini generateContent / Anthropic Messages request fixtures, explicit host authority boundary, and pinned source evidence. The browser makes no provider calls and does not execute the .NET assembly.
- StoryBuilder issue #26 contains the shared-grammar coordination, destination proposal `headlessai-signal-laboratory`, and implementation checkpoint. HeadlessAi is not yet registered in StoryBuilder's roster/destination register; StoryBuilder owns that registration.
- The Pages workflow builds review artifacts for validated push/PR candidates. Deployment requires manual `workflow_dispatch` on `development` with `deploy_pages=true`; the workflow requires `candidate_sha` to equal the exact dispatched `github.sha`. No deployment is included in this work.
- No merge, release, NuGet publication, Pages deployment, or write to `master` or `development` is included.

## Next logical work

1. Continue the public API, security, and serialization edge-case review; retain strict rejection of unsupported schema/frame versions.
2. Review generated XML docs and the agent-turn guide against the implemented public API; keep examples compiling and claims bounded.
3. Confirm Foundry's consumption boundary: Foundry owns durable replay/idempotency, conversation history, authorization, bounded iteration, and action handoff.
4. Keep the optional bounded artifact HTTP adapter separate until FSM_REST supplies the shared bounded streaming/binary contract tracked in FSM_REST issue #13 and HeadlessAi issue #12.
5. Expand benchmarks only for stable, meaningful operations; make no performance claim without reproducible baselines.
6. Complete StoryBuilder-owned destination registration and browser review; keep PR #13 draft until integration review is complete, and do not merge or publish without explicit user authorization.

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
