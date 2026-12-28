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

**Production renderer policy:** Three.js is rejected for this experience. Renderer, Visualize, and GUI are the Workshop-owned production stack; a competing browser renderer is not an acceptable shortcut or fallback. The current `docs/site/index.html` is still the old Three.js concept and therefore is not an acceptable production Pages artifact. The Pages workflow now fails closed when that renderer is detected, so no subsequent development push can republish it. Replace the scene with the shared Renderer → Visualize v1 WebGPU runtime and GUI before restoring Pages publication. Do not call the replacement Workshop-native until the actual browser path and HeadlessAi consumer proof pass.

## Workshop-native migration target

A shared Workshop-owned browser manifestation path already exists in Visualize `development`. HeadlessAi must consume these shared components rather than implement or vendor a second renderer:

- `RendererFrameAdapter` maps the existing Renderer `RenderFrame` into Visualize without changing Renderer-selected commands or representation decisions.
- `RendererFrameSubmissionExporter` and `VisualizerFrameSubmissionExporter` resolve host-provided logical resources and serialize the established immutable `visualize.browser-submission.v1` envelope.
- The existing v1 envelope carries source identity/revision/token, optional coordinate-frame and spatial-unit provenance, optional observer identity/revision, view matrices, stable entity/part IDs, ordered commands, and geometry/material/instance resource snapshots. Coordinate-frame and unit values must appear together; observer provenance requires source provenance. No v2 envelope or sidecar is needed for these fields.
- `createVisualizerBrowserFrameHost` validates immutable submissions and serializes ordered delivery to the Visualize backend.
- `createVisualizerBrowserRuntime` owns WebGPU adapter/device/context setup, device-pixel canvas sizing, resize observation, device-loss recovery, and teardown. Its observer API validates and freezes host samples; it does not acquire a camera, select Renderer frames, or own gameplay/input policy.

The intended producer sequence is already defined by the shared contracts: the host acquires an observer sample; the host supplies that exact sample and the accepted source snapshot to Renderer; Renderer evaluates the source/observer pair and produces the selected frame; the existing adapter/exporter preserves source, observer, coordinate-frame, and spatial-unit provenance; the host submits the immutable v1 envelope through the reusable Visualize runtime. A view-matrix change alone is not a substitute for a fresh Renderer evaluation.

Visualize also has an Experience-owned scene-snapshot route and C# contract tests proving scene identity, entity/part identity, resources, and provenance can reach the same v1 browser envelope. The standalone Visualize HTML page is still a one-frame file runner; the reusable runtime itself accepts successive submissions. These are distinct facts.

## HeadlessAi integration status and remaining work

HeadlessAi has **not** yet been migrated to the Workshop-native path. Its next implementation is a HeadlessAi-owned semantic scene producer for the Signal Laboratory, using existing Renderer scene/frame contracts and the shared Visualize resource/export contracts. It must preserve stable relay/provider/authority exhibit identities and resource revisions, and it must export a frame selected for the exact host observer revision before submitting it to the existing browser runtime.

The remaining proof is consumer-specific: HeadlessAi scene content and resolved resources; a host-owned observer-to-Renderer evaluation loop; repeated source/observer-coherent v1 submissions; and a browser-rendered pixel proof of the HeadlessAi scene. The current Pages module does not do this. The current Visualize browser runtime does not supply FPS locomotion, collision, spatial hit testing, input routing, accessibility policy, or domain command authority. Physics owns physical behavior; the experience host owns those interaction and lifecycle responsibilities. Do not claim those integrations exist until HeadlessAi's own consumer proof demonstrates them.

The migration must remove Three.js from the production Pages artifact rather than rename or wrap it. Do not call the experience Workshop-native until its actual execution path uses the shared Renderer → Visualize v1 → Visualize WebGPU runtime and the HeadlessAi consumer proof passes.

## Truth and evidence

The current Pages experience remains a local teaching fixture: it makes no live provider call, requests no credentials, and does not load or execute the .NET assembly. Provider projections are not traces of real API traffic. The current scene is authored directly in the Pages browser module and does not claim Renderer or Visualize runtime integration.

The generated build.json identifies the exact repository, source ref/SHA, workflow, run, attempt, and run URL. The generated experience.json implements the StoryBuilder destination declaration with exact sourceRevision, ownership, beats, proof classifications, interaction mode, controls, accessibility, audio, and handoffs. Build/test, artifact assembly, deployment authorization, public-route observation, and browser/device acceptance remain distinct states.

The shared return handoff is StoryBuilder's workshop-front-door destination. canonicalRoute remains unset until deployment is separately authorized and independently observed.

## Development deployment cadence

Every push to `development` now runs the full verification and Pages packaging gates; only after both succeed does the workflow invoke the pinned CiAi Pages deployment workflow. Pull requests and `master` do not deploy. Manual workflow dispatch can still request deployment explicitly. NuGet publication remains disabled independently of Pages deployment.

A successful deployment makes the current browser teaching instrument visible, but does not certify it as production rendering. Visualize's v1 WebGPU provider and reusable browser runtime are concrete migration infrastructure, not a completed HeadlessAi integration. StoryBuilder readiness stays partial until HeadlessAi consumes the shared Renderer → Visualize path, the host/Physics/input seams are demonstrated, the provisional Three.js dependency is removed from the production artifact, and browser/device review plus independent public-route observation are complete.

## Verification still required

A green build and syntactically valid module do not establish browser acceptance. Exercise the artifact in a real WebGPU browser, verify relay interactions and gate progression, inspect keyboard/screen-reader behavior, and test touch controls on actual devices. Capture and inspect a browser-rendered pixel artifact for the HeadlessAi-produced scene; do not substitute mocked-device tests, an unrelated Visualize fixture, SVG output, or offscreen-only evidence. Do not claim mobile or public deployment acceptance without those observations.

## References

- [Visualize live-frame host v1 contract](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/blob/development/docs/BROWSER_LIVE_FRAME_HOST_V1.md)
- [Visualize Renderer adapter](https://github.com/TrentBest/TheSingularityWorkshop.Visualize/tree/development/integrations/RendererAdapter)
- [StoryBuilder cinematic and navigation contract](https://github.com/TrentBest/StoryBuilder/blob/development/docs/CINEMATIC_PAGES_EXPERIENCE_CONTRACT.md)
- [StoryBuilder shared Pages issue #26](https://github.com/TrentBest/StoryBuilder/issues/26)
- [HeadlessAi domain completeness](DOMAIN_COMPLETENESS.md)
- [Architecture boundaries](architecture-boundaries.md)

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>
