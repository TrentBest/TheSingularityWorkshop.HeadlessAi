<!-- The Singularity Workshop moniker -->
<p align="center">
  <a href="https://github.com/TrentBest">
    <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop — animated workshop moniker" width="720" />
  </a>
</p>

![The Singularity Workshop animated moniker](https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Renderer/development/docs/assets/moniker.svg)

# HeadlessAi documentation

The canonical reader map is the repository-root [Documentation Index](../DOCUMENTATION_INDEX.md). The README follows the Workshop's shared front-door sequence; this folder holds focused guides that teach one topic at a time.

## Learn the domain

- [What is HeadlessAi?](WHAT_IS_HEADLESSAI.md) — accessible mental model.
- [Problem Domain](problem-domain.md) — vocabulary, lifecycle, scope, and non-goals.
- [Theory](THEORY.md) — rationale, assumptions, and invariants.
- [Architecture and Theory](architecture-and-theory.md) — the implementation model.
- [Architecture Boundaries](architecture-boundaries.md) — responsibility and dependency direction.

## Use and integrate

- [Usage](usage.md) — constructor and fluent configuration, profiles, templates, agents, and custom adapters.
- [Fluent Configuration](fluent-configuration-design.md) — the additive `HeadlessAi.Configure(...)` facade and its ownership boundaries.
- [Provider Adapters](provider-adapters.md) — built-in endpoint schemas and limitations.
- [Provider Failure Contract](provider-failure-contract.md) — normalized behavior for incomplete, malformed, refused, and non-text provider responses.
- [Use Cases](use-cases.md) — scenarios and fit boundaries.
- [Ecosystem Integration](ecosystem-integration.md) — concrete ways HeadlessAi may fit AnyApp, semantic packages, state workflows, MicroBundles, Experiences, WebApp, Ontology, Renderer, and other Workshop domains. Implemented behavior is distinguished from future opportunities.
- [Security](security.md) — credentials, trust, and bounded responses.

## Measure and develop

- [Performance](performance.md) — current performance posture.
- [Benchmark Methodology](benchmark-methodology.md) — local benchmark scope and reporting rules.
- [Measurement Plan](measurement-plan.md) — evaluate ProtocolAi + GrammarAi without assuming the outcome.
- [Roadmap](roadmap.md) — staged work.
- [Repository Map](repository-map.md) — where implementation and tests live.
- [Continuation Brief](CONTINUATION_BRIEF.md) — current status and next engineering tasks.\n- [Exact-head verification checkpoint — 2026-12-17](VERIFICATION_CHECKPOINT_2026-12-17.md) — verified FakeEndpoint, package, Pages artifact, branch, and StoryBuilder evidence state.

## Visual architecture

Browse the [Gallery](GALLERY.md) for the visual tour and explicit distinctions between explanatory artwork and executable evidence.

![HeadlessAi architecture and trust boundaries](assets/headless-ai-architecture.svg)

The host owns intent, permissions, memory, validation, and consequential actions. HeadlessAi owns endpoint invocation and protocol adapters. Provider endpoints retain their own schemas and access policies.

---

<p align="center"><em>The Singularity Workshop — Tools for the curious, the bold, and the systemically inclined.</em><br><strong>Because state shouldn't be a mess.</strong></p>

---

<p align="center">
  <a href="https://github.com/TrentBest/TheSingularityWorkshop" aria-label="The Singularity Workshop living avatar">
    <img src="https://raw.githubusercontent.com/TrentBest/WebPage/development/TheSingularityWorkshop/wwwroot/Images/TheSingularityWorkshopLivingAvatar.svg" alt="The Singularity Workshop living avatar — a digital vortex converging on its central eye" width="112" />
  </a><br />
  <strong>The Singularity Workshop</strong><br />
  <em>If a picture is worth a thousand words, what is a living picture worth?</em><br />
  <a href="https://github.com/TrentBest">GitHub</a> · <a href="https://www.patreon.com/TheSingularityWorkshop">Support the Workshop</a>
</p>

---

<p align="center">
  <a href="https://github.com/TrentBest">
    <img src="https://github.com/TrentBest.png?size=200" alt="The Singularity Workshop on GitHub" width="200">
  </a>
</p>

<p align="center">
  <a href="https://github.com/TrentBest">GitHub</a> ·
  <a href="https://coderlegion.com/">Coder Legion</a> ·
  <a href="https://www.patreon.com/c/TheSingularityWorkshop">Patreon</a> ·
  <a href="https://www.paypal.com/donate/?hosted_button_id=3Z7263LCQMV9J">PayPal</a>
  <br>
  <a href="https://github.com/TrentBest/FSM_API">FSM_API</a> ·
  <a href="https://github.com/TrentBest/TheSingularityWorkshop.FSM_Serialization">FSM_Serialization</a> ·
  <a href="https://github.com/TrentBest/WebPage">WebPage</a>
</p>

<p align="center"><em>The Singularity Workshop — Tools for the curious, the bold, and the systemically inclined.</em><br><strong>Because state shouldn't be a mess.</strong><br><em>And because static boundaries are invitations to cause trouble.</em></p>
