<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop — animated workshop moniker" width="720" /></a></p>

# HeadlessAi Signal Laboratory — Pages Experience

**Ownership:** HeadlessAi owns the domain demonstration and technical claims. StoryBuilder owns shared destination identity, narrative continuity, and return navigation.

## Experience identity

The Signal Laboratory is a first-person spatial teaching environment for bounded AI endpoint invocation. It is not a chat application, live provider console, browser agent, or execution service.

Visitors activate four domain-specific relays:
1. **Composition:** Profile → Adapter → Template → Agent over a host-injected HttpClient.
2. **Canonical request identity:** `HeadlessAiRequestSnapshot` captures an already-bounded immutable input as canonical UTF-8 JSON with fixed schema/version, ordinal metadata ordering, and a SHA-256 fingerprint. The fingerprint identifies these provider-neutral bytes; it is not authentication, authorization, provider-wire identity, or proof of execution.
3. **Protocol gallery:** deterministic, explicitly illustrative panels for OpenAI Responses, Gemini generateContent, and Anthropic Messages, including their distinct completion gates.
4. **Host authority:** the host owns intent, endpoint trust, credentials, memory, validation, permissions, budgets, and consequential actions; HeadlessAi owns bounded invocation and protocol adaptation; provider content remains untrusted.

The fifth cinematic beat introduces **content-free observability** as a separate lesson: an optional `IHeadlessAiDiagnostics` observer reports correlation ID, profile/adapter identity, outcome, duration, HTTP status, and stable error code without exposing prompts, responses, endpoints, headers, or credentials. It is not a fifth spatial relay.

The gateway opens after all four relays are activated. The host retains authority and the provider performs inference. Its final rule is **response data is not authority**.

## Cinematic and controls

The silent six-beat opening targets 25 seconds and has immediate Skip / Explore now and Replay controls.
- Desktop: WASD or arrow keys move; mouse looks after visitor activation; left-click or E inspects; Escape pauses; R replays; F1 opens the accessible guide.
- Touch: on-screen directional pad, look buttons, and ACT control.
- Reduced motion: scene animation is held still and cinematic camera transitions become cuts.
- Accessibility: visible captions, keyboard controls, a text equivalent for all relays, and a WebGL fallback guide.
- Audio: intentionally silent; no autoplay or media rights dependency.

The page currently uses a pinned Three.js browser module (0.180.0) from jsDelivr. This is a provisional browser teaching renderer, not an accepted production Workshop rendering integration and not a .NET package dependency. It does not satisfy the Workshop's custom Renderer/Visualize stack requirement. Treat it as a temporary review instrument only; before production Pages acceptance, replace it with a Workshop-owned rendering path and demonstrate the actual Renderer/Visualize integration, with Physics owning physical behavior and GUI/host owning input routing. Do not imply that a link, scene fixture, or browser module establishes those integrations. The fallback screen identifies renderer-load failures.

## Truth and evidence

The Pages experience is a local teaching fixture: it makes no live provider call, requests no credentials, and does not load or execute the .NET assembly. Provider projections are not traces of real API traffic. The scene is authored directly in the Pages browser module and does not claim Renderer or Visualize runtime integration.

The generated build.json identifies the exact repository, source ref/SHA, workflow, run, attempt, and run URL. The generated experience.json implements the StoryBuilder destination declaration with exact sourceRevision, ownership, beats, proof classifications, interaction mode, controls, accessibility, audio, and handoffs. Build/test, artifact assembly, deployment authorization, public-route observation, and browser/device acceptance remain distinct states.

The shared return handoff is StoryBuilder's workshop-front-door destination. canonicalRoute remains unset until deployment is separately authorized and independently observed.

## Development deployment cadence

Every push to `development` now runs the full verification and Pages packaging gates; only after both succeed does the workflow invoke the pinned CiAi Pages deployment workflow. Pull requests and `master` do not deploy. Manual workflow dispatch can still request deployment explicitly. NuGet publication remains disabled independently of Pages deployment.

A successful deployment makes the current browser teaching instrument visible, but does not certify it as production rendering. The provisional Three.js renderer remains temporary until the Workshop Renderer/Visualize path, Physics behavior, and GUI/host input integration replace it. StoryBuilder readiness stays partial until browser/device review and independent observation of the public route.

## Verification still required

A green build and syntactically valid module do not establish browser acceptance. Exercise the artifact in a real WebGL browser, verify relay interactions and gate progression, inspect keyboard/screen-reader behavior, and test touch controls on actual devices. Do not claim mobile or public deployment acceptance without those observations.

## References

- [StoryBuilder cinematic and navigation contract](https://github.com/TrentBest/StoryBuilder/blob/development/docs/CINEMATIC_PAGES_EXPERIENCE_CONTRACT.md)
- [StoryBuilder shared Pages issue #26](https://github.com/TrentBest/StoryBuilder/issues/26)
- [HeadlessAi domain completeness](DOMAIN_COMPLETENESS.md)
- [Architecture boundaries](architecture-boundaries.md)

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>