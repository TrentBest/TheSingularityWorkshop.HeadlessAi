<!-- The Singularity Workshop moniker -->
<p align="center">
  <a href="https://github.com/TrentBest">
    <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop — animated workshop moniker" width="720" />
  </a>
</p>

# Branch Reconciliation Ledger

**Audit date:** 2026-12-16 UTC  
**Repository:** `TrentBest/TheSingularityWorkshop.HeadlessAi`  
**Policy:** exactly two persistent branches: `development` (active work) and `master` (immutable published-package baseline, subject to verified package history).  
**Disposition:** salvage-first reduction plan recorded in [issue #20](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/issues/20). PR #16 is closed as superseded and its unique document is preserved in `development`; its branch remains for owner deletion. PR #13 remains salvage-only. PR #21 is the temporary read-only Sith workflow fix. No branch has been deleted, merged, or rewritten.

## Canonical branch snapshot

| Branch | Current SHA | Role |
|---|---|---|
| `development` | `5d77fef55885837c5717f4353a87738e495b874b` | Active implementation and documentation |
| `master` | `01ce4ab8774c1cc1eb2f9cd5f54999dba3872a3e` | Preserve as immutable published-package baseline; no rewrite |

The comparison is **449 commits ahead / 57 commits behind** for `development` relative to `master` (merge base `9dbac04c239a983b5b6020d36df8e56bf19a87bb`). This divergence is not authorization to reconcile refs. Keep `master` untouched.

## Live branch inventory

There are **five** live branches; Sith requires exactly two. Inventory observed 2026-12-16 UTC.

| Branch | Current SHA | Open review | Initial disposition |
|---|---|---|---|
| `development` | `5d77fef55885837c5717f4353a87738e495b874b` | — | **KEEP** |
| `master` | `01ce4ab8774c1cc1eb2f9cd5f54999dba3872a3e` | — | **PRESERVE**; immutable baseline |
| `feature/resumable-agent-turn-integration` | `c8d4002d17754f9c68331d4c8042c08109a97168` | [Draft PR #13](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/pull/13) | **SALVAGE FIRST** |
| `docs/headlessai-ecosystem-adoption-assessment` | `c01cdc024e39695ea70fbbc88ce275e2dcd54dc1` | [Closed PR #16](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/pull/16) | **READY FOR OWNER DELETION**; unique assessment is preserved in development |
| `fix/sith-policy-preserve-master` | `2650aadbe07498ba96f73995522b53398f85797c` | [Draft PR #21](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/pull/21) | **TEMPORARY**; retain until PR #21 is resolved, then owner-delete |

### PR #13 — resumable agent turns

PR #13 is open, draft, unmerged, and currently not mergeable. It contains 47 changed files (7,448 additions / 363 deletions). Its unique work is substantive:

- bounded one-shot agent-turn contracts and executor;
- immutable/provenance-bound request snapshots and canonical fingerprints;
- provider-attributed results and comparison snapshots;
- versioned binary framing over FSM_Serialization, with bounds, digest, and version validation;
- accepted-CiAi-report and source-artifact contexts (integrity/candidate binding only; HeadlessAi does not authenticate host acceptance);
- untrusted operation proposals and branch-name validation;
- provider-response failure handling and adapter updates;
- extensive contract, codec, executor, comparison, adapter, and failure tests;
- resumability documentation, workflow/readiness material, and a Signal Laboratory revision.

**Disposition:** retain the PR and branch temporarily. Review capabilities against current development, current APIs/dependencies, and HeadlessAi's ownership boundary. Extract only still-valid, independently tested slices with exact-head CI. Do not merge or cherry-pick the divergent history wholesale. The salvage inventory and rationale are preserved in [issue #20](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/issues/20) and [PR #13's branch-reduction comment](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/pull/13#issuecomment-7727748512). A concrete integration blocker is that the candidate envelope requires an `AuthorizedBranch` feature ref; this conflicts with Sith's exact-two-branch model. Refactor the provenance contract to immutable commit identities plus host-verified ref facts, without requiring a third branch. The candidate's generic operation-proposal vocabulary also overlaps CommandAi ownership, and its binary codec adds an unapproved `FSM_Serialization` dependency.

### PR #21 — read-only Sith workflow

[PR #21](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/pull/21) is draft/open, based on `development`, with latest reported head `2650aadbe07498ba96f73995522b53398f85797c`. It changes the local evaluator to `contents: read`, removes automatic evidence commits/pushes, and uploads JSON/SVG evidence as a 30-day artifact even when evaluation fails. This prevents a branch-cleanup event from writing to immutable `master`.

Exact-head Build/Test/Coverage/Pack [run #49494213371](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49494213371) passed on an earlier PR head. The changed Sith workflow then executed on exact PR head `2650aadbe07498ba96f73995522b53398f85797c` in run [#49695875661](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49695875661): the policy correctly failed closed on five refs, while the evidence-upload step succeeded. Artifact [16954386159](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49695875661) was inspected; its JSON/SVG report NON-COMPLIANT, list all five refs, and bind the report to run #666 and the triggering commit. This validates the intended read-only failure/evidence behavior, not compliance. PR #21 remains draft/open/unmerged; retain its temporary branch until owner review and resolution.

### PR #16 — ecosystem adoption assessment

PR #16 is closed as superseded (not merged). Its unique payload was one 338-line document: `docs/ecosystem/HEADLESSAI_ECOSYSTEM_ADOPTION_ASSESSMENT.md`. The assessment is useful as a dated advisory snapshot, with Yes/No/Defer decisions and confidence qualifiers. Preserve its original 2026-11-14 inventory date and metadata/README-based limitations; it is not a fresh audit of 105 repositories.

**Disposition:** preserved in canonical development at commit `42defde9899102b0ac0ab5d944035b003590353a` as `docs/ecosystem/HEADLESSAI_ECOSYSTEM_ADOPTION_ASSESSMENT.md`, with a banner retaining its 2026-11-14 date and warning against treating it as a current roster/source audit. Exact-head run [#1237](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49492373034) passed, including Pages packaging. PR #16 is closed as superseded. Its branch remains present and is **READY FOR OWNER DELETION**; the available GitHub action surface does not expose branch-ref deletion. The rationale is preserved in [issue #20](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/issues/20) and [PR #16's preservation comment](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/pull/16#issuecomment-7727816780).

## Exact-head verification

Current development source: `5d77fef55885837c5717f4353a87738e495b874b`.

- [Build, Test, Coverage, and Pack — run #1262](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49716381927): **PASS** on exact source `5d77fef55885837c5717f4353a87738e495b874b`. The `verify` job passed restore, build, tests/coverage, pack, archive audit, quickstart compilation against the packed artifact, and clean-consumer verification. The `pages-package` job passed exact-source provenance stamping, shared 3D FPS experience validation, embedded scene syntax validation, and artifact upload. This source adds two documentation-only commits to the implementation/Pages candidate validated by run #1259.
- Run #1262 review artifacts: package [16962840662](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49716381927), 184,721 bytes; Pages [16962232139](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49716381927), 14,593 bytes. Both are review-only; NuGet publication and Pages deployment were skipped. The earlier #1259 artifact hashes remain historical evidence for the prior source revision.
- Development Sith Policy [run #49716381664](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49716381664) failed on exact development head `5d77fef55885837c5717f4353a87738e495b874b`, correctly reporting the five-branch inventory as non-compliant.
- PR #21's separate changed Sith workflow was validated on its exact head by [run #49695875661](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49695875661): expected policy failure, successful artifact upload, and inspected JSON/SVG evidence. PR #21 remains draft/open/unmerged.

## ADP Sith Policy

The repository's `.github/workflows/sith-policy.yml` enumerates the live GitHub branch inventory and passes only when the exact sorted branch set is `development` and `master`. It runs on branch pushes/deletions, on schedule, and by manual dispatch. It reports evidence and fails closed; it does not delete branches.

The latest owner direction pins every explicitly enrolled ADP Participant to Sith with no participant-level custom-policy override or opt-out; CiAi tracks the governing contract in [issue #100](https://github.com/TrentBest/TheSingularityWorkshop.CiAi/issues/100). Membership must come from the canonical CiAi manifest/cluster declaration, not repo names, workflow presence, dependency edges, or Atlas proximity. Repositories outside the explicit ADP Participant cohort may use custom profiles/opt-out. Local repository checks are evidence of each repository's branch state, not substitutes for central ADP membership and policy evaluation. HeadlessAi remains a capability provider and does not own ADP orchestration.

## Ordered reduction sequence

1. Keep `development` and `master` as the canonical pair; do not rewrite `master`.
2. Review PR #13's unique source, tests, docs, and Pages changes in bounded slices; retain only what remains correct and belongs to HeadlessAi.
3. Preserve PR #16's useful assessment as a dated advisory document with its original evidence limitations.
4. Update [issue #20](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/issues/20) with each salvage decision and exact-head validation.
5. Keep StoryBuilder's destination/route evidence tied to the verified canonical Pages artifact, never to a surplus feature branch.
6. Close surplus PRs only after their useful content is preserved or explicitly rejected; delete surplus branches only after a fresh inventory and explicit final disposition.
7. Re-run Sith Policy and verify exactly `development` + `master`.

## Guardrails

- No blind merge of either divergent branch merely to make the branch count green.
- No force-push, ref rewrite, merge to `master`, package publication, release, or Pages deployment as part of this plan.
- No automatic branch deletion. Preserve unique implementation, tests, docs, and the reasoning behind every salvage/rejection.
- A green Sith check proves only the exact branch inventory, not implementation correctness.
- Branch cleanup remains a deliberate owner-approved lifecycle operation.

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
