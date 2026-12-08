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
- `.github/workflows/build.yml`: development-source checkout, restore, Release build, tests, and coverage/Codecov. Development CI does not pack or publish NuGet artifacts.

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
- Current branch inventory at the December 7 review: `master`, `development`, `feature/resumable-agent-turn-integration`, and `docs/headlessai-ecosystem-adoption-assessment`. Sith policy requires exactly the first two. Branch disposition is owner-controlled; do not delete branches autonomously.
- The December 7 CiAi contract correction changes the accepted report schema to `ciai.test-results.v1`, distinct from the `ciai.test-results` capability identifier. Its source, fixtures, and guide were updated together.
- The immediately preceding candidate `35fdabda65af3b17e4dd1978ee286d07df14a13f` passed source build/test/coverage and non-publishing exact-package verification in [push run #808](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/47042064699) and [PR run #809](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/47042068997). Those runs predate the schema correction and do not verify the corrected source.
- Corrected source candidate `eb293f9587e9d13980e7c5589eb8804d31bf21c0` passed source build/test/coverage and non-publishing package verification, including archive audit and clean-consumer build, in [run #822](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/47941293909). Review artifact digest: `sha256:916f7c46c9eb9bf4981a814954795e12f8f2e8f508ebade9aca88e1c57438e80`.
- Documentation-updated candidate `43808298c726949096bc1bff107f1b72478f0b55` also passed source build/test/coverage and non-publishing package verification in [run #826](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/47941431455). Review artifact digest: `sha256:b438d8a73f6332f620ac41b6f0f36f23123fdd9e2907384929f5b90975d35474`.
- Evidence-refreshed head `b91da46f1f0ecb9479ec24e22ac68a5e64f20466` passed source build/test/coverage and non-publishing package verification in [run #828](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/47941530828). Review artifact digest: `sha256:b93e085f9dea1676ac0fee7d3054d1ee7d081a2fed9a887ae586c3393fc9d959`.
- A subsequent release-evidence documentation refresh advanced the live PR head; its exact-head workflow is tracked from the live PR and must complete before claiming that newest SHA is verified.
- The candidate workflow restores/builds/tests against the approved published FSM_Serialization 1.0.0 dependency, packs one candidate, audits the archive, verifies a clean consumer, and uploads a review artifact. It has no NuGet publication step.
- The Pages artifact job runs after successful source/package verification on push and PR candidates, including feature branches, so the visitor experience can be reviewed without publishing it. The reusable Pages deploy job runs only on a manual `workflow_dispatch` against `development` with `deploy_pages=true`; ordinary pushes and PRs never deploy. No deployment is included in this work.
- No merge, release, deployment, or write to `master` or `development` is included.

## Next logical work

1. Review the v1 contracts and binary codec for domain completeness, edge cases, and public API clarity; retain strict rejection of unsupported schema/frame versions.
2. Review generated XML docs and the agent-turn guide against the implemented public API; keep examples compiling and claims bounded.
3. Confirm Foundry's consumption boundary: Foundry owns durable replay/idempotency, conversation history, authorization, bounded iteration, and action handoff.
4. Keep the optional bounded artifact HTTP adapter separate until FSM_REST supplies the shared bounded streaming/binary contract tracked in FSM_REST issue #13 and HeadlessAi issue #12.
5. Expand benchmarks only for stable, meaningful operations; make no performance claim without reproducible baselines.
6. Keep PR #13 draft until integration review and any follow-up changes are complete; do not merge or publish without explicit user authorization.

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
