<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop animated moniker" width="720" /></a></p>

# HeadlessAiRequestSnapshot

## Purpose

An immutable, provider-neutral snapshot of one already-bounded `HeadlessAiInput`, with deterministic canonical bytes and a SHA-256 fingerprint.

## Declaration and ownership

- **Declaration:** public sealed class with a controlled factory.
- **Source:** [HeadlessAiRequestSnapshot.cs](../../src/TheSingularityWorkshop.HeadlessAi/HeadlessAiRequestSnapshot.cs).
- **Related types:** [HeadlessAiInput](HeadlessAiInput.md), [IHeadlessAiAdapter](IHeadlessAiAdapter.md), [HeadlessAiAgent](HeadlessAiAgent.md).
- **Responsibilities:** fixes schema/version identity, serializes normalized content and metadata into canonical UTF-8 JSON, orders metadata keys ordinally, and fingerprints those exact bytes.
- **Non-goals:** endpoint selection, provider-wire identity, credentials, execution receipt, authentication, authorization, lifecycle, retries, or durable conversation state.

## Public contract

- `CurrentSchema`: `headlessai.request-snapshot`.
- `CurrentVersion`: `1`.
- `Create(HeadlessAiInput)`: rejects null and constructs the canonical snapshot.
- `Input`: retains the immutable normalized input.
- `Fingerprint`: `sha256:` plus lowercase hexadecimal SHA-256 of the canonical UTF-8 bytes.
- `GetCanonicalBytes()`: returns a defensive copy; callers cannot mutate the stored canonical representation.

The canonical JSON property order is `schema`, `version`, `content`, `metadata`. Metadata entries are sorted by ordinal key. This makes insertion order irrelevant while preserving exact content and metadata values.

## Authority and trust boundary

The digest identifies the exact provider-neutral input snapshot only. It does not authenticate the caller, prove that a provider invocation occurred, attest to provider receipt, or establish that two provider-specific HTTP bodies are byte-identical. Endpoint profiles, headers, credentials, provider payloads, and responses are intentionally excluded.

## Verification

Six deterministic tests cover metadata-order determinism, content/metadata sensitivity, schema/version encoding, defensive byte copies, immutable input retention, and null rejection. Exact-head [Build/Test/Coverage/Pack run #1063](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49179910557) passed on implementation SHA `d06c1ca0a74e3c5a499f0de82d17e890ec274d13`.

## Related pages

- [Canonical request snapshots](../request-snapshots.md)
- [Architecture boundaries](../architecture-boundaries.md)
- [Problem domain](../problem-domain.md)
- [Companion UML and use cases](../UML/HeadlessAiRequestSnapshotUML.md)

---
<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>
