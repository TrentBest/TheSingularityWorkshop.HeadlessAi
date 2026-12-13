<!-- The Singularity Workshop moniker -->
<p align="center">
  <a href="https://github.com/TrentBest">
    <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop — animated workshop moniker" width="720" />
  </a>
</p>

# CiAi integration boundary

CiAi is the authority overseeing the Workshop Autonomous Development Pipeline (ADP). HeadlessAi is the bounded provider-invocation capability used by an authenticated host when an assigned development turn needs an LLM. These are complementary responsibilities, not competing abstractions.

## Responsibility split

| Capability | Owner | Boundary |
|---|---|---|
| ADP admission, assignment, pipeline policy and required evidence | CiAi | Governs which repository task may run and what evidence is required. |
| Provider-neutral endpoint configuration and protocol mapping | HeadlessAi | Sends one bounded HTTP invocation and returns normalized untrusted content. |
| Generic versioned command proposal and codec | CommandAi | Owns the shared representation; HeadlessAi must not duplicate it. |
| Vocabulary identity and grammar validation | ProtocolAi / GrammarAi | Carry and validate meaning/structure; neither grants authority. |
| Workflow lifecycle, scheduling, retries, task state and repository operations | Authenticated host / FSM_Execution | Owns durable state and execution; HeadlessAi does not become an orchestrator. |
| Provider run/job/artifact facts and exact candidate verdict | CI provider + CiAi | The provider supplies facts; CiAi independently evaluates its evidence policy. |
| Approval and consequential action | Authenticated host / human policy | A model response or green CI result is not permission. |

## Current implementation truth

Canonical HeadlessAi `development` currently provides endpoint profiles, reusable templates, host-injected HTTP transport, request-time header providers, raw-text/delegate/JSON adapters, and direct OpenAI Responses, Gemini generateContent, and Anthropic Messages adapters. It bounds requests/responses, supports cancellation and configured timeouts, and extracts normalized content and supported usage metadata.

The canonical implementation does **not yet** provide a durable conversation store, autonomous multi-turn loop, retry engine, repository operation executor, CI verdict, or host authorization. The resumable agent-turn contracts and evidence-bound exchange proposed in [PR #13](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/pull/13) remain a separate review candidate; they are not part of canonical `development` until selectively reconciled, merged with authorization, and verified at the resulting exact head.

CiAi's current direction describes HeadlessAi as the owner of bounded resumable LLM/repair turns, CommandAi as the owner of the generic proposal model, and the authenticated host/FSM_Execution as the execution authority. This repository must implement only its assigned provider-turn boundary and consume shared proposal contracts rather than cloning them.

## Request and response boundary

1. CiAi and the authenticated host establish the task, repository, candidate lineage, limits, and required evidence.
2. The host independently observes and accepts provider CI facts; HeadlessAi must not authenticate a CI verdict merely because a report object is well-formed.
3. The host creates a bounded prompt/request and supplies credentials through its own secret boundary.
4. HeadlessAi performs the configured provider invocation and returns normalized content and transport/provider metadata.
5. The host validates model output against CommandAi's proposal contract, ProtocolAi/GrammarAi constraints where applicable, and the current permission policy.
6. CiAi evaluates fresh evidence for the exact candidate commit; only the authenticated host may authorize and execute an operation.
7. FSM_Execution owns lifecycle and reports the outcome. A later model turn must be a new, bounded, provenance-linked invocation, not a hidden loop inside HeadlessAi.

## Offline transport proof

The existing test suite uses deterministic fake HTTP handlers to verify request construction, provider-specific response extraction, bounds, timeout/cancellation behavior, and failure handling without credentials or live provider access. These tests prove the local transport contract; they do not prove live-provider interoperability or a working ADP repair loop.

## Integration acceptance sequence

- Reconcile PR #13's envelope, immutable request snapshot, one-shot executor, result attribution, and evidence-reference contracts in small slices.
- Remove or replace any duplicate operation-proposal abstraction with CommandAi's public generic proposal contract; do not add a sibling dependency without verifying its published/development-source contract and package cascade.
- Keep CI report acceptance and artifact attestation in CiAi/host code. HeadlessAi may carry opaque accepted context only after the host has independently accepted it.
- Add deterministic tests for identical canonical request fingerprints across providers, expiry, bounds, malformed responses, timeout/cancellation, and provenance mismatch.
- Demonstrate the end-to-end red → repair proposal → host authorization → isolated candidate → fresh exact-SHA CI verdict loop in CiAi before claiming ADP operational readiness.

Track the coordinated path in [CiAi CODE RED acceptance criteria](https://github.com/TrentBest/TheSingularityWorkshop.CiAi/issues/27), [AgentDevelop product path](https://github.com/TrentBest/TheSingularityWorkshop.CiAi/issues/26), [provenance-bound diagnostics](https://github.com/TrentBest/TheSingularityWorkshop.CiAi/issues/34), and [CommandAi proposal composition](https://github.com/TrentBest/TheSingularityWorkshop.CiAi/issues/37).

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>
