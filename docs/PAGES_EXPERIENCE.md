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

## Trust and authority

The experience makes the boundary explicit:

- HeadlessAi owns protocol mapping, bounded HTTP invocation, response extraction, normalized results, and untrusted operation proposals.
- The host owns task intent, credentials, transport policy, durable conversation/workflow state, evidence authentication and acceptance, authorization, budgets, human review, and consequential actions.
- Provider responses and model-generated proposals are untrusted data. They never grant permission or execute themselves.

See the [Security Model](security.md), [Architecture Boundaries](architecture-boundaries.md), and [Agent Turns and Resumability](agent-turns-and-resumability.md).

## Evidence display

The current verified candidate is source commit `e807191e04f7667398d1c003a92f37f9656e8220`. Exact-head push [run #923](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/48009830623) and PR [run #924](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/48009834332) both passed. Run #923 includes source build, tests/coverage, non-publishing package verification against the published dependency allowlist, package archive audit, clean-consumer build, and Pages artifact validation. Run #924 independently passed the PR validation path. The preceding implementation checkpoint `b0c14521778aaa4d966d652c40023492b8bde6bc` also passed #917/#918.

The uploaded package and Pages outputs are review artifacts only. The Pages deploy job was skipped, so this is not a public deployment claim. The artifact's visitor-facing disclosures continue to state that the browser makes no live provider calls and does not execute the .NET assembly.

The independent Sith Policy check [run #337](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/47988004218) failed because four branches remain; the policy expects only `master` and `development`. The two additional branches are associated with open draft PRs #13 and #16. Branch disposition remains owner-controlled; no branch was deleted.

## Accessibility and presentation

- Native buttons provide keyboard-operable protocol selection and expose the selected state with `aria-pressed`.
- The fixture output is announced through a polite live region.
- The signal animation is decorative and respects `prefers-reduced-motion`.
- The page does not require audio, credentials, or a live provider connection to understand the demonstration.
- The five-beat opening can be skipped or replayed; reduced-motion visitors advance it manually or skip directly to the instrument.

## Build and deployment governance

The development workflow validates the page's required identity, evidence, trust-boundary markers, three adapter fixtures, and inline JavaScript syntax. It can assemble a reviewable Pages artifact for validated push/PR candidates.

**Deployment is manual only.** The reusable Pages deployment job runs only for a `workflow_dispatch` against `development` with the explicit boolean input `deploy_pages=true`. When deployment is requested, the workflow also requires `candidate_sha` to equal the exact `github.sha` selected for that dispatch, so the verified candidate and Pages artifact cannot silently refer to different commits. Ordinary pushes and pull requests do not deploy.

No deployment is implied by this document or by a successful Pages artifact build.
