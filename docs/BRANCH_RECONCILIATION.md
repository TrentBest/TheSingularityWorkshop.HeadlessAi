<!-- The Singularity Workshop moniker -->
<p align="center">
  <a href="https://github.com/TrentBest">
    <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop — animated workshop moniker" width="720" />
  </a>
</p>

# Branch Reconciliation Ledger

**Audit date:** 2026-12-15 UTC  
**Repository:** `TrentBest/TheSingularityWorkshop.HeadlessAi`  
**Policy:** exactly two persistent branches: `development` (active work) and `master` (immutable published-package baseline, subject to verified package history).  
**Disposition:** salvage-first reduction plan recorded in [issue #20](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/issues/20). PR #16 has been closed as superseded after its unique document was preserved in `development`; no branch has been deleted, merged, or rewritten.

## Canonical branch snapshot

| Branch | Current SHA | Role |
|---|---|---|
| `development` | `67273554d7d6f24071ed16685bcd11042a421236` | Active implementation and documentation |
| `master` | `6642a80433a06ddc519b3c3149412d9973d9b521` | Preserve; do not rewrite or advance automatically |

The comparison is **431 commits ahead / 56 commits behind** for `development` relative to `master` (merge base `9dbac04c239a983b5b6020d36df8e56bf19a87bb`). This divergence is not authorization to reconcile refs. Verify authoritative package publication history before assigning release semantics to either tree. Keep `master` untouched.

## Live branch inventory

There are four persistent branches; the target remains exactly two.

| Branch | Current SHA | Open review | Relationship to current development | Initial disposition |
|---|---|---|---|---|
| `development` | `67273554d7d6f24071ed16685bcd11042a421236` | — | Canonical | **KEEP** |
| `master` | `6642a80433a06ddc519b3c3149412d9973d9b521` | — | 431 ahead / 56 behind | **PRESERVE**; owner-controlled baseline |
| `feature/resumable-agent-turn-integration` | `c8d4002d17754f9c68331d4c8042c08109a97168` | [Draft PR #13](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/pull/13) | 349 ahead / 263 behind; merge base `df1f4d1cfeaa7adb4fae4d6589e2ae3f60933094` | **SALVAGE FIRST** |
| `docs/headlessai-ecosystem-adoption-assessment` | `c01cdc024e39695ea70fbbc88ce275e2dcd54dc1` | [Closed PR #16](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/pull/16) | 8 ahead / 263 behind; same merge base | **READY FOR OWNER DELETION**; unique document preserved in development |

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

**Disposition:** retain the PR and branch temporarily. Review capabilities against current development, current APIs/dependencies, and HeadlessAi's ownership boundary. Extract only still-valid, independently tested slices with exact-head CI. Do not merge or cherry-pick the divergent history wholesale. The salvage inventory and rationale are preserved in [issue #20](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/issues/20) and [PR #13's branch-reduction comment](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/pull/13#issuecomment-7727748512).

### PR #16 — ecosystem adoption assessment

PR #16 is closed as superseded (not merged). Its unique payload was one 338-line document: `docs/ecosystem/HEADLESSAI_ECOSYSTEM_ADOPTION_ASSESSMENT.md`. The assessment is useful as a dated advisory snapshot, with Yes/No/Defer decisions and confidence qualifiers. Preserve its original 2026-11-14 inventory date and metadata/README-based limitations; it is not a fresh audit of 105 repositories.

**Disposition:** preserved in canonical development at commit `42defde9899102b0ac0ab5d944035b003590353a` as `docs/ecosystem/HEADLESSAI_ECOSYSTEM_ADOPTION_ASSESSMENT.md`, with a banner retaining its 2026-11-14 date and warning against treating it as a current roster/source audit. Exact-head run [#1237](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49492373034) passed, including Pages packaging. PR #16 is closed as superseded. Its branch remains present and is **READY FOR OWNER DELETION**; the available GitHub action surface does not expose branch-ref deletion. The rationale is preserved in [issue #20](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/issues/20) and [PR #16's preservation comment](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/pull/16#issuecomment-7727816780).

## Exact-head verification

Canonical `development` head at audit time: `42defde9899102b0ac0ab5d944035b003590353a`.

- [Build, Test, Coverage, and Pack — run #1237](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49492373034): **PASS** on the exact head above.
- Source verification and Pages package validation passed.
- Package artifact [16855523250](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49492373034) (181,304 bytes) and Pages artifact [16855069868](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49492373034) (14,592 bytes) are review/verification artifacts only. NuGet publication and Pages deployment were skipped.
- [Sith Policy run #641](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49492372622) **FAIL** is expected: four branches remain, so the fail-closed exact-pair evaluator correctly reports non-compliance until the two surplus branches are safely dispositioned.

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
