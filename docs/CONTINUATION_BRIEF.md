<!-- The Singularity Workshop moniker -->
<p align="center">
  <a href="https://github.com/TrentBest">
    <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop — animated workshop moniker" width="720" />
  </a>
</p>

# Continuation Brief — HeadlessAi

## Current checkpoint — 2026-12-15 UTC

The credential-query denylist now includes normalized provider aliases for `x-api-key`, `x-goog-api-key`, `Ocp-Apim-Subscription-Key`, `subscription_key`, and `x-amz-security-token`, alongside the existing generic key/token, AWS signature/credential, access-token, and secret forms. The Azure alias normalization defect found by regression testing was corrected in source commit `6c5f2bc765937bce4edf2a40caa90d3fe9daa286`.

- **Implementation/test verification:** [Build/Test/Coverage/Pack run #49433688588](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49433688588) has completed its `verify` job successfully against exact source SHA `6c5f2bc765937bce4edf2a40caa90d3fe9daa286`. The build, test suite, package verification, quickstart compilation, and clean-consumer check passed.
- **Package artifact:** `headlessai-package` artifact `16830037460` was produced by that run. It is a verification artifact only; no NuGet publication.
- **Pages packaging:** the `pages-package` job is still queued; no new Pages artifact is claimed. The previously inspected offline Signal Laboratory artifact remains the last known Pages artifact and is not deployed.
- **Sith Policy:** the branch-policy gate remains blocked by four branches: `development`, `master`, `docs/headlessai-ecosystem-adoption-assessment`, and `feature/resumable-agent-turn-integration`. The two surplus branches require owner disposition; none were deleted.
- **Publication and deployment:** no merge, release, NuGet publication, Pages deployment, or branch deletion is authorized or claimed.

The source correction and regression tests are verified. Documentation has been refreshed to enumerate the provider aliases. The exact source SHA above is the verified implementation checkpoint; subsequent documentation-only commits must not be represented as having the same exact-head verification until their own run completes.

## Mission and domain

HeadlessAi is a standalone .NET 10 library for bounded, explicit HTTP invocation against configured AI-capable endpoints. It separates provider protocol mapping and transport safeguards from application policy.

The canonical development implementation includes request snapshots, provider-completion hardening, credential-bearing endpoint-query rejection with bounded repeated decoding, and the four-relay offline Signal Laboratory. Source `6709b91b02a7fe86adbf54e19eed02d09e4183b3` passed exact-head [Build/Test/Coverage/Pack run #49228449733](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49228449733). The Pages artifact provenance was inspected. A subsequent documentation-evidence refresh is now on development and has its own exact-head CI pending.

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

- Latest verified implementation and Pages source before the current documentation refresh: `6709b91b02a7fe86adbf54e19eed02d09e4183b3`; exact-head run #49228449733 passed. Pages artifact `16725180040` (14,190 bytes) was provenance-inspected; retention expires `2026-12-15T06:47:47Z`. The current candidate `2a0108f03d15f67df299dd534d0c55d6f9d259f5` expands the credential-query denylist to common `x-api-key`, Google API-key, subscription-key, and AWS security-token aliases, adds regression cases, and aligns security/domain documentation. Its exact-head Build/Test/Coverage/Pack and Sith Policy runs are pending; prior green evidence does not verify this candidate.
- `master`: current observed immutable package branch head `6642a80433a06ddc519b3c3149412d9973d9b521`.
- `feature/resumable-agent-turn-integration`: candidate head `c8d4002d17754f9c68331d4c8042c08109a97168`.
- `docs/headlessai-ecosystem-adoption-assessment`: surplus branch; current head not revalidated in this checkpoint.

Sith Policy [run #49228449482](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49228449482) is non-compliant because four branches remain: `development`, `master`, `feature/resumable-agent-turn-integration`, and `docs/headlessai-ecosystem-adoption-assessment`. Preserve the two surplus branches for owner review; do not delete or merge them autonomously.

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
- The current canonical source before the documentation refresh, including nested-encoding credential screening and regression coverage, is verified by exact-head run [#49228449733](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49228449733) on `6709b91b02a7fe86adbf54e19eed02d09e4183b3`.

## Exact canonical verification checkpoint

- **Verified implementation, package, and Pages checkpoint before the documentation refresh:** `6709b91b02a7fe86adbf54e19eed02d09e4183b3`.
- **Build/Test/Coverage/Pack:** [exact-head run #49228449733](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49228449733) passed build, tests, coverage, package creation/verification, clean-consumer checks, and Pages packaging.
- **NuGet verification artifact:** `headlessai-package` ID `16725030639`, 157,479 bytes; verification only, not published.
- **Pages artifact:** `github-pages` ID `16725180040`, 14,190 bytes. Exact source provenance is `6709b91b02a7fe86adbf54e19eed02d09e4183b3`, run #49228449733. The ZIP and nested TAR were unpacked; `build.json` and `experience.json` both matched the source SHA and run ID. The offline Signal Laboratory artifact is reviewable but not deployed. Retention expires `2026-12-15T06:47:47Z`.
- **Publication/deployment:** NuGet publication and Pages deployment jobs were skipped.
- **Historical checkpoints:** runs #1096, #1097, and #49221458428 remain historical evidence only.
- **Sith Policy:** [run #49228449482](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49228449482) failed because the same four branches remain; preserve the two surplus branches for owner review. No branch deletion or merge occurred. The intended permanent branch pair remains `development` + `master`.
- **Verification freshness:** run #49228449733 verifies only source `6709b91b02a7fe86adbf54e19eed02d09e4183b3`. It does not imply browser/device acceptance, live provider access, or public deployment. The subsequent documentation-only commit `21bc7694f3017a4baf2a257d73236795320d39b7` awaits its own exact-head workflow result.