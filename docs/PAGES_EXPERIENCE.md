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

At the last verified Signal Laboratory checkpoint, source commit `0d52e9115d4842401e4bc64cf521a69c1ff8eae8` passed exact-head push [run #879](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/47955355233) and PR [run #880](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/47955364679). Both passed source build/tests/coverage, non-publishing package archive and clean-consumer verification, and Pages artifact validation. Each uploaded a 7,716-byte `github-pages` artifact and a 197,501-byte review-only `headlessai-verified-nupkg` artifact. The run #879 Pages artifact was downloaded and inspected: it contains the Signal Laboratory entry point, three adapter selectors, proof strip, not-deployed disclosure, no-live-provider-call disclosure, and host-authority boundary.

A subsequent contract-hardening follow-up rejects full Git refs and remote-tracking aliases in the isolated-branch field, with regression tests. Those new commits are not covered by runs #879/#880; the current PR head must pass fresh exact-head validation before it is treated as verified. The earlier artifact remains review evidence only. Pages deployment was skipped; a public route still requires owner authorization and independent observation.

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
