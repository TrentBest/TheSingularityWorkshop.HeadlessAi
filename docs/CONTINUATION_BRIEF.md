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

**Responsibility split:** the host/Execution layer owns lifecycle, durable replay/idempotency, orchestration, authorization, budgets, and action handoff. CiAi supplies CI facts; HeadlessAi preserves evidence references as untrusted, provenance-bearing input. FSM_Serialization supplies the shared binary stream boundary. HeadlessAi must not introduce a competing stream abstraction or depend on Execution/CiAi.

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
- **Verified checkpoint at this document update:** `f3aeb3b9d5e1fdaf9f0b54dab12fea7d3b1f4b1d` passed exact-head [run #968](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/48237348909), including source build/tests/coverage, published-dependency package verification, archive audit, clean-consumer build, and Pages artifact validation. The downloaded Pages artifact was inspected and its visible SHA/run proof matched this exact candidate. NuGet publication and Pages deployment were skipped. This is a dated checkpoint, not a live branch-head pointer; use PR #13 for the current head and require exact-head verification for any later commit.
- Run #917 passed the source build, tests/coverage, exact-candidate package verification against the published dependency allowlist, package archive audit, clean-consumer build, and Pages artifact validation. Run #918 independently passed the PR validation path. The package and Pages outputs are review artifacts only; no package was published.
- The Pages artifact validates the Signal Laboratory entry point, five-beat cinematic and controls, adapter fixtures, trust-boundary disclosures, and inline script. Its visible proof strip is stamped with the exact candidate SHA and workflow run identity at build time. The deploy job was skipped. No public Pages route is claimed.
- **BLOCKED — owner-controlled branch policy:** [Sith Policy run #337](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/47988004218) failed because the repository currently has four branches: `master`, `development`, `feature/resumable-agent-turn-integration`, and `docs/headlessai-ecosystem-adoption-assessment`. The policy expects exactly `master` and `development`. No branch was deleted; branch disposition remains owner-controlled.
- The current PR includes short-local-branch validation and regression tests rejecting `refs/heads/*`, `origin/*`, and `refs/remotes/origin/*` aliases for the isolated candidate-branch field. The host still verifies branch existence and authorization.
- The accepted CiAi report wire schema is `ciai.test-results.v1`, distinct from the `ciai.test-results` capability identifier. HeadlessAi validates exact-byte digest and task/candidate binding but cannot authenticate the host's acceptance of the report.
- The binary frame is versioned: 43-byte header (`HAIB` magic, kind, version, payload length, SHA-256 digest), with 2,000,000-byte request and 40,000,000-byte comparison payload limits. The digest detects corruption; it is not authentication.
- StoryBuilder issue [#26](https://github.com/TrentBest/StoryBuilder/issues/26) contains the shared-grammar coordination and destination proposal `headlessai-signal-laboratory`. The latest exact-head evidence has now passed; StoryBuilder still owns adding the destination to its roster/register.
- The Pages workflow builds review artifacts for validated push/PR candidates. Deployment requires manual `workflow_dispatch` on `development` with `deploy_pages=true` and an exact `candidate_sha` match. No deployment is included in this work.
- No merge, release, NuGet publication, Pages deployment, or write to `master` or `development` is included.

## World-space presentation coordination

GUI's `development` branch now has the immutable `GuiWorldSurface` placement descriptor. It does not render or interact by itself. The planned HeadlessAi Signal Laboratory console must be composed from Visualize scene geometry, GUI semantic content, Renderer representation, FSM_UserIO physical observations, and host-owned hit testing, focus, authorization, routing, and lifecycle. Until that vertical slice is proven, Pages remains a 2D offline review instrument; do not claim a 3D deployment.

## Next logical work

1. Continue the public API, security, and serialization edge-case review; retain strict rejection of unsupported schema/frame versions.
2. Review generated XML docs and the agent-turn guide against the implemented public API; keep examples compiling and claims bounded.
3. Confirm the FSM_Execution consumption boundary: Execution owns durable replay/idempotency, conversation history, authorization, bounded iteration, and action handoff.
4. Keep the optional bounded artifact HTTP adapter separate until FSM_REST supplies the shared bounded streaming/binary contract tracked in FSM_REST issue #13 and HeadlessAi issue #12.
5. Expand benchmarks only for stable, meaningful operations; make no performance claim without reproducible baselines.
6. Complete StoryBuilder-owned destination registration and browser review; keep PR #13 draft until integration review is complete, and do not merge or publish without explicit user authorization.

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
