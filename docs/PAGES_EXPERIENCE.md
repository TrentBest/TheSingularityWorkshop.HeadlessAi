# Signal Laboratory — Pages Experience

## Purpose

The HeadlessAi Pages surface introduces the repository as a **headless endpoint gateway / Signal Laboratory**. Its distinctive instrument is the bounded signal path:

**Host intent → Profile → Protocol adapter → Configured endpoint → Response data → Host review**

The page follows StoryBuilder's shared visitor grammar: Arrival / identity, Status / trust, Demonstration, Use cases, Connections, and Departure. StoryBuilder owns the shared grammar and destination registry; HeadlessAi owns this repository's technical claims, fixtures, and implementation.

The first arrival is a **silent five-beat cinematic** (20 seconds at its default pacing): Arrival → Purpose → Composition → Proof → Handoff. Visitors can advance, choose **Skip / Explore now**, or replay the opening after entering the instrument. The sequence is keyboard-operable, starts no audio, respects reduced-motion preferences by disabling timed progression, and keeps the technical instrument directly accessible. It is an authored introduction, not a live provider trace.

## What the browser instrument demonstrates

The Protocol Lens switches among three deterministic request-body fixtures that mirror the current built-in adapter request shapes:

| Adapter | Request shape represented | Authentication boundary |
|---|---|---|
| `OpenAiResponsesAdapter` | `model` + `input` | Host request-time `Authorization` header provider |
| `GeminiGenerateContentAdapter` | `contents[].parts[].text` | Host request-time `x-goog-api-key` header provider |
| `AnthropicMessagesAdapter` | `model`, `max_tokens`, and `messages[]` | Host-provided `x-api-key` and `anthropic-version` headers |

The fixture values are placeholders. The page makes no network request, does not load or execute the .NET assembly, does not access credentials, and does not contact a provider. Its purpose is to make the protocol differences and ownership boundaries inspectable in a browser. It is not a complete provider simulator or a live integration test.

The adapter source and full limitations remain authoritative:
- [Provider adapter guide](provider-adapters.md)
- [OpenAI Responses adapter](../src/TheSingularityWorkshop.HeadlessAi/OpenAiResponsesAdapter.cs)
- [Gemini generateContent adapter](../src/TheSingularityWorkshop.HeadlessAi/GeminiGenerateContentAdapter.cs)
- [Anthropic Messages adapter](../src/TheSingularityWorkshop.HeadlessAi/AnthropicMessagesAdapter.cs)

## World-space direction (planned; not yet implemented)

The target 3D presentation is a GUI-owned semantic protocol console placed on an in-world instrument surface—not a second HeadlessAi scene engine. GUI's `development` branch now contains the immutable `GuiWorldSurface` Core descriptor, which identifies a semantic content root and a coordinate-qualified placement (position, orientation, extents). It does **not** create a mesh, attach a scene node, render a surface, hit-test, or make it interactive.

The intended composition follows the Workshop boundaries:

- **Visualize** owns scene geometry and spatial hierarchy.
- **GUI.Core** owns the semantic tree and world-surface placement descriptor.
- **Renderer** owns rendering and representation policy.
- **FSM_UserIO** adapts physical keyboard, mouse, controller, gaze, or voice observations.
- **The host** owns observer/viewport resolution, spatial hit testing, stable target resolution, focus/cancellation, authorization, routing, lifecycle, and domain mutation.
- **HeadlessAi** supplies bounded provider/protocol exchange and attributed response data; model output and operation proposals remain untrusted.

The first meaningful vertical slice should be one scene-anchored console, one semantic GUI tree, one observer, and one host-owned FSM_UserIO interaction path. A visitor approaches, selects a protocol/evidence control, sees a semantic acknowledgement, and can leave without losing focus or input state. Until that host/renderer integration exists, the current Pages experience remains a 2D browser review instrument with offline fixtures; it is **not** a deployed 3D experience.

## Trust and authority

The experience makes the boundary explicit:

- HeadlessAi owns protocol mapping, bounded HTTP invocation, response extraction, normalized results, and untrusted operation proposals.
- The host owns task intent, credentials, transport policy, durable conversation/workflow state, evidence authentication and acceptance, authorization, budgets, human review, and consequential actions.
- Provider responses and model-generated proposals are untrusted data. They never grant permission or execute themselves.

See the [Security Model](security.md), [Architecture Boundaries](architecture-boundaries.md), and [Agent Turns and Resumability](agent-turns-and-resumability.md).

## Evidence display

Verified checkpoint at this document update: source commit `a84a9f0c0a8a8816029a6abeaca36bbec99b44a1` passed exact-head [run #963](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/48237121374), including source build, tests/coverage, published-dependency package verification, archive audit, clean-consumer build, and Pages artifact validation. The downloaded artifact was inspected: its visible proof strip matches this SHA, run #963, and the workflow URL. Pages deployment was skipped and the package was not published. This is a dated verification checkpoint, not a live branch-head pointer; consult [PR #13](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/pull/13) for the current head and require a matching exact-head run for any later commit.

The uploaded package and Pages outputs are review artifacts only. The Pages deploy job was skipped, so this is not a public deployment claim. The artifact's visitor-facing disclosures continue to state that the browser makes no live provider calls and does not execute the .NET assembly.

The latest observed Sith Policy check [run #366](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/48237120802) failed because four branches remain; the policy expects only `master` and `development`. The two additional branches are associated with open draft PRs #13 and #16. Branch disposition remains owner-controlled; no branch was deleted.

## Accessibility and presentation

- Native buttons provide keyboard-operable protocol selection and expose the selected state with `aria-pressed`.
- The fixture output is announced through a polite live region.
- The signal animation is decorative and respects `prefers-reduced-motion`.
- The page does not require audio, credentials, or a live provider connection to understand the demonstration.
- The five-beat opening can be skipped or replayed; reduced-motion visitors advance it manually or skip directly to the instrument.

## Build and deployment governance

The development workflow checks out the exact validated candidate, stamps the visible proof strip with that candidate SHA and workflow run identity, then validates the page's required identity, evidence, trust-boundary markers, three adapter fixtures, and inline JavaScript syntax. It assembles a reviewable Pages artifact for validated push/PR candidates; stale or unstamped proof markers fail validation.

**Deployment is manual only.** The reusable Pages deployment job runs only for a `workflow_dispatch` against `development` with the explicit boolean input `deploy_pages=true`. When deployment is requested, the workflow also requires `candidate_sha` to equal the exact `github.sha` selected for that dispatch, so the verified candidate and Pages artifact cannot silently refer to different commits. Ordinary pushes and pull requests do not deploy.

No deployment is implied by this document or by a successful Pages artifact build.
