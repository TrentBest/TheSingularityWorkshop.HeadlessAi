<!-- The Singularity Workshop moniker -->
<p align="center">
  <a href="https://github.com/TrentBest">
    <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop — animated workshop moniker" width="720" />
  </a>
</p>

# Branch Reconciliation Ledger

**Review date:** 2026-12-08 UTC  
**Scope:** all persistent HeadlessAi branches, compared with `development`  
**Disposition:** Inventory and semantic reconciliation only. No merge, cherry-pick, reset, force-push, or branch deletion has been performed. NuGet publication remains unauthorized.

## Live audit — 2026-12-08 UTC

GitHub currently reports **4 persistent branches**. The permanent target is exactly `master` and `development`. Two additional branches remain because they carry open, reviewable work in PR #13 and PR #16. No branch deletion was performed by this task.

### Verified inventory snapshot

The branch SHAs and ahead/behind counts below were observed immediately before this ledger refresh commit; the refresh itself advances the feature branch by one documentation commit.

| Branch | SHA at pre-refresh checkpoint | Commits ahead / behind `development` | Evidence and disposition |
|---|---|---:|---|
| `development` | `df1f4d1cfeaa7adb4fae4d6589e2ae3f60933094` | canonical | **PRESERVE** — active integration baseline. |
| `master` | `cb3e26b06e3cfb8b5b8c5dbd00f55c7b8ac0381b` | 49 / 168 | **PRESERVE** — divergent baseline. Do not reset, replace, or delete; confirm package/release correspondence before any future branch transition. |
| `docs/headlessai-ecosystem-adoption-assessment` | `c01cdc024e39695ea70fbbc88ce275e2dcd54dc1` | 8 / 0 | **PRESERVE** — open draft PR #16; one assessment document. Refresh repository names and source evidence before merge. |
| `feature/resumable-agent-turn-integration` | `0d52e9115d4842401e4bc64cf521a69c1ff8eae8` (last verified checkpoint; branch has since advanced for contract hardening) | 292 / 0 | **PRESERVE** — open draft PR #13. Development has been merged as a second parent after selective file-level reconciliation; the candidate tree retains the alpha.2 package identity and exact published FSM_Serialization dependency gate. |

### PR #13 — reconciled resumable-agent candidate

- PR: [#13 — Integrate initial resumable agent-turn contracts](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/pull/13), still draft, open, and unmerged.
- Last exact-head verified checkpoint: `0d52e9115d4842401e4bc64cf521a69c1ff8eae8`; current branch head is `a8ef88911793766e0f730971efc0ec48e682c464` (309 ahead / 0 behind), with exact-head push run [#908](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/47987853002) queued. Since the verified checkpoint, the branch adds short-local-branch validation and regression tests, the five-beat silent Pages arrival and CI checks, immutable action pins, and README correction; these changes await fresh CI.
- The merge-base comparison now reports **292 commits ahead, 0 behind**. The previous 18-commit divergence is resolved.
- The development-side additions were reconciled without replacing the candidate's alpha.2 package version or its exact FSM_Serialization 1.0.0 package verification. The branch now includes the mandatory `AgentOnboarding.md`, static Pages portal entry point, README portal link, and a Pages workflow gated on both validation jobs.
- **PASS** exact-head [Development Build, Test, and Coverage push run #879](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/47955355233) and [PR run #880](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/47955364679) on `0d52e9115d4842401e4bc64cf521a69c1ff8eae8`. Both passed source/package verification and Pages artifact validation; each uploaded a 7,716-byte `github-pages` artifact and a 197,501-byte review-only package artifact. Pages deployment was skipped.
- **FAIL / owner action required** [Sith Policy run #314](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/47955354887): four branches remain; no branch was deleted.
- **PASS** in the same exact-head run: published-dependency restore/build/test, package archive and manifest audit, clean-consumer restore/build, and review artifact upload. The artifact is named `headlessai-verified-nupkg`; it was not published.
- The Pages artifact is now built for validated push/PR candidates, including feature branches, for review without publishing. The deploy job is restricted to a manual `workflow_dispatch` on `development` with `deploy_pages=true`; no Pages deployment is claimed here.
- **BLOCKED** Sith Policy: 4 branches remain, while the permanent policy requires exactly `master` and `development`. The two extra branches are the open draft PR #13 and PR #16 branches; their retention/deletion remains owner-controlled.
- The current follow-up hardens `AuthorizedBranch` validation against full refs and remote-tracking aliases; its exact-head build/test/coverage and package verification are pending. Do not carry forward the prior candidate's green status.
- The PR remains draft. No PR merge, NuGet publication, release, deployment, master modification, or branch deletion was performed.

### PR #16 — preserve and refresh before integration

- PR: [#16 — Document HeadlessAi adoption assessment across Workshop repositories](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/pull/16), still draft and open.
- Exact head: `c01cdc024e39695ea70fbbc88ce275e2dcd54dc1`; comparison is 8 commits ahead / 0 behind.
- Preserve the 324-line adoption assessment; it is a distinct ecosystem-level artifact. Its 2026-11-28 refresh now uses the FSM_Execution identity, cites the current README and turn-bridge document, and retains the canonical Workshop footer.
- Its evidence is dated 2026-11-14 and still names `TheSingularityWorkshop.FSM_Foundry`. Before integration, refresh the source claims and use the current `TheSingularityWorkshop.FSM_Execution` repository identity where applicable.

### Branch policy and authority boundary

- Four branches are present: the two permanent branches plus the two open PR branches.
- The owner performs any eventual branch cleanup. Do not delete branches automatically.
- NuGet publication remains disabled; the candidate artifact is review-only.
- No merge of PR #13 or PR #16, release, deployment, canonical-branch write, privileged workflow dispatch, or branch deletion is authorized by this ledger.
- A successful build and package audit establish candidate verification, not release approval or authorization to merge.

---

## Historical branch evidence — 2026-10-22

- Previous verified implementation head: `eac7f44562a4074bb3eac0d30df35861ecb6114c`.
- That head's CI run [#39717094485](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/39717094485) passed.
- Follow-up documentation commits added `docs/DOMAIN_COMPLETENESS.md`, indexed it in `DOCUMENTATION_INDEX.md`, and refreshed `docs/ALPHA_READINESS.md`; latest known documentation commit before this ledger refresh: `e4a374efca25c6a046e7e2abbc6926a326f8f008`.
- `master` snapshot at last branch comparison: `d4aabc04c1f6e34c926a37b5340b62de0fc5c3d9`; previous comparison was 18 commits ahead and 8 behind. Refresh the comparison before any branch disposition.
- No open pull requests were reported during the previous review; recheck before any reconciliation decision.
- CI for the follow-up documentation commits is not yet verified. This ledger refresh is also documentation-only and must pass CI before the new head is treated as verified.

## Work found only on master

| Commit | Change | Reconciliation treatment |
|---|---|---|
| `fea455c173bd` | Build HeadlessAi package foundation and architecture | Historical foundation commit; inspect its tree/history if any unique implementation remains outside development. |
| `3f80214b4b67` | Disable NuGet publishing after failed first-release attempt | Preserve the safety intent. |
| `a2dc245daf55` | Use NuGet Trusted Publishing for gated release job | Preserve the trusted-publishing approach only with the safer immutable action reference now present in development. |
| `c66d277f17b7` | Temporarily enable approved alpha.1 publication | Historical release event, not current authorization. Do not repeat or interpret as approval for future publication. |
| `638af2b59b14` | Restore disabled publication gate | Preserve the safety intent. |
| `25f6a7c1c883` | Enable automatic verified publication on master | Historical and superseded by the following safety-restoration commit. Do not revive this behavior. |
| `ac9c347962e8` | Restore safe default: disable automatic publication | Preserve the safety intent; current development uses an unconditional `if: ${{ false }}` publication gate. |
| `d4aabc04c1f6` | Add shared Workshop moniker to README | Preserve the moniker and accessible image alternative in the final README. |

The master README is 163 lines and development's README is 160 lines. The master README points at the canonical documentation standard in the old `development` location; development now points to the standard's current location on FSM_COS `master`.

## Release-critical differences

- `master` retains the previously published `0.1.0-alpha.1` baseline and its .NET 8 target. The active `development` line and PR #13 candidate advance to `0.1.0-alpha.2` and target .NET 10.
- Development includes Markdown under `docs/` and SVG assets in the NuGet package. Master packs only the root README in the project file. Keep the development package-documentation behavior.
- The current development workflow has no package-publishing job and no pack step. The manual release-verification workflow has read-only repository permissions and no publishing step.
- Development pins NuGet Trusted Publishing's action to an immutable commit SHA; master uses a mutable version tag.
- The ordinary development workflow does not produce a package artifact or run the package archive audit. Those checks belong to the separate manual release-verification workflow and remain unverified until that workflow is dispatched successfully.

## Required before declaring branch reconciliation complete

- [ ] Compare the master-only README additions with the development README and preserve useful identity/standard content.
- [x] Refresh exact PR head and ahead/behind count after the release-candidate documentation and version changes; current exact-head CI is in progress.
- [ ] Use [Domain Completeness Plan](DOMAIN_COMPLETENESS.md) as the ordered source of truth for contract, security, docs, and artifact gates.
- [ ] Verify all provider adapters and their failure/security contracts against source and tests.
- [ ] Review the full workflow history; never restore automatic publication.
- [ ] Confirm the package's docs and SVG assets remain in the artifact.
- [ ] Re-run CI on the exact reconciled candidate.
- [ ] Obtain repository-owner approval before merging or deleting any branch.

**This ledger is not authorization to delete `master` or any other branch.**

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
