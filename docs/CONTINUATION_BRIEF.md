<!-- The Singularity Workshop moniker -->
<p align="center">
  <a href="https://github.com/TrentBest">
    <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop — animated workshop moniker" width="720" />
  </a>
</p>

# Continuation Brief — HeadlessAi

## Current checkpoint — 2026-12-15 UTC

The current `development` branch pointer is the authoritative source for its exact HEAD; this checkpoint deliberately avoids pinning a moving branch name to a commit that changes when documentation is updated. The latest fully verified source revision remains `d2b0ab0900b73120bd21e2b6e8e2ea6c662f7a23`; exact-head [Build/Test/Coverage/Pack run #1175](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49468645327) passed on that revision. The current development line now also contains an additive adapter-capability declaration contract, explicit text-only declarations on the built-in raw-text/JSON/OpenAI/Gemini/Anthropic adapters, and focused regression tests. This new capability slice is implemented but its exact-head build/test/package/Pages validation is pending; follow the [development Actions history](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions?query=branch%3Adevelopment) and do not report it as verified until the latest run succeeds. Run #1175's `verify` and `pages-package` jobs succeeded: restore, build, tests/coverage, package audit, quickstart compilation, clean-consumer verification, exact-source Pages validation, embedded 3D scene syntax check, and artifact upload.

- **Package artifact:** `headlessai-package` ID `16845852445`, 159,758 bytes. Verification only; not published.
- **Pages artifact:** `github-pages` ID `16845194822`, 14,191 bytes. Offline review artifact only; not deployed.
- **Sith Policy:** [run #579](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49468644829) fails closed because four branches remain: `development`, `master`, `docs/headlessai-ecosystem-adoption-assessment`, and `feature/resumable-agent-turn-integration`. The two surplus branches require owner disposition; none were deleted.
- **PR #13:** open/draft/unmerged and divergent. Current GitHub compare reports 349 commits ahead and 197 behind, with merge base `df1f4d1cfeaa7adb4fae4d6589e2ae3f60933094`. See the live [compare](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/compare/development...feature/resumable-agent-turn-integration). Do not merge wholesale; continue selective contract review.
- **Publication/deployment:** `publish_nuget` and `pages-deploy` were skipped. The Pages artifact is not a public deployment. No merge, release, NuGet publication, Pages deployment, or branch deletion is claimed.

The exact-head run verifies the current source revision and generated artifacts. It does not establish live-provider behavior, browser/device acceptance, public-route availability, or release approval.

The canonical public route remains unset and readiness remains partial. Preserve owner-controlled branch, merge, release, publication, and deployment gates.

## Mission and domain

HeadlessAi is a standalone .NET 10 library for bounded, explicit HTTP invocation against configured AI-capable endpoints. It separates provider protocol mapping and transport safeguards from application policy. The current verified development line includes immutable request snapshots, provider-completion hardening, credential-bearing endpoint-query rejection with bounded repeated decoding, and the offline first-person Signal Laboratory. Exact-head run [#1159](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49434702033) passed against `78a6ba2e365edb56ff27e9d6a949fb968198e6e0`; its Pages artifact was also inspected for exact source/run provenance.

- Immutable endpoint profiles and reusable agent templates.
- Constructor-based composition and the additive `HeadlessAi.Configure(...)` fluent facade.
- Host-injected, reusable `HttpClient`; optional request-time header provider for host-managed credentials.
- Raw-text, delegate, JSON, OpenAI Responses, Gemini generateContent, and Anthropic Messages adapters.
- Optional `IHeadlessAiAdapterCapabilities` flags describe text, streaming, multimodal, structured-output, and native-tool-call representation. The five built-in text adapters currently declare only `TextInput | TextOutput`; `DelegateHeadlessAiAdapter` leaves capabilities unknown rather than guessing.
- Request cancellation, configured timeouts, bounded successful response buffering, and bounded non-success response excerpts.
- Normalized response content and supported provider usage metadata.
- `HeadlessAiRequestSnapshot` v1: immutable provider-neutral input snapshot, canonical UTF-8 JSON, ordinal metadata ordering, and a defensive-copy SHA-256 fingerprint. This is not a task envelope, provider-specific wire payload, execution receipt, or authority grant; see [Canonical request snapshots](request-snapshots.md).
- Deterministic provider fixture tests, package verification, quickstart compilation, and clean-consumer verification.
- Built-in provider adapters accept only completed plain-text outcomes: OpenAI rejects non-completed status, refusals, malformed response shapes, and action-call items; Gemini rejects non-`STOP` finish reasons, function calls, and malformed structures; Anthropic rejects non-`end_turn`/`stop_sequence` outcomes, refusal/tool-use blocks, and malformed structures. These adapters do not execute tools or resume truncated/paused turns.

The current provider adapters are text-oriented and fail closed on incomplete/refusal/tool-call outcomes. Malformed JSON and invalid response shapes surface stable `HeadlessAiProviderResponseException` codes without retaining raw bodies. They do not execute provider tools or automatically continue truncated/paused turns. Streaming, rich multimodal exchanges, full provider tool semantics, automatic retries, durable conversations, and autonomous multi-turn loops are not implemented in canonical development.

## Authority and ownership invariants

- HeadlessAi owns endpoint profiles, adapter protocol mapping, one HTTP invocation, transport bounds, and normalized response extraction.
- The host owns endpoint trust/allowlists, credentials, task intent, concurrency, budgets, memory, semantic validation, authorization, tool mediation, audit, and consequential actions.
- Model output is untrusted data, never an approval or capability grant.
- The host supplies and owns `HttpClient`; redirect behavior and outbound destination policy must be explicitly controlled by the host.
- ProtocolAi and GrammarAi remain optional; HeadlessAi must remain independently usable without them.
- Do not add a package dependency merely because two capabilities compose at the application layer.
- No automatic retry of potentially billable POST requests.
- Never publish NuGet, deploy Pages, merge PRs, delete branches, or rewrite canonical refs without explicit owner authorization for that operation.

## Repository and branch posture

Canonical implementation work is on `development`. The permanent branch model is exactly `development` and `master`.

Current observed branch inventory (checked 2026-12-15; branch names and candidate heads):

- `development`: canonical active implementation and documentation branch.
- `master`: retained as the immutable published-package branch; no write or merge performed.
- `feature/resumable-agent-turn-integration`: candidate head `c8d4002d17754f9c68331d4c8042c08109a97168`.
- `docs/headlessai-ecosystem-adoption-assessment`: surplus documentation branch; owner disposition remains outstanding.

Sith Policy [run #579](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49468644829) fails closed because four branches remain. The live inventory is exactly the four names above. Both surplus branches require owner disposition; no branch was deleted. The compare from `development` to the resumable-turn feature branch is divergent with 349 candidate-only commits and 197 commits behind at the latest observed comparison; the behind count will change as `development` advances. Use the [live compare](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/compare/development...feature/resumable-agent-turn-integration). Do not merge the candidate wholesale. Preserve both surplus branches for owner review; do not delete or merge them autonomously.

## Open review candidates

### PR #13 — resumable agent-turn contracts

[PR #13](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/pull/13) is draft/open and is not canonical development. Its head is `c8d4002d17754f9c68331d4c8042c08109a97168`; GitHub compare checked 2026-12-15 confirms a divergent history with 349 candidate-only commits; the behind count is intentionally treated as volatile as `development` advances; merge base `df1f4d1cfeaa7adb4fae4d6589e2ae3f60933094`. See the [live compare](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/compare/development...feature/resumable-agent-turn-integration). The PR is not mergeable. Its description's earlier 319/0 comparison is stale. The candidate changes 47 files (+7,448 / -363).

The candidate introduces a substantial, separately testable domain. A narrow provider-neutral request snapshot now exists on canonical development; the remaining envelope, executor, attributed result, evidence contexts, comparison, and binary framing are still candidate-only:

- Bounded agent-turn envelopes and immutable canonical request snapshots.
- SHA-256 request/comparison fingerprints.
- One-shot provider turn execution and attributed result contracts.
- Untrusted structured operation proposals.
- Host-accepted CiAi report and source-artifact provenance contexts.
- Comparison snapshots and binary framing over `FSM_Serialization.IBinaryStream`.
- Provider failure handling and expanded deterministic tests.

**Do not merge the PR wholesale.** Review each contract and its tests against the current core. In particular, the binary codec introduces a compile-time `FSM_Serialization` dependency and the candidate workflow uses a separate development-source checkout plus an exact published-package verification path. Confirm that the dependency is approved, correctly versioned, and consistent with the Workshop package publication cascade before integrating it. The host must remain the authority for accepting CI evidence; a HeadlessAi value object can validate structure and binding but cannot authenticate the provider's verdict.

The candidate's historical passing checks do not verify current development and do not authorize integration.

### PR #16 — ecosystem adoption assessment

[PR #16](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/pull/16) is a draft/open documentation candidate. Its recommendations are advisory. It does not authorize changes to consumer repositories or new package dependencies.

## Prior implementation checkpoint (historical — run #1159)

- `HeadlessAiRequestSnapshot.cs` and deterministic tests provide canonical provider-neutral input identity.
- Canonical JSON fixes schema/version/property order and sorts metadata keys ordinally; `sha256:` fingerprints the exact canonical UTF-8 bytes. Returned bytes are defensive copies.
- The fingerprint excludes endpoint profiles, provider-specific wire bodies, headers, credentials, and responses. It proves neither execution nor authority.
- Credential-bearing endpoint query names are screened after separator normalization and up to eight rounds of percent-decoding. The denylist includes generic key/token/secret forms, API-key aliases, Google API-key, Azure subscription-key, AWS security-token/signature/credential, and access-token forms.
- The Azure subscription-key normalization correction is included in the verified development history. Exact-head run [#1159](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49434702033) passed against `78a6ba2e365edb56ff27e9d6a949fb968198e6e0`, including build, tests, package verification, quickstart compilation, clean-consumer verification, and Pages artifact packaging.
- The latest documentation reconciliation is tracked separately at `59f6570ac7b0573999b5016904b020024a20cc84`; its exact-head verification is run #1160.

## Prior canonical verification checkpoint (historical — runs #1159 and #1160)

- **Verified implementation source:** `78a6ba2e365edb56ff27e9d6a949fb968198e6e0`.
- **Build/Test/Coverage/Pack:** [exact-head run #1159](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49434702033) passed; `verify` and `pages-package` both succeeded.
- **NuGet verification artifact:** `headlessai-package` ID `16831484563`, 159,956 bytes; SHA-256 `b30182b9574f05368490b8cb11a529a1922c846b669e41877d9780c380ea8e74`. Not published.
- **Pages artifact:** `github-pages` ID `16831008471`, 14,091 bytes; SHA-256 `eb1284032dde91341b72caa93425dff80aad0ce15da2b405ef103133ee91bfc1`. ZIP and nested TAR inspected; `build.json` and `experience.json` match source SHA `78a6ba2e365edb56ff27e9d6a949fb968198e6e0`, run `49434702033`, and destination `headlessai-signal-laboratory`. Offline review artifact only.
- **Documentation refresh:** commit `59f6570ac7b0573999b5016904b020024a20cc84` updates the domain, continuation, and alpha checkpoint notes. Its exact-head Build/Test/Coverage/Pack run [#1160](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49442123640) has passed the `verify` job; Pages packaging is tracked separately.
- **Publication/deployment:** NuGet publication was skipped. No public Pages deployment, live provider call, browser/device acceptance, merge, release, or branch deletion is claimed.
- **Sith Policy:** [run #564](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49442123286) failed closed on the four-branch inventory. Preserve the two surplus branches for owner disposition.
- **PR #13:** draft/open/unmerged, 349 commits ahead; the behind count is volatile as canonical development advances. See the live [compare](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/compare/development...feature/resumable-agent-turn-integration)., divergent. Selective review only.
- **StoryBuilder:** latest exact-head evidence and request for destination/roster refresh posted in [issue #26 comment #7720424264](https://github.com/TrentBest/StoryBuilder/issues/26#issuecomment-7720424264). The destination register currently contains the ID but has stale evidence; the roster lacks a HeadlessAi row. StoryBuilder owns those shared records.

Runs #1159 and #1160 are historical checkpoints for the source and documentation revisions identified above. The current source checkpoint is recorded at the top of this brief; neither historical run verifies live provider behavior, browser/device acceptance, or public deployment.

