<!-- The Singularity Workshop moniker -->
<p align="center">
  <a href="https://github.com/TrentBest">
    <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop — animated workshop moniker" width="720" />
  </a>
</p>

# Continuation Brief — HeadlessAi

## Mission and domain

HeadlessAi is a standalone .NET 10 library for bounded, explicit HTTP invocation against configured AI-capable endpoints. It separates provider protocol mapping and transport safeguards from application policy.

The canonical development implementation includes request snapshots, provider-completion hardening, credential-bearing endpoint-query rejection, and a four-relay Signal Laboratory that teaches canonical request identity. Exact source `60de9d9ec2d1154a85639de7eaff82a3a63ac73e` passed [run #49223900306](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49223900306), including build, tests with coverage, package audit, quickstart compilation, clean-consumer verification, Pages packaging, and the snapshot relay's machine-checked proof declaration.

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

- Latest verified implementation and Pages source: `60de9d9ec2d1154a85639de7eaff82a3a63ac73e`; exact-head run #49223900306 passed. The latest Pages artifact is `16721778842` (14,189 bytes), retained until `2026-12-15T06:03:17Z`.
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
- The current canonical source, including provider-completion hardening, the corrected request-snapshot golden vector, and the four-relay Signal Laboratory, is verified by exact-head run [#49223900306](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49223900306) on `60de9d9ec2d1154a85639de7eaff82a3a63ac73e`.

## Exact canonical verification checkpoint

- **Verified implementation, package, and Pages checkpoint:** `60de9d9ec2d1154a85639de7eaff82a3a63ac73e`.
- **Build/Test/Coverage/Pack:** [exact-head run #49223900306](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49223900306) passed restore, Release build, tests with coverage, coverage preparation/upload, package creation/audit, quickstart compilation against the packed package, clean-consumer restore/build, and Pages packaging.
- **NuGet verification artifact:** `headlessai-package` ID `16722431584`, 157,204 bytes; verification only, not published.
- **Pages artifact:** `github-pages` ID `16721778842`, 14,189 bytes. Exact source provenance is `60de9d9ec2d1154a85639de7eaff82a3a63ac73e`, run #49223900306. The four-relay Signal Laboratory, canonical snapshot proof declaration, five-beat cinematic, accessibility/reduced-motion, StoryBuilder/Jazz Hands markers, and embedded JavaScript syntax checks passed. Artifact only, not deployed. Retention expires `2026-12-15T06:03:17Z`.
- **Publication/deployment:** NuGet publication and Pages deployment jobs were skipped.
- **Historical checkpoints:** runs #1096, #1097, and #49221458428 remain historical evidence only.
- **Sith Policy:** [run #49223900077](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49223900077) remains non-compliant because four branches exist; preserve the two surplus branches for owner review. No branch deletion or merge occurred. The intended permanent branch pair remains `development` + `master`.
- **Verification freshness:** run #49223900306 verifies only the exact SHA above. It does not imply browser/device acceptance, live provider access, or public deployment.