<!-- The Singularity Workshop moniker -->
<p align="center">
  <a href="https://github.com/TrentBest">
    <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop — animated workshop moniker" width="720" />
  </a>
</p>

# HeadlessAi Domain Completeness Plan

## Current checkpoint — 2026-12-16 UTC

Last fully verified source baseline: `a6be4bd759a0789b86f64056b9cc3eb97a4f0c77`, exact-head Build/Test/Coverage/Pack [run #1238](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49492582879), with `verify` and `pages-package` passing. Package artifact [16856084130](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49492582879) and Pages artifact [16856323336](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49492582879) are review artifacts only; publication/deployment were skipped. Current development is `59a73a8355fb1dc6ffb52af5f06104d599df77b4`; its exact-head Build/Test/Coverage/Pack [run #49695483702](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49695483702) is queued, so the new Retry-After code/test and documentation updates are not yet verified.

The canonical implementation includes immutable provider-neutral request snapshots, explicit adapter capability declarations, and optional content-free invocation diagnostics. Diagnostics tests cover success, HTTP failure, malformed provider response, timeout, caller cancellation, transport failure, and observer failure. Diagnostics exclude prompts, responses, endpoint URIs, headers, credentials, and exception messages.

The live branch inventory contains five refs: `development` (`59a73a8355fb1dc6ffb52af5f06104d599df77b4`), `master` (`01ce4ab8774c1cc1eb2f9cd5f54999dba3872a3e`), `feature/resumable-agent-turn-integration` (`c8d4002d17754f9c68331d4c8042c08109a97168`), `docs/headlessai-ecosystem-adoption-assessment` (`c01cdc024e39695ea70fbbc88ce275e2dcd54dc1`), and temporary `fix/sith-policy-preserve-master` (`495bf92e528436f11789269736108e7e60272d2e`). Sith Policy run [#643](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49494140185) failed closed on the five-ref inventory. That run executed the existing development workflow, not PR #21's proposed read-only workflow.

PR #21 is draft/open and changes the local Sith workflow to read-only evidence artifacts so cleanup cannot write to immutable `master`. The earlier exact-head Build/Test/Coverage/Pack run [#49494213371](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49494213371) passed on its pre-validation-comment head. The latest exact-head Sith attempt [#49695545261](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49695545261) was cancelled before a job started when newer branch-push runs superseded it; re-trigger after the final documentation push. PR #13 remains draft/open/unmerged and divergent (349 candidate-only commits, 278 behind); its turn-execution work is salvage-only, not canonical. PR #16 is closed as superseded; its dated assessment is preserved in canonical development, while its surplus branch still awaits owner deletion.

StoryBuilder's `headlessai-signal-laboratory` destination remains partial with `canonicalRoute: null`. The six-beat first-person scene is an offline teaching fixture, not live provider traffic or a deployed public route. Browser/device acceptance, StoryBuilder registry reconciliation, separately authorized deployment, and independent public-route observation remain outstanding.

**Purpose:** define the full domain HeadlessAi should own inside the Workshop, distinguish implemented behavior from proposed capability, and make every public promise traceable to source, tests, and exact-head CI evidence. This is an engineering plan, not a claim that every target capability is complete.

## 1. Domain definition

HeadlessAi is the provider-neutral .NET capability for bounded AI endpoint communication. It owns explicit endpoint profiles, provider-specific HTTP protocol adaptation, one bounded invocation through host-owned transport, and normalized provider response extraction.

For the Workshop ADP, HeadlessAi's intended extension is a **bounded, provenance-aware, resumable model-turn exchange**: accept a host-authored task envelope, create an immutable canonical request snapshot, perform one provider invocation, and return an attributed untrusted result that the host can correlate with a later turn. Resumability means the host can explicitly create a later request linked to prior turn/candidate provenance. It does not mean HeadlessAi owns a durable conversation, scheduler, autonomous loop, or retry policy.

### Owned concepts

| Concept | HeadlessAi responsibility | Boundary |
|---|---|---|
| Profile | Immutable endpoint URI, HTTP method, headers, timeout, response bound, non-secret protocol settings | Not a secret vault, endpoint allowlist, or trust decision |
| Adapter | Maps normalized input to one explicit endpoint protocol and extracts normalized response content/metadata | Not universal provider equivalence |
| Adapter capabilities | Optional, explicit flags for text, streaming, multimodal, structured output, and native tool-call representation | Describes adapter contract only; current built-ins declare text input/output; no tool execution or provider-wide guarantee |
| Header provider | Resolves request-time headers through a host-supplied provider | Host owns secret storage, rotation authority, and authorization |
| Template | Reusable profile + adapter + optional header provider | Configuration, not a running autonomous agent |
| Agent | Sends one invocation through host-injected HTTP transport and emits optional content-free completion diagnostics | Not a thread, model, memory, or permission grant |
| Invocation diagnostics | Correlation ID, profile/adapter identity, outcome, duration, optional HTTP status, and stable error code | No prompt/response body, endpoint, headers, credentials, or exception text; observer is not an audit authority |
| HTTP Retry-After metadata | Implemented on current development; exact-head CI pending | Preserves optional typed server guidance on `HeadlessAiHttpException`; no automatic retry; host retains idempotency, deadlines, budgets, and retry authority |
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

The canonical implementation remains `development`; PR #13 is separate and unmerged. `HeadlessAiRequestSnapshot` provides deterministic identity for an immutable provider-neutral input snapshot. Built-in direct-HTTP adapters remain text-focused and reject incomplete, refusal, or tool-action outcomes rather than returning partial text as a completed answer. Endpoint validation rejects credential-bearing query parameter names after separator normalization and up to eight rounds of percent-decoding. The current alias set includes common API-key, Google API-key, Azure subscription-key, generic subscription-key, AWS security-token/signature, and access-token forms; ambiguous excessive nesting is rejected while ordinary non-secret query parameters remain supported. Regression fixtures cover multiply encoded aliases and excessive nesting. The Azure alias normalization correction is included in the exact-head verified development history. [Run #1159](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49434702033) passed on `78a6ba2e365edb56ff27e9d6a949fb968198e6e0`, including the verification and Pages packaging jobs.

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
| Optional adapter capability declarations | Implemented on `development`; exact-head verification pending | Built-in text adapters declare only text input/output; missing declarations remain unknown |
| Provider-neutral immutable request snapshot and deterministic fingerprint | Implemented on canonical `development` | `HeadlessAiRequestSnapshot` v1; exact-head Build/Test/Coverage/Pack and Pages packaging passed in run [#1159](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49434702033) on `78a6ba2e365edb56ff27e9d6a949fb968198e6e0` |
| Bounded agent-turn envelope, candidate lineage, expiry, and evidence references | Proposed in PR #13 | Not part of canonical `development` |
| One-shot turn executor and attributed result | Proposed in PR #13 | Not part of canonical `development` |
| Host-accepted CiAi report/source-artifact context | Proposed in PR #13 | HeadlessAi must not authenticate the report or independently attest provider evidence |
| Multi-provider comparison snapshot | Proposed in PR #13 | Must preserve attribution and uncertainty; no automatic consensus |
| Binary turn/comparison framing over FSM_Serialization | Proposed in PR #13 | Dependency and publication cascade require verification before adoption |
| Durable conversation, autonomous retry/repair loop, repository mutation | Not owned | Host / FSM_Execution / CiAi responsibility |
| Provider streaming, rich multimodal, provider tool execution | Not implemented | Future scope only if concrete consumers justify it |

## 3. PR #13 selective reconciliation

[PR #13 — Integrate v1 resumable agent-turn contracts](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/pull/13) is draft/open and is not canonical development. It contains 47 changed files and is substantially divergent from canonical development. GitHub's 2026-12-16 comparison reports 349 candidate-only commits and 278 commits behind current `development`; the live compare remains authoritative as the branch advances. The [live compare](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/compare/development...feature/resumable-agent-turn-integration) is authoritative. The PR description's historical 319/0 figures are stale. Do not merge the candidate wholesale.

The candidate contains useful work to review in independently testable slices:

1. Bounded turn envelope, expiry, branch/commit lineage, resource limits, and evidence references.
2. Provider-neutral canonical input snapshot and SHA-256 fingerprint (a narrow v1 implementation now exists on `development`); compare its semantics with the candidate before extending the schema.
3. One-shot provider execution, timeout/cancellation handling, provider attribution, and result validation.
4. Opaque host-accepted CiAi report and source-artifact context.
5. Provider comparison snapshots and bounded binary framing.
6. Deterministic tests and source-grounded documentation.

A third hard blocker is the candidate envelope's required `AuthorizedBranch` feature ref: this would require a third Git branch during candidate work and conflicts with Sith's permanent exact-two-branch policy. Any resumable-turn design adopted here must bind immutable commit identities and rely on host-verified ref facts without requiring branch creation.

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

## 5. Prior exact verification checkpoint (historical — run #1159)

- **Canonical development source:** `78a6ba2e365edb56ff27e9d6a949fb968198e6e0`.
- **Exact-head Build/Test/Coverage/Pack:** [run #1159](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49434702033) passed on that exact SHA. Both `verify` and `pages-package` completed successfully.
- **NuGet verification artifact:** `headlessai-package` ID `16831484563`, 159,956 bytes; SHA-256 `b30182b9574f05368490b8cb11a529a1922c846b669e41877d9780c380ea8e74`. Not published.
- **Pages artifact:** `github-pages` ID `16831008471`, 14,091 bytes; SHA-256 `eb1284032dde91341b72caa93425dff80aad0ce15da2b405ef103133ee91bfc1`. ZIP and nested TAR inspected; embedded `build.json` and `experience.json` match the exact source SHA, run ID, and destination identity. Offline artifact only.
- **Sith Policy:** [run #563](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49434701589) fails closed on the four-branch inventory: `development`, `master`, `docs/headlessai-ecosystem-adoption-assessment`, and `feature/resumable-agent-turn-integration`. No branch was deleted.
- **PR #13:** draft/open/unmerged; compare is divergent, 349 commits ahead / 187 behind. Selective review only.
- **StoryBuilder handoff:** the latest exact-head artifact/evidence update is [issue #26 comment #7720424264](https://github.com/TrentBest/StoryBuilder/issues/26#issuecomment-7720424264). StoryBuilder owns destination registration and shared navigation. The destination is registered, but its evidence/checked revision and roster entry need StoryBuilder refresh.
- **Publication/deployment:** NuGet publication and Pages deployment were skipped. Browser/device acceptance and independent public-route observation remain outstanding; no merge, release, deployment, or branch deletion is claimed.

Every meaningful batch must be verified against the exact resulting development SHA. A green run for an earlier commit does not verify a later candidate.

## 6. StoryBuilder and Pages experience

The repository-owned experience is the **Signal Laboratory**: a first-person 3D expedition through endpoint invocation, provider protocol adaptation, normalized response handling, canonical request identity, and the host trust boundary. Four relays and provider-specific holograms teach the boundary; the browser experience remains offline. It does not execute the .NET assembly, call live providers, or use credentials in the browser.

The experience carries the shared 👐 JAZZ HANDS signature and StoryBuilder return link, uses WASD/arrow movement and left-click/E relay interaction, offers a six-beat silent opening with Skip/Replay, respects reduced-motion preferences, and displays exact artifact provenance. The generated `experience.json` declares destination identity, ownership, beats, proof classifications, controls, accessibility, audio, and handoffs. The pinned Three.js scene is a browser teaching instrument and does not claim Renderer or Visualize integration. Browser/device acceptance remains a separate gate.

The latest Pages artifact is `github-pages` ID `16845194822` from exact-head run #1175 on source `d2b0ab0900b73120bd21e2b6e8e2ea6c662f7a23`. The Pages packaging job passed its exact-source provenance, destination declaration, six-beat first-person scene, Jazz Hands handoff, reduced-motion, and embedded-module syntax checks. The artifact is an offline review artifact, not a public deployment. The subsequent documentation-only checkpoint commits are being reverified by their own exact-head workflow runs.

StoryBuilder's destination and roster records remain StoryBuilder-owned. The latest HeadlessAi evidence handoff is [issue #26 comment #7723398880](https://github.com/TrentBest/StoryBuilder/issues/26#issuecomment-7723398880), which requests a destination evidence refresh and a roster row while preserving readiness `partial` and `canonicalRoute: null` until browser/device review, owner-authorized deployment, and independent public-route observation. HeadlessAi owns technical content and evidence; StoryBuilder owns shared records and navigation.

- [StoryBuilder shared Pages experience contract — issue #26](https://github.com/TrentBest/StoryBuilder/issues/26)
- [HeadlessAi experience coordination — issue #19](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/issues/19)

StoryBuilder owns shared narrative continuity and navigation. HeadlessAi owns its source-grounded technical content and evidence. Keep fictional framing distinct from verified implementation.

## 7. Ordered plan of attack

### P0 — Canonical contract and evidence
- [x] Maintain a root-level CiAi `AgentOnboarding.md` and align local agent instructions with CiAi's ADP authority.
- [x] Align the continuation brief and CiAi integration guide with canonical implementation and current ownership boundaries.
- [x] Repair README badge/Pages-link line breaks so Markdown renders correctly.
- [x] Exact-head Build/Test/Coverage/Pack run #1083 passed on `bcd92858004dbe6e93ba469713aa4b83f1f2d1af`; the first-person Pages module passed syntax validation, the generated destination declaration matched the exact source/run, the provider response taxonomy tests passed, and the 1.0.0 package audit plus clean-consumer compilation succeeded.
- [x] Refresh the StoryBuilder handoff with exact-head source/run/artifact evidence; [issue #26 comment #7719138773](https://github.com/TrentBest/StoryBuilder/issues/26#issuecomment-7719138773). StoryBuilder's own destination-register refresh remains outstanding.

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
