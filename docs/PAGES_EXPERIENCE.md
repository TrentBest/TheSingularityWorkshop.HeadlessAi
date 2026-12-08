# Signal Laboratory — Pages Experience

## Purpose

The HeadlessAi Pages surface introduces the repository as a **headless endpoint gateway / Signal Laboratory**. Its distinctive instrument is the bounded signal path:

**Host intent → Profile → Protocol adapter → Configured endpoint → Response data → Host review**

The page follows StoryBuilder's shared visitor grammar: Arrival / identity, Status / trust, Demonstration, Use cases, Connections, and Departure. StoryBuilder owns the shared grammar and destination registry; HeadlessAi owns this repository's technical claims, fixtures, and implementation.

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

The evidence panel currently points to source/test checkpoint `1d5e3944017464ca04e63c499d2c98dfbd94495f` and [Development Build, Test, and Coverage run #837](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/47951765935). That exact run passed source build/tests/coverage and non-publishing package archive/clean-consumer verification. This is explicitly labelled as a source checkpoint, not as proof that the Pages artifact itself was deployed or that a live provider call occurred.

The current Signal Laboratory candidate `bbd961f14257972815313f826a9329e3734e1221` passed exact-head source/package and Pages artifact validation in [push run #867](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/47954277294) and [PR run #868](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/47954285629). Each run uploaded a 7,716-byte `github-pages` artifact and a 197,222-byte review-only `headlessai-verified-nupkg` artifact. The Pages deploy job was skipped in both runs. Artifact creation is not deployment; a public route still requires owner authorization and independent observation.

## Accessibility and presentation

- Native buttons provide keyboard-operable protocol selection and expose the selected state with `aria-pressed`.
- The fixture output is announced through a polite live region.
- The signal animation is decorative and respects `prefers-reduced-motion`.
- The page does not require audio, credentials, or a live provider connection to understand the demonstration.

## Build and deployment governance

The development workflow validates the page's required identity, evidence, trust-boundary markers, three adapter fixtures, and inline JavaScript syntax. It can assemble a reviewable Pages artifact for validated push/PR candidates.

**Deployment is manual only.** The reusable Pages deployment job runs only for a `workflow_dispatch` against `development` with the explicit boolean input `deploy_pages=true`. When deployment is requested, the workflow also requires `candidate_sha` to equal the exact `github.sha` selected for that dispatch, so the verified candidate and Pages artifact cannot silently refer to different commits. Ordinary pushes and pull requests do not deploy.

No deployment is implied by this document or by a successful Pages artifact build.
