<!-- The Singularity Workshop moniker -->
<p align="center">
  <a href="https://github.com/TrentBest">
    <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop — animated workshop moniker" width="720" />
  </a>
</p>

# Continuation Brief — HeadlessAi

## Current checkpoint — 2026-12-16 UTC

Current `development` head: `739db1fed65159005ebcc45e21f36691da6dec7a`. The latest attempt before this correction, Build/Test/Coverage/Pack [run #1290](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49964660724), failed during solution build in `FakeEndpoint/Program.cs` with CS8629 at the nullable `RetryAfter` display expression; restore succeeded and all later steps were skipped. The sample now formats the typed `Retry-After` header through `RetryConditionHeaderValue.ToString()` rather than reading nullable `Delta`. This correction is not yet verified by an exact-head workflow run. Earlier exact-head checkpoint `8adb16fb07ff870e340c3af37a0f283b52d32214` passed Build/Test/Coverage/Pack #1266; it does not verify this newer sample or workflow change.

- **Verification:** restore, build, tests/coverage, package archive audit, quickstart compilation against the packed package, clean-consumer verification, exact-source Pages provenance, shared 3D FPS contract validation, embedded scene syntax validation, and artifact upload all passed in #1262.
- **Review artifacts:** package [16962840662](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49716381927), 184,721 bytes; Pages [16962232139](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49716381927), 14,593 bytes. Both are review-only; NuGet publication and Pages deployment were skipped.
- **Canonical capabilities:** immutable provider-neutral request snapshots, explicit adapter capability declarations, optional content-free invocation diagnostics, bounded transport, and typed optional HTTP `Retry-After` metadata. The 429 regression proves one invocation only; no automatic retry.
- **Sith Policy:** development run [#49717663130](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49717663130) fails closed on five live branches. PR #21's changed read-only workflow was separately exercised on exact head [run #49695875661](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49695875661): expected non-compliant failure, successful evidence upload, and inspected artifact [16954386159](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49695875661). The workflow behavior is validated; branch compliance is not.
- **Branches:** retain `development` and immutable `master`; `feature/resumable-agent-turn-integration` remains salvage-only; the closed-PR assessment branch remains ready for owner deletion after fresh review; retain temporary `fix/sith-policy-preserve-master` until PR #21 is resolved. No branch has been deleted.
- **PR #13:** open/draft/unmerged; 349 commits ahead and 308 behind current development. Do not merge wholesale. Its branch-specific candidate model must be reconciled with Sith's exact-two-branch rule before any turn contract is adopted.
- **StoryBuilder:** `headlessai-signal-laboratory` remains partial with `canonicalRoute: null`. The six-beat exhibit is an offline teaching fixture, not live provider traffic or a deployed public route. StoryBuilder's current destination register and roster still need a StoryBuilder-owned refresh against the latest validated HeadlessAi evidence. Browser/device acceptance, separately authorized deployment, and independent public-route observation remain outstanding.
- **Publication/deployment:** NuGet publication and Pages deployment were skipped. No merge, release, publication, deployment, or branch deletion is claimed.

Exact-head CI is not proof of live-provider behavior, browser/device acceptance, public-route availability, or release approval. Preserve owner-controlled branch, merge, release, publication, and deployment gates.

## New implementation slice — offline fake provider\n\n`samples/TheSingularityWorkshop.HeadlessAi.FakeEndpoint` is now part of the solution. It uses an in-memory `HttpMessageHandler` to exercise one completed Responses-shaped success and one synthetic HTTP 429 with typed `Retry-After` metadata. It requires no API key and makes no network calls. The first exact-head candidate build exposed a nullable-flow compiler warning; that was corrected in `ecaa93d`. Do not mark the sample verified until exact-head CI passes on the corrected SHA. The build workflow now runs the sample and asserts both outcomes, retry metadata, and one attempt per scenario; this CI change also awaits exact-head validation.\n\n## Mission and domain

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

Canonical implementation work is on `development`; Sith requires exactly `development` and `master`.

Live inventory checked 2026-12-16:

- `development`: `59a73a8355fb1dc6ffb52af5f06104d599df77b4` — canonical active implementation; exact-head CI must run after this final documentation synchronization.
- `master`: `01ce4ab8774c1cc1eb2f9cd5f54999dba3872a3e` — immutable published-package baseline; do not rewrite.
- `feature/resumable-agent-turn-integration`: `c8d4002d17754f9c68331d4c8042c08109a97168` — PR #13, salvage first.
- `docs/headlessai-ecosystem-adoption-assessment`: `c01cdc024e39695ea70fbbc88ce275e2dcd54dc1` — PR #16 closed; unique document preserved; branch ready for owner deletion.
- `fix/sith-policy-preserve-master`: `495bf92e528436f11789269736108e7e60272d2e` — temporary PR #21 branch; retain until the read-only workflow fix is resolved.

Sith Policy [run #643](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49494140185) fails closed on five refs. PR #21 removes write permission and the generated-evidence push to protect immutable `master`; its exact-head build/test/pack run passed, but its latest exact-head Sith attempt [#49695545261](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49695545261) was cancelled before a job started; re-trigger after this final documentation synchronization. The [live compare](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/compare/development...feature/resumable-agent-turn-integration) reports PR #13 as divergent: 349 candidate-only commits, 264 behind, merge base `df1f4d1cfeaa7adb4fae4d6589e2ae3f60933094`. Do not merge wholesale. Preserve candidate-only work while validating each slice against current APIs, ownership, dependency policy, and Sith's permanent branch model.

## Open review candidates

### PR #13 — resumable agent-turn contracts

[PR #13](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/pull/13) is draft/open and is not canonical development. Its head is `c8d4002d17754f9c68331d4c8042c08109a97168`; GitHub compare checked 2026-12-16 confirms a divergent history with 349 candidate-only commits and 264 commits behind current development; the behind count is intentionally treated as volatile as `development` advances; merge base `df1f4d1cfeaa7adb4fae4d6589e2ae3f60933094`. See the [live compare](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/compare/development...feature/resumable-agent-turn-integration). The PR is not mergeable. Its description's earlier 319/0 comparison is stale. The candidate changes 47 files (+7,448 / -363).

The candidate introduces a substantial, separately testable domain. A narrow provider-neutral request snapshot now exists on canonical development; the remaining envelope, executor, attributed result, evidence contexts, comparison, and binary framing are still candidate-only:

- Bounded agent-turn envelopes and immutable canonical request snapshots.
- SHA-256 request/comparison fingerprints.
- One-shot provider turn execution and attributed result contracts.
- Untrusted structured operation proposals.
- Host-accepted CiAi report and source-artifact provenance contexts.
- Comparison snapshots and binary framing over `FSM_Serialization.IBinaryStream`.
- Provider failure handling and expanded deterministic tests.

**Do not merge the PR wholesale.** Review each contract and its tests against the current core. In particular, the binary codec introduces a compile-time `FSM_Serialization` dependency and the candidate workflow uses a separate development-source checkout plus an exact published-package verification path. Confirm that the dependency is approved, correctly versioned, and consistent with the Workshop package publication cascade before integrating it. The host must remain the authority for accepting CI evidence; a HeadlessAi value object can validate structure and binding but cannot authenticate the provider's verdict.

The candidate's historical passing checks do not verify current development and do not authorize integration. A further hard blocker is that `AuthorizedBranch` requires a candidate feature ref, which conflicts with Sith's exact-two-branch model. Refactor provenance to immutable commit identities and host-verified ref facts without requiring HeadlessAi or the host to create a third persistent Git branch. The generic operation-proposal type also overlaps CommandAi's ownership, and the binary codec introduces an unapproved `FSM_Serialization` dependency.

### PR #21 — read-only Sith evaluator

[PR #21](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/pull/21) is draft/open and changes `.github/workflows/sith-policy.yml` from `contents: write` to `contents: read`, removes the generated-evidence commit/push path, and retains JSON/SVG evidence as a 30-day Actions artifact even on failed evaluations. This protects immutable `master` from cleanup-triggered writes. Its exact-head Build/Test/Coverage/Pack run [#49494213371](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49494213371) passed, but that run exercised the build workflow, not the modified Sith workflow. The PR's Sith workflow still needs an exact-head execution and artifact review before it can be considered validated. Do not merge, deploy, publish, or delete the temporary branch as part of this review.

### PR #16 — ecosystem adoption assessment

[PR #16](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/pull/16) is closed as superseded, not merged. Its unique dated assessment is preserved in canonical development at `docs/ecosystem/HEADLESSAI_ECOSYSTEM_ADOPTION_ASSESSMENT.md`; the surplus branch is ready for owner deletion. Its recommendations remain advisory and do not authorize changes to consumer repositories or new package dependencies.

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

