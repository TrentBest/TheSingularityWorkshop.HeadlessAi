# Exact-head verification checkpoint — 2026-12-17

This checkpoint supersedes the older pending-sample statements in the domain ledger for the verified source state below. It is an evidence snapshot, not a release or deployment authorization.

## Canonical source and CI

- Branch: `development`
- Exact source SHA: [`2858e58f0671cb0af8ed63690de1de8d258ebbb5`](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/commit/2858e58f0671cb0af8ed63690de1de8d258ebbb5)
- Commit: `docs: make offline sample link package-safe`
- Exact-head verification: [Build/Test/Coverage/Pack run #1300](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/50199469477) — passed.
- Verified stages: restore, build, offline FakeEndpoint sample, tests/coverage, coverage upload, package, packed-artifact audit, quickstart compilation against the package, clean-consumer verification, and package artifact upload.
- Pages packaging job: passed its exact-source checkout, provenance stamp, 3D FPS/shared-Workshop-contract checks, embedded scene syntax check, template removal, and artifact upload.
- NuGet publication and Pages deployment: skipped. The artifacts are review outputs only; no package release or public route is claimed.

The FakeEndpoint sample exercises a completed Responses-shaped response and a synthetic HTTP 429 through the real adapter/agent path with an in-memory handler. It makes no network calls and needs no credentials. It demonstrates one provider attempt and exposes typed Retry-After metadata without taking retry authority away from the host.

## Current branch and reconciliation state

The live GitHub branch inventory contains five refs:

| Branch | Disposition |
|---|---|
| `development` | Canonical active source |
| `master` | Policy breach observed: current head `7116a33701a90b747a18a067ccd7f58ba824a8cd` is one bot commit beyond recorded baseline `431932ce0f62d84a507ec9664ef2e60d5bfe5c45`; do not rewrite without owner approval |
| `feature/resumable-agent-turn-integration` | Retain for selective salvage; PR #13 remains draft/open/unmerged |
| `docs/headlessai-ecosystem-adoption-assessment` | Assessment is preserved in development; surplus ref awaits owner deletion |
| `fix/sith-policy-preserve-master` | Temporary PR #21 review ref; read-only evidence proposal remains unmerged |

Sith run [#708](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/50199469026) correctly fails closed while the five-ref inventory violates the exact `development` + `master` rule. No branch was deleted and no pull request was merged. **Master immutability incident:** live history shows bot commit [`7116a337`](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/commit/7116a33701a90b747a18a067ccd7f58ba824a8cd), `chore: refresh Sith policy evidence`, directly on `master`, parented by `431932ce0f62d84a507ec9664ef2e60d5bfe5c45`. The commit changes only `assets/sith-policy.json` (three additions and three deletions) and was authored by `github-actions[bot]`. This violates the immutable-master rule even though it is generated evidence. Do not force-reset or otherwise rewrite the ref without explicit owner authorization. The corrective design is the read-only PR #21 workflow, which remains unmerged; verify that every active workflow path no longer writes generated evidence to `master` before considering any future branch cleanup.

The live compare for PR #13 now reports 349 candidate-only commits and 322 commits behind `development` (merge base `df1f4d1cfeaa7adb4fae4d6589e2ae3f60933094`). Treat it as a divergent salvage source, not a merge candidate. Preserve bounded turn/executor, provenance, comparison, and test ideas only through independently reviewed slices. Keep generic command-proposal ownership in CommandAi, avoid the candidate's branch-ref requirement under Sith, and verify FSM_Serialization's public/package contract before considering its codec.

## StoryBuilder / Signal Laboratory

StoryBuilder's destination register currently identifies **HeadlessAi — Signal Laboratory** as `partial`, with `canonicalRoute: null`. Its checked destination evidence still points to older source revision `414ea8b37fc705296cb8de388e5ed344e1290e17`; StoryBuilder should refresh the source evidence to this exact verified head and run #1300 when reconciling the register/roster.

The Pages artifact proves packaging and contract checks, not production runtime integration. The browser scene remains a deterministic teaching fixture: it does not execute the .NET assembly or call live providers. The current renderer is not accepted as the production Workshop Renderer/Visualize integration. Keep the destination partial and route null until the Workshop-owned rendering/runtime acceptance, browser/device checks, authorized deployment, and independent public-route observation are complete.

## Next engineering slice

1. Reconcile the selective PR #13 design against current development contracts without importing stale project/package metadata or violating CommandAi/FSM_Execution/CiAi ownership.
2. Choose one dependency-free, independently testable bounded-turn capability (if it remains justified by a real host consumer); write contract tests before expanding public API.
3. Refresh the main domain ledger and branch ledger from verified facts in one deliberate documentation batch, rather than chasing every transient PR count.
4. Keep StoryBuilder's register and shared navigation under StoryBuilder ownership.

