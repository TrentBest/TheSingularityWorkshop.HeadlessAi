# Exact-head verification checkpoint — 2026-12-17

This is an evidence snapshot, not a release or deployment authorization.

## Canonical source and CI

- Branch: `development`
- Exact source SHA: [`5f44a221e4a697034c77ba2cda86fda8ec9cef1e`](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/commit/c6f895b7ff8e492630f2031315361df752463f30)
- Exact-head Build/Test/Coverage/Pack: [run #50200280128](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/50206533398), run number 1308 — passed.
- Verified: restore, .NET 10 build, offline FakeEndpoint sample, tests/coverage, Codecov, package audit, quickstart compilation against the packed NuGet artifact, clean-consumer verification, and Pages artifact packaging.
- Pages packaging verified exact-source provenance, six-beat first-person scene declaration, shared Workshop/Jazz Hands contract, reduced-motion support, embedded module syntax, and artifact upload.
- NuGet publication and Pages deployment: skipped. The artifact is for review only.

The FakeEndpoint sample uses an in-memory HTTP handler, no credentials, and no network. It demonstrates a completed Responses-shaped result and synthetic HTTP 429, typed `Retry-After` metadata, and one provider attempt. It is not a live-provider compatibility test; retry and idempotency policy remain host-owned.

## Pages readiness

The Signal Laboratory is a first-person teaching experience, not a live provider console or .NET runtime execution. Its browser scene is deterministic fixture content. The current pinned Three.js browser renderer is explicitly provisional and does not satisfy the Workshop-owned Renderer/Visualize production requirement. Physics owns physical behavior; GUI/host owns input routing; StoryBuilder owns shared narrative and navigation.

StoryBuilder's `headlessai-signal-laboratory` destination remains `partial` with `canonicalRoute: null`. The exact-head handoff is [StoryBuilder issue #26 comment #7828021758](https://github.com/TrentBest/StoryBuilder/issues/26#issuecomment-7826687394). Production acceptance requires Workshop Renderer/Visualize integration, Physics/GUI/host integration, browser/device checks, explicit owner-authorized deployment, and independent public-route observation. No public Pages deployment is claimed.

## Branch and governance state

The live branch inventory contains five refs:

| Branch | Disposition |
|---|---|
| `development` | Canonical active source |
| `master` | Immutable-master incident: current head `7116a33701a90b747a18a067ccd7f58ba824a8cd` is one bot commit beyond baseline `431932ce0f62d84a507ec9664ef2e60d5bfe5c45`; do not rewrite without owner approval |
| `feature/resumable-agent-turn-integration` | Retain for selective salvage; PR #13 draft/open/unmerged |
| `docs/headlessai-ecosystem-adoption-assessment` | Unique assessment preserved in development; surplus ref awaits owner deletion |
| `fix/sith-policy-preserve-master` | Temporary PR #21 review ref; read-only behavior selectively ported, PR remains unmerged |

Sith run [#50206533031](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/50206533031) correctly fails closed on the five-ref inventory. No branch was deleted; no PR was merged. The read-only Sith workflow prevents future generated-evidence commits but does not undo the historical master mutation. No reset or force-push has been attempted.

PR #13 remains a divergent salvage source, not a merge candidate. Keep generic command proposals in CommandAi and durable lifecycle/authorization in the host/FSM_Execution. Any HeadlessAi turn exchange should return bounded provider output with immutable request/provider provenance. Review FSM_Serialization's public contract and published package before adopting any dependency.

## Next engineering slice

1. Continue the source/test review of provider request and response schema coverage, redirect behavior, endpoint trust, cancellation, and bounded metadata.
2. Define a minimal dependency-free provider-turn result only if a real host consumer requires it; write contract tests first and preserve the HeadlessAi/CommandAi/host boundary.
3. Replace the provisional browser renderer only through a real Workshop Renderer/Visualize integration, not a local production adapter.
4. Keep StoryBuilder's destination register and navigation under StoryBuilder ownership.
5. Keep branch deletion, PR merge, master repair, NuGet publication, and public Pages deployment owner-authorized.
