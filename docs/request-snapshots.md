<!-- The Singularity Workshop moniker -->
<p align="center">
  <a href="https://github.com/TrentBest">
    <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop — animated workshop moniker" width="720" />
  </a>
</p>

# Canonical request snapshots

`HeadlessAiRequestSnapshot` captures one already-bounded `HeadlessAiInput` as a stable provider-neutral representation. It provides a deterministic identity that can be carried across provider comparisons without making each adapter invent its own request identity.

## Contract

- Schema: `headlessai.request-snapshot`, representation version `1`.
- Canonical encoding: compact UTF-8 JSON with fixed top-level property order (`schema`, `version`, `content`, `metadata`).
- Metadata properties are written in ordinal key order. Equivalent dictionaries with different insertion order therefore produce identical bytes.
- `Fingerprint` is `sha256:<lowercase hex>` over the exact canonical bytes.
- `GetCanonicalBytes()` returns a defensive copy. The snapshot retains the immutable `HeadlessAiInput` that was supplied at creation.

## Example

```csharp
var input = new HeadlessAiInput(
    "Review the candidate change.",
    new Dictionary<string, string>
    {
        ["role"] = "reviewer",
        ["task"] = "bounded-review"
    });

var snapshot = HeadlessAiRequestSnapshot.Create(input);
Console.WriteLine(snapshot.Fingerprint);
```

## Deliberate limits

The fingerprint identifies only this provider-neutral normalized input representation. It does not include endpoint profiles, provider-specific serialized request bodies, credentials, HTTP headers, transport behavior, or response data. It is not a signature, authentication token, authorization decision, proof of execution, or evidence that two providers received byte-identical HTTP requests.

This is the first narrow building block for a resumable turn contract. A host-authored task envelope, candidate lineage, expiry, one-shot executor, attributed result, and accepted CI context remain separate capabilities under review. HeadlessAi does not acquire durable conversation state, retries, scheduling, idempotency policy, tool execution, or action authority through this type.

## Verification

`HeadlessAiRequestSnapshotTests` cover metadata-order determinism, content/metadata sensitivity, explicit schema/version, defensive byte copies, immutable input retention, and null rejection. The latest exact-head Build/Test/Coverage/Pack run [#49223459547](https://github.com/TrentBest/TheSingularityWorkshop.HeadlessAi/actions/runs/49223459547) passed on source SHA `38a2a2587dc0707e6fcde630fdc4d78d482faad2`, including the canonical JSON golden-vector test and the Pages snapshot-relay proof validation.

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>
