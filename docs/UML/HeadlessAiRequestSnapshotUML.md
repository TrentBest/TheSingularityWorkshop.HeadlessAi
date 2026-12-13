<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# HeadlessAiRequestSnapshot — UML neighborhood and use cases

> **Target:** public sealed class `HeadlessAiRequestSnapshot`. This static relationship map is authored from current source; it is not a runtime trace or generated repository-wide inventory.

## Neighborhood

```mermaid
flowchart TD
  H[Host] --> I[HeadlessAiInput]
  I --> S[HeadlessAiRequestSnapshot.Create]
  S --> J[Canonical UTF-8 JSON]
  J --> F[SHA-256 fingerprint]
  S --> A[Provider adapter]
  A -.-> W[Provider-specific HTTP payload]
  S -.-> X[No endpoint, credentials, or execution authority]
```

## Source-backed relationships

- **Target source:** [src/TheSingularityWorkshop.HeadlessAi/HeadlessAiRequestSnapshot.cs](../../src/TheSingularityWorkshop.HeadlessAi/HeadlessAiRequestSnapshot.cs).
- **Input source:** [src/TheSingularityWorkshop.HeadlessAi/HeadlessAiInput.cs](../../src/TheSingularityWorkshop.HeadlessAi/HeadlessAiInput.cs).
- **Related types:** HeadlessAiInput; IHeadlessAiAdapter; HeadlessAiAgent.
- **Evidence:** [HeadlessAiRequestSnapshotTests.cs](../../tests/TheSingularityWorkshop.HeadlessAi.Tests/HeadlessAiRequestSnapshotTests.cs).
- **Scope limitation:** the fingerprint binds canonical provider-neutral input bytes. It is not a provider request digest, authentication proof, execution receipt, or authority token.

## Use case — stable input identity across provider comparison

- **Actor:** host application.
- **Goal:** prepare one normalized input representation that can be shared by separate provider invocations and correlated by exact content identity.
- **Trigger:** the host creates a bounded `HeadlessAiInput` and calls `HeadlessAiRequestSnapshot.Create`.
- **Preconditions:** input content and metadata satisfy `HeadlessAiInput` bounds.
- **Outcome:** a stable schema/versioned JSON representation and SHA-256 fingerprint are available; returned byte arrays are defensive copies.
- **Alternative/failure:** null input is rejected; changes to content or metadata produce a different fingerprint; metadata insertion order alone does not.
- **Authority boundary:** the host still owns provider selection, transport, task lifecycle, retries, authorization, and interpretation of returned content.
- **Evidence/status:** exact-head [run #1063](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49179910557) passed for implementation SHA `d06c1ca0a74e3c5a499f0de82d17e890ec274d13`.

## Related pages

- [Type guide](../types/HeadlessAiRequestSnapshot.md)
- [Canonical request snapshots](../request-snapshots.md)
- [Architecture boundaries](../architecture-boundaries.md)

---
<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>
