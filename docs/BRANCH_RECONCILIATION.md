<!-- The Singularity Workshop moniker -->
<p align="center">
  <a href="https://github.com/TrentBest">
    <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop — animated workshop moniker" width="720" />
  </a>
</p>

# Branch Reconciliation Ledger

**Audit date:** 2026-12-20 UTC  
**Repository:** `TrentBest/TheSingularityWorkshop.HeadlessAi`  
**Policy:** exactly two persistent branches: `development` (active work) and `master` (immutable published-package baseline).  
**Authority:** branch deletion, ref rewriting, PR merge, and package publication remain owner-controlled. Pages deployment is authorized from validated `development` only; deployment from any other branch remains prohibited.

## Latest live checkpoint — 2026-12-20 UTC

- Canonical `development`: `8bd5da97d7253f6654e37812d2dfb7f808e8a638` (`fix: reserve transport-controlled HTTP headers`).
- Exact-head Build/Test/Coverage/Pack run [#1327](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/50593914867) completed successfully. The `verify`, `pages-package`, and `pages-deploy / deploy` jobs passed; `publish_nuget` was skipped.
- The deployment job recorded source SHA `8bd5da97d7253f6654e37812d2dfb7f808e8a638` and reported the Pages environment URL: https://trentbest.github.io/TheSingularityWorkshop.HeadlessAi/. This confirms the GitHub deployment action, not independent browser/device acceptance; the public route has not yet been independently observed in this audit.
- Sith Policy run [#737](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/50593914801) failed closed because five branches remain. The current development workflow is read-only (`contents: read`), retains JSON/SVG evidence as a workflow artifact, and has no commit/push path. Its workflow blob is `a30c71034b7fd6646c8e33f78b0661db3ee40c90`.
- Live branch comparison: PR #13 branch is 349 commits ahead / 349 behind; PR #21 branch is 4 ahead / 85 behind; the closed-PR #16 assessment branch is 8 ahead / 349 behind. No PR was merged and no branch was deleted.
- The PR #21 read-only Sith workflow behavior is already present on `development`; the temporary branch remains for owner-controlled PR disposition, not because its code is missing.
- NuGet remains frozen. `master` remains untouched. StoryBuilder readiness remains partial pending production Workshop rendering/runtime integration and browser/device acceptance.

## Current live snapshot

The live GitHub inventory contains **five** branches. Sith requires exactly `development` and `master`.

| Branch | Current SHA | Role / disposition |
|---|---|---|
| `development` |  `8bd5da97d7253f6654e37812d2dfb7f808e8a638` | **KEEP** — canonical active implementation and documentation |
| `master` |  `13c44eab7d5ec641dd8caafbc75c18b6f5610e1e` | **PRESERVE / THIRD INCIDENT** — two bot-authored generated-evidence commits beyond the recorded baseline; do not rewrite without explicit owner approval |
| `feature/resumable-agent-turn-integration` | `c8d4002d17754f9c68331d4c8042c08109a97168` | **SALVAGE FIRST** — draft PR #13, divergent; no wholesale merge |
| `docs/headlessai-ecosystem-adoption-assessment` | `c01cdc024e39695ea70fbbc88ce275e2dcd54dc1` | **READY FOR OWNER DELETION** — PR #16 is closed; its unique assessment is preserved in development |
| `fix/sith-policy-preserve-master` | `2650aadbe07498ba96f73995522b53398f85797c` | **TEMPORARY REVIEW REF** — draft PR #21; its read-only workflow change has been ported directly to development |

### Immutable-master incident and remediation

The recorded master baseline was `431932ce0f62d84a507ec9664ef2e60d5bfe5c45`; the current head is `13c44eab7d5ec641dd8caafbc75c18b6f5610e1e`. Three bot-authored commits titled `chore: refresh Sith policy evidence` have since been added: [`7116a33701a90b747a18a067ccd7f58ba824a8cd`](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/commit/7116a33701a90b747a18a067ccd7f58ba824a8cd) directly after the baseline, [`7057f98c1849e5ca8c103ae7bdf8cd53879ccb5e`](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/commit/7057f98c1849e5ca8c103ae7bdf8cd53879ccb5e) directly after the first, and [`13c44eab7d5ec641dd8caafbc75c18b6f5610e1e`](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/commit/13c44eab7d5ec641dd8caafbc75c18b6f5610e1e) directly after the second. Each changes only `assets/sith-policy.json` (three additions and three deletions); the latest records Sith run [#731](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/50474063913). This is a repeated mutation of the immutable branch, not a repaired baseline. The active `development` Sith workflow is read-only and artifact-only, but the `master` branch still carries the older write-capable workflow. No reset, force-push, workflow dispatch, or corrective rewrite has been attempted.

The active Sith workflow was corrected directly on development in [`77ede6026e84abb80f7ec3c6499b73dd21da0066`](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/commit/77ede6026e84abb80f7ec3c6499b73dd21da0066). It now uses `contents: read`, contains no generated-evidence commit/push path, and uploads JSON/SVG evidence as a 30-day Actions artifact even when the policy check fails. Exact-head Sith run [#50199976708](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/50199976708) correctly failed the five-branch rule while successfully uploading artifact [17184235098](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/50199976708). Exact-head Build/Test/Coverage/Pack and Pages packaging [run #50199977080](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/50199977080) passed on the same source SHA; NuGet publication and Pages deployment were skipped.

This remediation prevents future Sith evaluations from writing generated evidence to either permanent branch. It does **not** restore the previous master baseline. Any restoration requires explicit owner authorization. PR #21 remains open/draft/unmerged; its behavior was selectively ported, not merged.

## Exact-head verification status

- Current development head at the prior checkpoint was `3a75a3ee7fc2f1907358de47f382087e69d7bba8`; the latest live head is recorded above and in the 2026-12-20 checkpoint below.
- Exact-head Build/Test/Coverage/Pack run [#1321](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/50420491107) passed, including `verify` and `pages-package`; NuGet publication and Pages deployment were skipped.
- Read-only Sith run [#731](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/50474063913) correctly failed closed because five branches remain; it uploaded its evidence artifact and did not mutate refs.
- The prior exact-head source verification at `77ede6026e84abb80f7ec3c6499b73dd21da0066` passed run #50199977080, including build, offline FakeEndpoint, tests/coverage, package audit, quickstart, clean-consumer verification, and Pages packaging.
- The FakeEndpoint sample uses an in-memory handler, requires no credentials, makes no network calls, and demonstrates both a completed Responses-shaped exchange and a synthetic HTTP 429 with typed `Retry-After` metadata and exactly one attempt.
- The Pages artifact is a review artifact only. No NuGet publication or Pages deployment is claimed.

## PR #13 — resumable agent turns

[PR #13](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/pull/13) remains draft/open/unmerged. The live comparison against development reports **349 candidate-only commits / 349 commits behind**, with merge base `df1f4d1cfeaa7adb4fae4d6589e2ae3f60933094`. The 47-file candidate contains useful bounded turn-envelope, canonical request, executor, provider comparison, accepted-CiAi-report/source-artifact context, binary framing, and extensive test work. It is not a merge candidate.

Selective reconciliation rules:

1. Preserve the immutable request/provenance ideas only where they complement current `HeadlessAiRequestSnapshot` v1 rather than forking its canonical identity.
2. The candidate envelope requires an `AuthorizedBranch` feature ref. Redesign lineage around immutable commit identities and host-verified ref facts; do not create a third branch.
3. The candidate's `HeadlessAiAgentOperationProposal` / `HeadlessAiAgentTurnProposal` duplicates generic command-proposal ownership. CommandAi owns that vocabulary. A HeadlessAi exchange should return bounded provider output plus immutable request/provider provenance; the host interprets it through CommandAi and its own authorization/evidence path.
4. The candidate executor parses and validates a HeadlessAi-specific proposal and reattaches accepted-CiAi report lineage. That is host-level orchestration, not a provider adapter responsibility. Do not port it wholesale.
5. The binary codec introduces an FSM_Serialization dependency. Verify its public stream contract, published package availability, compatibility, and release cascade before adoption.
6. Do not import stale project metadata such as the candidate's `0.1.0-alpha.2` package version.

No PR #13 code has been merged or cherry-picked wholesale. Keep it as a salvage source until each independently justified slice is reconciled, tested, and validated on an exact development SHA.

## PR #21 — read-only Sith workflow

[PR #21](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/pull/21) remains draft/open/unmerged on `fix/sith-policy-preserve-master`. Its useful change was selectively ported directly to development in commit `77ede6026e84abb80f7ec3c6499b73dd21da0066`. The temporary branch remains until the owner resolves the review; no merge or branch deletion is implied by the port.

## PR #16 — ecosystem adoption assessment

PR #16 is closed as superseded, not merged. Its unique 338-line assessment is preserved in development at [`42defde9899102b0ac0ab5d944035b003590353a`](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/commit/42defde9899102b0ac0ab5d944035b003590353a) as `docs/ecosystem/HEADLESSAI_ECOSYSTEM_ADOPTION_ASSESSMENT.md`. It remains a dated advisory snapshot, not a current audit. The surplus branch `docs/headlessai-ecosystem-adoption-assessment` is ready for owner deletion after review; the available action surface does not expose branch deletion.

## StoryBuilder and Pages coordination

StoryBuilder owns the destination register, shared navigation, and narrative continuity. The `headlessai-signal-laboratory` destination remains `partial` with `canonicalRoute: null`. StoryBuilder has been asked to refresh its evidence to HeadlessAi source `77ede6026e84abb80f7ec3c6499b73dd21da0066` and Pages artifact run #50199977080.

The scene is a deterministic browser teaching fixture; it does not execute the .NET assembly or call live providers. The current browser renderer is not accepted as production Workshop Renderer/Visualize integration. Keep readiness partial and route null until production rendering/runtime acceptance, browser/device checks, separately authorized deployment, and independent public-route observation are complete.

## Ordered reduction sequence

1. Keep `development` and `master` as the only intended persistent branches; do not rewrite master without explicit owner approval.
2. Verify the read-only Sith workflow remains artifact-only and fail-closed.
3. Review PR #13 in bounded slices; preserve only capabilities that belong to HeadlessAi and pass exact-head tests.
4. Retain PR #21's branch only until the owner resolves its review; its behavior is already on development.
5. Preserve PR #16's dated assessment, then request owner deletion of its surplus branch.
6. Keep StoryBuilder's destination and route evidence tied to a verified artifact; do not claim deployment from packaging alone.
7. Re-run live branch inventory and Sith after owner-authorized branch cleanup; require exactly `development` and `master`.

## Guardrails

- Never automatically delete a branch, merge a PR, rewrite a ref, or publish a NuGet package. Pages deployment is authorized only from validated `development`; never deploy from another branch.
- `master` is immutable; generated policy evidence belongs in Actions artifacts, not repository commits.
- PR and artifact success are not substitutes for exact-head development validation.
- A Pages artifact is not a public deployment; a destination link is not proof of runtime integration.
- Preserve domain ownership: HeadlessAi handles provider invocation and protocol normalization; CommandAi owns generic proposals; CiAi owns ADP admission/evidence policy; FSM_Execution owns durable workflow orchestration; StoryBuilder owns shared narrative and navigation.
