<!-- The Singularity Workshop moniker -->
<p align="center">
  <a href="https://github.com/TrentBest">
    <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop — animated workshop moniker" width="720" />
  </a>
</p>

# Continuation Brief — HeadlessAi

## Mission and domain

HeadlessAi is a standalone .NET 10 library for bounded, explicit HTTP invocation against configured AI-capable endpoints. It separates provider protocol mapping and transport safeguards from application policy.

The canonical development implementation includes request snapshots, provider-completion hardening, and credential-bearing endpoint-query rejection. The implementation source `4f3ef9fdb2494771c17d267d989c34a99837fe7e` passed [run #49214850790](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49214850790); the subsequent documentation head `3843653e2598de10caefdab63d80440e6c8559df` passed [run #49215560329](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49215560329), including build, tests with coverage, package audit, quickstart compilation, clean-consumer verification, and Pages packaging. The fresh Pages artifact is tied to that exact documentation head.

- Immutable endpoint profiles and reusable agent templates.
- Constructor-based composition and the additive `HeadlessAi.Configure(...)` fluent facade.
- Host-injected, reusable `HttpClient`; optional request-time header provider for host-managed credentials.
- Raw-text, delegate, JSON, OpenAI Responses, Gemini generateContent, and Anthropic Messages adapters.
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

Current observed inventory:

- Latest verified implementation source: `4f3ef9fdb2494771c17d267d989c34a99837fe7e`; latest verified development/docs head: `3843653e2598de10caefdab63d80440e6c8559df` (run #49215560329 passed).
- `master`: last recorded immutable package branch head `0427d4d9040d739c8d1b22cf0a5dd27940ba61a1`.
- `feature/resumable-agent-turn-integration`: candidate head `c8d4002d17754f9c68331d4c8042c08109a97168`.
- `docs/headlessai-ecosystem-adoption-assessment`: surplus branch; current head not revalidated in this checkpoint.

Sith Policy is non-compliant because four branches remain: `development`, `master`, `feature/resumable-agent-turn-integration`, and `docs/headlessai-ecosystem-adoption-assessment`. Preserve the two surplus branches for owner review; do not delete or merge them autonomously.

## Open review candidates

### PR #13 — resumable agent-turn contracts

[PR #13](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/pull/13) is draft/open and is not canonical development. Its head is `c8d4002d17754f9c68331d4c8042c08109a97168`; GitHub compare checked 2026-12-14 confirms a divergent history with 349 candidate-only commits; the behind count is intentionally treated as volatile as `development` advances; merge base `df1f4d1cfeaa7adb4fae4d6589e2ae3f60933094`. See the [live compare](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/compare/development...feature/resumable-agent-turn-integration). The PR is not mergeable. Its description's earlier 319/0 comparison is stale. The candidate changes 47 files (+7,448 / -363).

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

## Latest verified source change

- `HeadlessAiRequestSnapshot.cs` and deterministic tests were added on `development`.
- Canonical JSON fixes schema/version/property order and sorts metadata keys ordinally; `sha256:` fingerprints the exact canonical UTF-8 bytes. Returned bytes are defensive copies.
- The fingerprint excludes endpoint profiles, provider-specific wire bodies, headers, credentials, and responses. It proves neither execution nor authority.
- The updated domain-completeness plan and this brief distinguish the implemented input snapshot from the still-proposed full agent-turn envelope.
- Provider completion hardening is now verified by exact-head Build/Test/Coverage/Pack run [#1097](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49211591053) on `afe4df9313ccb11ebc1692c77c6bc9323071bba0`. Build, regression tests with coverage, package audit, quickstart compilation against the packed package, clean-consumer verification, Pages contract checks, and embedded 3D module syntax all passed.

## Exact canonical verification checkpoint

- **Verified implementation, package, and Pages checkpoint:** `afe4df9313ccb11ebc1692c77c6bc9323071bba0`.
- **Build/Test/Coverage/Pack:** [exact-head run #1097](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49211591053) completed successfully on the exact SHA above. Build, regression tests with coverage, package audit, quickstart compilation against the packed package, clean-consumer verification, Pages contract checks, and embedded 3D module syntax validation passed.
- **NuGet package artifact:** `headlessai-package` ID `16717191102`, 157,794 bytes, SHA-256 `02aaf61418220809a20d265952e6181fe21e8ba3fc11890ec65107c8b17b24bf`. Verification artifact only; not published.
- **Fresh Pages artifact:** `github-pages` ID `16719391509`, 13,766 bytes, SHA-256 `68285f542c099d571c3fb858785dbfb2f9d874f34949221dc4b57b4e46cb8769`. Exact source provenance is `3843653e2598de10caefdab63d80440e6c8559df`, run #49215560329. It contains `index.html`, `experience.json`, and `build.json`; exact source/run provenance, destination identity, first-person mode, five beats, accessibility/reduced-motion, StoryBuilder/Jazz Hands markers, and JavaScript syntax checks passed. Artifact only, not deployed. Retention expires 2026-12-15T05:07:38Z.
- **NuGet verification artifact:** `headlessai-package` ID `16719091209`, 158,676 bytes, SHA-256 `40bff4cb400c9a091e158862fa17c63047913872437abfb5e735b1cf1e538845`; verification only, not published.
- **Publication/deployment:** NuGet publication and Pages deployment jobs were skipped.
- **Superseded intermediate run:** #1096 failed before the corrected Gemini assertion was committed; #1097 verifies the corrected exact head.
- **Sith Policy:** preserve surplus branches for owner review; no branch deletion or merge occurred. The intended permanent branch pair remains `development` + `master`.
- **Verification freshness:** #1097 verifies only the exact SHA above. It does not imply browser/device acceptance, live provider access, or public deployment.

After every meaningful source or documentation batch, verify CI against the exact resulting development head. Do not report a queued run as passing.

## StoryBuilder and Pages coordination

HeadlessAi's repository-owned visitor experience is the **Signal Laboratory**: a first-person 3D expedition through endpoint invocation, provider protocol adaptation, normalized response handling, and the host trust boundary. It has three interactive relays, three provider pylons, a silent five-beat opening, and a gated host-authority threshold. It does not call live providers, use credentials, or execute the .NET assembly in the browser.

The canonical Pages workflow validates and packages the first-person 3D experience, generated StoryBuilder destination declaration, and exact build provenance manifest. The entry surface displays its source SHA and workflow run. Packaging is not public deployment.

StoryBuilder's development destination register contains `headlessai-signal-laboratory` in [site/destinations.json](https://github.com/TrentBest/StoryBuilder/blob/development/site/destinations.json). The latest HeadlessAi artifact evidence is now source `3843653e2598de10caefdab63d80440e6c8559df`, run #49215560329, Pages artifact `16719391509`, SHA-256 `68285f542c099d571c3fb858785dbfb2f9d874f34949221dc4b57b4e46cb8769`; the refreshed handoff is recorded in [StoryBuilder issue #26 comment #7688244691](https://github.com/TrentBest/StoryBuilder/issues/26#issuecomment-7688244691), and needs this new artifact evidence appended for StoryBuilder review. StoryBuilder owns reviewing and refreshing its destination register; HeadlessAi has not modified it. Keep `readiness: partial` and `canonicalRoute: null` until StoryBuilder validates the fresh artifact, browser/device acceptance occurs, a separately authorized deployment is performed, and the public route is independently observed. The Pages package and deployment jobs are distinct; the fresh package job succeeded while deployment was skipped. The Signal Laboratory's generated `experience.json` declares destination identity, ownership, five beats, proof, controls, accessibility, audio, and handoffs.

- [StoryBuilder shared Pages experience contract — issue #26](https://github.com/TrentBest/StoryBuilder/issues/26)
- [HeadlessAi experience coordination — issue #19](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/issues/19)

StoryBuilder owns shared narrative continuity, roster registration, and navigation. HeadlessAi owns its source-grounded content and artifact evidence. Do not claim a public deployment or live behavior from an uploaded artifact.

## Next engineering sequence

1. Keep the public API and source documentation synchronized; validate every example against current signatures.
2. Audit provider protocol success and failure envelopes, malformed content, usage metadata, and cancellation with deterministic fixtures.
3. Review endpoint/redirect and outbound-network trust boundaries; keep transport policy host-owned and explicit.
4. Audit package metadata, README rendering, XML docs, changelog, license, and packed contents.
5. Reconcile PR #13 in small reviewed slices, beginning with the one-shot turn contracts; defer binary serialization until the dependency/publication contract is proven.
6. Expand reproducible offline benchmarks; make no performance or token-savings claims without measurements.
7. Keep CiAi's evidence acceptance, authorization, and autonomous workflow lifecycle outside HeadlessAi.
8. Obtain explicit owner approval before merge, branch deletion, release, NuGet publication, or Pages deployment.

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>
