<!-- The Singularity Workshop moniker -->
<p align="center">
  <a href="https://github.com/TrentBest">
    <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop — animated workshop moniker" width="720" />
  </a>
</p>

# HeadlessAi — Next Release Candidate

**Review date:** 2026-12-08 UTC  
**Purpose:** one evidence-backed status page for the next HeadlessAi NuGet package candidate. This document is a release-preparation record, not authorization to merge or publish.

## Candidate identity

| Field | Candidate |
|---|---|
| Package | `TheSingularityWorkshop.HeadlessAi` |
| Previous published version | `0.1.0-alpha.1` |
| Next candidate version | `0.1.0-alpha.2` |
| Target framework | `net10.0` |
| License | MIT |
| Required package dependency | `TheSingularityWorkshop.FSM_Serialization 1.0.0` |
| Candidate branch | `feature/resumable-agent-turn-integration` |
| Candidate commit at review start | `5ca7b42af7bb90453f5ef4334c594a291771b36a` |
| Current candidate SHA | Read the live head from [PR #13](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/pull/13); this document is not the SHA authority. |
| Integration PR | [#13 — Integrate initial resumable agent-turn contracts](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/pull/13) |

NuGet currently lists `0.1.0-alpha.1` as the published HeadlessAi version. The next package must not reuse that immutable version. The project version has therefore been advanced to `0.1.0-alpha.2` for this candidate. See the [NuGet package listing](https://www.nuget.org/packages/TheSingularityWorkshop.HeadlessAi).

## Domain delivered by this package

HeadlessAi is a provider-neutral .NET library for bounded HTTP invocation against configured AI-capable endpoints, with explicit protocol adapters and bounded v1 resumable-turn exchange contracts.

- **Invocation:** immutable endpoint profiles, templates, host-injected `HttpClient`, request-time header providers, cancellation, timeout, bounded response buffering, bounded error excerpts, and explicit failure metadata.
- **Provider protocols:** raw text, delegate, JSON, OpenAI Responses, Gemini generateContent, and Anthropic Messages adapters. These are tested protocol slices, not a promise of universal provider feature parity.
- **Agent turns:** bounded v1 envelopes, canonical immutable request snapshots, request fingerprints, one-shot provider execution, provider-attributed results, comparisons/assessments, and versioned binary frames.
- **CI evidence:** accepts host-supplied CiAi report bytes and lineage as opaque, untrusted evidence. It verifies byte/digest/identity consistency, not authenticity or the CI verdict. Foundry must authenticate and accept the report before constructing the context.
- **Persistence:** binary codec uses the published FSM_Serialization abstraction. The host owns storage, encryption, retention, access control, replay policy, idempotency, and concurrency.
- **Authority:** Foundry owns task/workflow lifecycle, authorization, durable replay/idempotency, repository operations, and human handoff. CiAi owns CI facts and accepted evidence. HeadlessAi does not retry, execute tools, mutate repositories, or publish packages.

## Verification evidence

- [x] Exact PR-head source build, tests, coverage upload, and non-publishing package verification succeeded on `35fdabda65af3b17e4dd1978ee286d07df14a13f`: [push run #808](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/47042064699) and [pull-request run #809](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/47042068997). Both ran before the December 7 CiAi wire-schema correction; they are not verification of the corrected head. The package review artifact was uploaded, not published.
- [x] Corrected source candidate `eb293f9587e9d13980e7c5589eb8804d31bf21c0` passed source build, tests, coverage upload, published-dependency restore/build/test, package archive audit, clean-consumer build, and review-artifact upload in [run #822](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/47941293909). Review artifact `headlessai-verified-nupkg`: SHA-256 `916f7c46c9eb9bf4981a814954795e12f8f2e8f508ebade9aca88e1c57438e80` (not published).
- [x] Docs-updated head `43808298c726949096bc1bff107f1b72478f0b55` passed source build, tests, coverage, published-dependency package verification, archive audit, clean-consumer build, and review-artifact upload in [run #826](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/47941431455). Artifact SHA-256: `b438d8a73f6332f620ac41b6f0f36f23123fdd9e2907384929f5b90975d35474` (not published).
- [x] Evidence-refreshed head `b91da46f1f0ecb9479ec24e22ac68a5e64f20466` passed the same source and package verification in [run #828](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/47941530828). Artifact SHA-256: `b93e085f9dea1676ac0fee7d3054d1ee7d081a2fed9a887ae586c3393fc9d959` (not published).
- [x] Verified checkpoint `0d52e9115d4842401e4bc64cf521a69c1ff8eae8` passed exact-head source build/tests/coverage, non-publishing package verification, archive audit, clean-consumer build, and Pages artifact validation in [push run #879](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/47955355233) and [PR run #880](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/47955364679). Both uploaded a 7,716-byte `github-pages` artifact and 197,501-byte review-only `headlessai-verified-nupkg`; deployment was skipped. The Pages artifact from #879 was downloaded and inspected.
- [x] Exact-head verification completed for checkpoint `225e6d0f4c7272611a1eca57f01446aac765a67e`: run [#940](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/48236218249) passed source build/tests/coverage, published-dependency restore/build/test, package archive audit, clean-consumer verification, and Pages artifact validation. The Pages artifact was downloaded and inspected; its proof strip matched the exact SHA and run. Deployment and publication were skipped. Later commits require fresh verification.
- [ ] Resolve the independent [Sith Policy failure #337](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/47988004218): four branches remain (`master`, `development`, `feature/resumable-agent-turn-integration`, and `docs/headlessai-ecosystem-adoption-assessment`); only `master` and `development` are canonical. Surplus branch disposition remains owner-controlled; no branch was deleted.
- [x] Pages deployment is explicitly approval-gated: validated push/PR candidates can upload a reviewable Pages artifact, while deployment requires manual `workflow_dispatch` on `development` with `deploy_pages=true`. No deployment is included in this candidate.

- [x] Historical PR head `8d57d2a0f3abeec3357ac603f72ba81a31207d88` passed Development Build, Test, and Coverage: [run #43161560404](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/43161560404). This is historical evidence, not validation of the current reconciled head.
- [x] Build succeeded; **248 tests passed, 0 failed, 0 skipped**.
- [x] Coverage preparation and Codecov upload succeeded.
- [x] Earlier package-version baseline also passed: [run #43161297815](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/43161297815), SHA `bb10aaf02d98191c5a4ba0064d1f54885bdcf9e7`.
- [x] Ordinary development workflow uses FSM_Serialization `development` source and does not pack or publish.
- [x] Release verification workflow exposes manual and reusable CiAi entry points, checks out an exact candidate SHA, is read-only, and contains no NuGet push, release creation, deployment, merge, or write permission.
- [ ] Run the non-publishing release verification on the exact `0.1.0-alpha.2` candidate after the workflow is integrated into a canonical branch.
- [ ] Confirm the published FSM_Serialization `1.0.0` dependency is restored from NuGet in that run.
- [ ] Inspect the resulting `.nupkg` artifact and nuspec, including assembly, XML docs, README, license, Markdown/SVG assets, exact dependency allowlist, and package ID/version.
- [ ] Confirm the isolated clean-consumer project installs the produced package and builds successfully.
- [ ] Review the actual public API, package contents, and documented limitations before release approval.

Verified checkpoint at this document update: `225e6d0f4c7272611a1eca57f01446aac765a67e` passed exact-head source build, tests/coverage, published-dependency package verification, archive audit, clean-consumer build, and Pages artifact validation in [run #940](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/48236218249). The downloaded Pages artifact was inspected and its visible proof strip matched the exact candidate SHA and run. The Pages artifact and package are review-only; deployment and publication were skipped. The live PR head remains the SHA authority; any later candidate needs its own exact-head run. A source-verified commit is not release approval.

## Repository and ecosystem gates

- [ ] Reconcile the long-lived feature branch and PR #13 into the permanent `development` branch through the owner's review/merge process.
- [ ] Restore the exact two-branch Sith policy: `master` and `development`. Current inventory has four persistent branches (`master`, `development`, `feature/resumable-agent-turn-integration`, and `docs/headlessai-ecosystem-adoption-assessment`); the two additional branches correspond to open draft PRs #13 and #16. Surplus-branch disposition remains owner-controlled.
- [ ] Keep dependency ordering explicit: FSM_Serialization `1.0.0` is the already-published dependency used for this HeadlessAi candidate. A later dependency change requires its own published package version and a clean rebuild.
- [ ] Register HeadlessAi in CiAi's repository dependency/build graph so the release pipeline builds this package after its dependencies, records exact candidate evidence, and builds dependents only against the released package.
- [ ] Preserve the split between NuGet library packages and MicroBundle derivatives: HeadlessAi is a NuGet library; it is not a MicroBundle derivative.

The repository's branch cleanup is owner-controlled. The assistant does not delete branches. No merge, NuGet publication, release, deployment, or branch deletion has occurred.

## Release state vocabulary

- **Source verified:** exact commit has passed the repository's source build/test workflow.
- **Package verified:** the exact package has passed archive inspection and clean-consumer installation/build.
- **Release approved:** the owner has explicitly authorized the specific package ID and version.
- **Published:** NuGet confirms that exact package/version is available.

A source-verified commit is not a package-verified artifact. A package-verified artifact is not release approval. A published package is the only state that downstream package consumers should treat as a released dependency.

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop" width="200" /></p>
