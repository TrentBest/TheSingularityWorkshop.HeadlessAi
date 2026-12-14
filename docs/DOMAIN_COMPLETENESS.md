<!-- The Singularity Workshop moniker -->
<p align="center">
  <a href="https://github.com/TrentBest">
    <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop — animated workshop moniker" width="720" />
  </a>
</p>

# HeadlessAi Domain Completeness Plan

**Purpose:** define the full domain HeadlessAi should own inside the Workshop, distinguish implemented behavior from proposed capability, and make every public promise traceable to source, tests, and exact-head CI evidence. This is an engineering plan, not a claim that every target capability is complete.

## 1. Domain definition

HeadlessAi is the provider-neutral .NET capability for bounded AI endpoint communication. It owns explicit endpoint profiles, provider-specific HTTP protocol adaptation, one bounded invocation through host-owned transport, and normalized provider response extraction.

For the Workshop ADP, HeadlessAi's intended extension is a **bounded, provenance-aware, resumable model-turn exchange**: accept a host-authored task envelope, create an immutable canonical request snapshot, perform one provider invocation, and return an attributed untrusted result that the host can correlate with a later turn. Resumability means the host can explicitly create a later request linked to prior turn/candidate provenance. It does not mean HeadlessAi owns a durable conversation, scheduler, autonomous loop, or retry policy.

### Owned concepts

| Concept | HeadlessAi responsibility | Boundary |
|---|---|---|
| Profile | Immutable endpoint URI, HTTP method, headers, timeout, response bound, non-secret protocol settings | Not a secret vault, endpoint allowlist, or trust decision |
| Adapter | Maps normalized input to one explicit endpoint protocol and extracts normalized response content/metadata | Not universal provider equivalence |
| Header provider | Resolves request-time headers through a host-supplied provider | Host owns secret storage, rotation authority, and authorization |
| Template | Reusable profile + adapter + optional header provider | Configuration, not a running autonomous agent |
| Agent | Sends one invocation through host-injected HTTP transport | Not a thread, model, memory, or permission grant |
| Input/output | Bounded normalized request and immutable response data | Provider content remains untrusted |
| Agent-turn envelope (target) | Bounded task, repository/candidate lineage, correlation, expiry, limits, and evidence references | Host authors and authorizes the task |
| Provider-neutral request snapshot | Implemented (`HeadlessAiRequestSnapshot` v1) | Canonical UTF-8 JSON and deterministic SHA-256 fingerprint over bounded `HeadlessAiInput`; excludes endpoint/provider payloads and grants no authority |
| Turn executor/result (target) | Exactly one provider invocation and an attributed, bounded result | No durable lifecycle, retry loop, or action execution |
| Accepted CI context (target) | Carries opaque host-accepted report bytes and provenance bindings when supplied by the host | CiAi/host independently authenticate and accept CI evidence |
| Comparison snapshot (candidate) | Preserves provider attribution and assessments without inferring consensus | Does not select a winner or grant authority |

### Responsibilities that remain outside HeadlessAi

- **CiAi:** ADP admission, assignment, pipeline policy, required evidence, exact-SHA CI verdicts, and governed feedback triggers.
- **CommandAi:** generic versioned command-proposal representation and codec. HeadlessAi must not define a competing generic operation-proposal vocabulary.
- **ProtocolAi / GrammarAi:** application-owned vocabulary identity and grammar structure; neither grants authority.
- **Authenticated host / FSM_Execution:** durable task and conversation lifecycle, scheduling, retries, idempotency policy, concurrency/cost budgets, evidence acceptance, authorization, repository operations, and consequential execution.
- **GitHub Actions / CI provider:** authoritative workflow, run, attempt, job, step, and artifact facts.
- **Human approval policy:** code review/merge and privileged release actions.

## 2. Implementation status — canonical development

The current canonical source is `development`; do not treat the separate resumable-turn PR as merged implementation. `HeadlessAiRequestSnapshot` supplies the first narrow resumable-turn building block: deterministic identity for an immutable provider-neutral input snapshot. The built-in direct-HTTP adapters are deliberately text-only and reject incomplete/refusal/tool-action outcomes rather than returning partial text as a completed answer. The endpoint profile now also rejects credential-bearing query parameter names after percent-decoding and separator normalization; ordinary non-secret query parameters remain supported. This security addition is verified at exact head `4f3ef9fdb2494771c17d267d989c34a99837fe7e` by [run #49214850790](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49214850790).

| Capability | Canonical status | Evidence / limitation |
|---|---|---|
| Immutable endpoint profiles and reusable templates | Implemented | Source and public usage docs |
| Fluent `HeadlessAi.Configure(...)` facade | Implemented | Composes existing profile/template contracts; does not own transport |
| Host-injected reusable `HttpClient` | Implemented | Agent never disposes the host transport |
| Raw-text, delegate, JSON adapters | Implemented | Explicit extension points |
| OpenAI Responses, Gemini generateContent, Anthropic Messages adapters | Implemented | Text-focused protocol slices; reject incomplete/refusal/tool-call outcomes and malformed JSON shapes; no provider tool execution or full feature parity |
| Request-time header provider | Implemented | Host supplies secrets; headers are bounded and validated |
| Cancellation, configured timeout, response bounds | Implemented | Deterministic transport tests |
| Normalized content and supported usage metadata | Implemented | Adapter-specific extraction only |
| Stable provider parse-error taxonomy | Implemented | `HeadlessAiProviderResponseException` distinguishes `malformed_provider_json` from `invalid_provider_response`; no raw body is retained |
| Provider-neutral immutable request snapshot and deterministic fingerprint | Implemented on canonical `development` | `HeadlessAiRequestSnapshot` v1; included in exact-head Build/Test/Coverage/Pack run #1097 on `afe4df9313ccb11ebc1692c77c6bc9323071bba0` |
| Bounded agent-turn envelope, candidate lineage, expiry, and evidence references | Proposed in PR #13 | Not part of canonical `development` |
| One-shot turn executor and attributed result | Proposed in PR #13 | Not part of canonical `development` |
| Host-accepted CiAi report/source-artifact context | Proposed in PR #13 | HeadlessAi must not authenticate the report or independently attest provider evidence |
| Multi-provider comparison snapshot | Proposed in PR #13 | Must preserve attribution and uncertainty; no automatic consensus |
| Binary turn/comparison framing over FSM_Serialization | Proposed in PR #13 | Dependency and publication cascade require verification before adoption |
| Durable conversation, autonomous retry/repair loop, repository mutation | Not owned | Host / FSM_Execution / CiAi responsibility |
| Provider streaming, rich multimodal, provider tool execution | Not implemented | Future scope only if concrete consumers justify it |

## 3. PR #13 selective reconciliation

[PR #13 — Integrate v1 resumable agent-turn contracts](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/pull/13) is draft/open and is not canonical development. The current candidate contains 47 changed files and is substantially divergent from canonical development: GitHub compare checked 2026-12-14 confirms a divergent history with 349 candidate-only commits; the behind count is intentionally treated as volatile as `development` advances. The [live compare](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/compare/development...feature/resumable-agent-turn-integration) is authoritative. and a divergent history; merge base `df1f4d1cfeaa7adb4fae4d6589e2ae3f60933094`. The PR description's historical 319/0 figures are stale. See the [live compare](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/compare/development...feature/resumable-agent-turn-integration) before any integration decision. It must not be merged wholesale.

The candidate contains useful work to review in independently testable slices:

1. Bounded turn envelope, expiry, branch/commit lineage, resource limits, and evidence references.
2. Provider-neutral canonical input snapshot and SHA-256 fingerprint (a narrow v1 implementation now exists on `development`); compare its semantics with the candidate before extending the schema.
3. One-shot provider execution, timeout/cancellation handling, provider attribution, and result validation.
4. Opaque host-accepted CiAi report and source-artifact context.
5. Provider comparison snapshots and bounded binary framing.
6. Deterministic tests and source-grounded documentation.

Two explicit integration gates remain:

- **CommandAi proposal ownership:** the candidate introduces `HeadlessAiAgentOperationProposal` and embeds it in a HeadlessAi turn proposal. CiAi's current contract assigns generic versioned command proposals to CommandAi. Resolve this by consuming/carrying CommandAi's public proposal contract at the appropriate host boundary; do not fork the generic proposal model inside HeadlessAi.
- **FSM_Serialization dependency:** the candidate binary codec references `FSM_Serialization.IBinaryStream` and adds a development ProjectReference plus a pinned published-package path. The observed dependency source versions are development `1.0.1` and master `1.0.0`. Verify the exact public stream contract, published package availability, compatibility, and release cascade before accepting this dependency. A successful pack does not prove that a dependency was published.

The candidate's previous successful CI evidence does not verify canonical development and does not authorize merge, dependency publication, NuGet release, or deployment. Findings are recorded in the [PR #13 discussion](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/pull/13).

## 4. Security and trust requirements

- HTTPS is required by default; HTTP requires explicit opt-in for trusted local/test endpoints.
- Reject endpoint user information and fragments. Credentials belong in host-managed request-time header providers.
- The host supplies and owns `HttpClient`; redirect policy and outbound destination allowlists must be explicit. Disabling redirects alone is not complete SSRF protection.
- Bound request and response content, metadata, headers, error excerpts, and turn context before buffering or serialization.
- Preserve caller cancellation distinctly from configured timeout.
- Never log or persist secrets, raw credentials, or unredacted sensitive provider errors.
- Treat prompts, evidence references, CI reports, provider metadata, model output, and proposals as untrusted data unless the host independently validates their provenance.
- A SHA-256 digest binds bytes; it does not authenticate the source or prove a CI verdict.
- Never automatically retry potentially billable POST requests. Retry and idempotency policy belong to the host.
- Never allow model output to grant capabilities, authorize repository writes, approve a merge, publish a package, or deploy a site.

## 5. Exact verification checkpoint

- **Latest verified implementation source:** `1639f1769a50ae9c77a175c17ae344504be0faae` (golden-vector test literal corrected); documentation evidence was refreshed on the preceding head `d64ba94d3c869ce63965fcde58e1525ecb33139d`.
- **Exact-head Build/Test/Coverage/Pack:** [run #49221458428](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49221458428) completed successfully on exact source `1639f1769a50ae9c77a175c17ae344504be0faae`. Restore, build, tests with coverage, pack, package audit, quickstart compilation against the packed NuGet artifact, clean-consumer verification, Pages packaging, and Pages JavaScript/provenance checks passed.
- **NuGet package artifact:** `headlessai-package` ID `16721321180`, 158,912 bytes, SHA-256 `6e11e4c40739a9b746756627d3184501f33eb09e93db9ed1ea22537a6297b0e6`. Verification artifact only; not published.
- **Fresh Pages artifact:** `github-pages` ID `16720144057`, 13,870 bytes, SHA-256 `06340f956a2a5a6f1a059be4ad7d34a5992ff87217df54a7a83c437ef8e9b9a0`, produced by [run #49221458428](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49221458428) from exact source `1639f1769a50ae9c77a175c17ae344504be0faae`. It contains the packaged Signal Laboratory site and generated provenance/destination manifests; artifact only, not deployed. Retention expires `2026-12-15T05:43:20Z`.
- **Publication/deployment:** NuGet publication and Pages deployment jobs were skipped. No release or public deployment is claimed.
- **Older artifact:** Pages artifact `16718439355` (source `4f3ef9f...`) is superseded by the fresh documentation-head artifact above; the older `afe4df...` artifact is historical.
- **Publication/deployment:** NuGet publication and Pages deployment jobs were skipped. No release or public deployment is claimed.
- **Superseded run:** run #1096 failed on an intermediate test-only correction. It was superseded by the corrected exact-head commit and successful run #1097; do not use #1096 as the current checkpoint.
- **Sith Policy:** [run #521](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49221458291) reports non-compliance: four branches exist (`development`, `master`, `feature/resumable-agent-turn-integration`, and `docs/headlessai-ecosystem-adoption-assessment`). Preserve both surplus branches for owner review; no branch was deleted, merged, or rewritten. The permanent branch model remains `development` + `master`.
- **Verification scope:** #1097 validates the exact source SHA above. It does not validate later commits, browser/device acceptance, a live provider call, or a public Pages deployment.

Every meaningful batch must be verified against the exact resulting development SHA. A green run for an earlier commit does not verify a later candidate.

## 6. StoryBuilder and Pages experience

The repository-owned public experience is the **Signal Laboratory**: a first-person 3D expedition through endpoint invocation, provider protocol adaptation, normalized response handling, and the host trust boundary. Three relays and provider-specific holograms teach the boundary; the browser experience remains offline. It does not execute the .NET assembly, call live providers, or use credentials in the browser.

The experience carries the shared 👐 JAZZ HANDS signature and StoryBuilder return link, uses WASD/arrow movement and left-click/E relay interaction, offers a five-beat silent opening with Skip/Replay, respects reduced-motion preferences, and displays exact artifact provenance. A generated `experience.json` declares the stable destination identity, ownership, beats, proof classifications, controls, accessibility, audio, and handoffs. Provider pylons show deterministic protocol/completion examples. Pages packaging is not public deployment. The browser scene uses a pinned Three.js module and does not claim Renderer or Visualize integration. Browser/device acceptance remains a separate gate. The latest Pages artifact is `16720144057` from run #49221458428, exact source `1639f1769a50ae9c77a175c17ae344504be0faae`, SHA-256 `06340f956a2a5a6f1a059be4ad7d34a5992ff87217df54a7a83c437ef8e9b9a0`; packaging succeeded, but browser/device acceptance and deployment remain outstanding.

StoryBuilder's current development destination register contains `headlessai-signal-laboratory` in [site/destinations.json](https://github.com/TrentBest/StoryBuilder/blob/development/site/destinations.json). Its prior HeadlessAi handoff was refreshed against the earlier `3843653...` checkpoint; the newest artifact advances the evidence to source `1639f1769a50ae9c77a175c17ae344504be0faae`, run #49221458428, and Pages artifact `16720144057` (13,870 bytes; SHA-256 `06340f956a2a5a6f1a059be4ad7d34a5992ff87217df54a7a83c437ef8e9b9a0`). The package artifact is version 1.0.0 and was not published. The latest artifact evidence is recorded in [StoryBuilder issue #26 comment #7688971579](https://github.com/TrentBest/StoryBuilder/issues/26#issuecomment-7688971579). StoryBuilder owns the destination-register refresh. StoryBuilder owns refreshing its destination register. Keep readiness `partial` and `canonicalRoute: null` until browser/device review, owner-authorized deployment, and independent public-route observation.

- [StoryBuilder shared Pages experience contract — issue #26](https://github.com/TrentBest/StoryBuilder/issues/26)
- [HeadlessAi experience coordination — issue #19](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/issues/19)

StoryBuilder owns shared narrative continuity and navigation. HeadlessAi owns its source-grounded technical content and evidence. Keep fictional framing distinct from verified implementation.

## 7. Ordered plan of attack

### P0 — Canonical contract and evidence
- [x] Maintain a root-level CiAi `AgentOnboarding.md` and align local agent instructions with CiAi's ADP authority.
- [x] Align the continuation brief and CiAi integration guide with canonical implementation and current ownership boundaries.
- [x] Repair README badge/Pages-link line breaks so Markdown renders correctly.
- [x] Exact-head Build/Test/Coverage/Pack run #1083 passed on `bcd92858004dbe6e93ba469713aa4b83f1f2d1af`; the first-person Pages module passed syntax validation, the generated destination declaration matched the exact source/run, the provider response taxonomy tests passed, and the 1.0.0 package audit plus clean-consumer compilation succeeded.
- [x] Refresh the StoryBuilder handoff with exact-head source/run/artifact evidence; [issue #26 comment #7688971579](https://github.com/TrentBest/StoryBuilder/issues/26#issuecomment-7688971579). StoryBuilder's own destination-register refresh remains outstanding.

### P1 — Reconcile bounded agent turns
- [ ] Review envelope validation, resource limits, expiry, branch/ref safety, and request immutability.
- [ ] Review provider execution failure semantics, timeout/cancellation distinction, response bounds, and metadata sanitization.
- [ ] Resolve CommandAi proposal ownership before accepting any proposal-shaped result contract.
- [ ] Verify accepted CI context remains opaque and host-authenticated; HeadlessAi must never issue the CI verdict.
- [ ] Verify comparison semantics preserve provider attribution and do not infer consensus.
- [ ] Verify the FSM_Serialization contract and exact published dependency before integrating binary framing.
- [ ] Add/retain deterministic tests for malformed response, stale/mismatched candidate, expiry, duplicate delivery semantics, limits, and provenance mismatch.

### P2 — Provider correctness and security
- [ ] Complete a full request/response schema review for each built-in adapter. On 2026-12-13, response completion semantics were checked against the official [OpenAI Responses reference](https://developers.openai.com/api/reference/resources/responses/methods/create), [Gemini GenerateContent response reference](https://docs.cloud.google.com/gemini-enterprise-agent-platform/reference/rest/v1beta1/GenerateContentResponse), and [Anthropic stop-reason guide](https://platform.claude.com/docs/en/build-with-claude/handling-stop-reasons); final-state/refusal/tool-call handling and malformed response-shape fixtures were added. Full option/version coverage remains open.
- [ ] Expand success, missing-content, malformed-response, and error-envelope fixtures for OpenAI Responses, Gemini generateContent, and Anthropic Messages.
- [ ] Review redirect behavior, endpoint trust, secret handling, redaction, response size and cancellation edge cases.
- [ ] Keep retries, rate/cost budgets, and concurrency in the host.

### P3 — Package and learning experience
- [ ] Inspect the packed NuGet archive and nuspec, including README rendering, XML docs, license, dependency list, and quickstart.
- [ ] Keep all examples marked Verified, Source-checked, or Conceptual according to evidence.
- [ ] Expand offline benchmarks and publish only measured results.
- [ ] Keep Signal Laboratory source, Gallery, StoryBuilder register, and artifact evidence synchronized.
- [ ] Obtain explicit owner approval before merge, branch deletion, NuGet publication, release, or Pages deployment.

## 8. Evidence rule

Every completed item needs a source/test/CI/artifact reference or a reproducible verification note. A documentation statement is not proof of implementation; a fixture is not proof of every provider variant; a fingerprint is not authentication; a packed artifact is not a published package; a green CI run is not release approval.

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>
