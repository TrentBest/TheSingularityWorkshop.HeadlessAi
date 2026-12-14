<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop — animated workshop moniker" width="720" /></a></p>

# HeadlessAiProviderResponseException

\`HeadlessAiProviderResponseException\` is the stable public classification for a successful-HTTP JSON provider response that HeadlessAi cannot parse or normalize. It deliberately exposes a small error code instead of retaining the raw response body, which may contain credentials or other sensitive content.

## Public contract

| Member | Contract |
|---|---|
| \`MalformedJsonErrorCode\` | \`malformed_provider_json\` — the response body is not valid JSON, including an empty body |
| \`InvalidResponseErrorCode\` | \`invalid_provider_response\` — valid JSON violates the adapter's supported response shape or completion contract |
| \`ErrorCode\` | Gets the stable provider-neutral classification |
| Constructor | Internal; consumers catch the exception but do not construct adapter failures |

The built-in \`JsonHeadlessAiAdapter\` wraps \`JsonException\` as \`malformed_provider_json\` and adapter \`InvalidDataException\` as \`invalid_provider_response\`. The raw body and parser exception are not retained by this public exception.

## Failure boundaries

- Non-success HTTP status: \`HeadlessAiHttpException\` with a bounded response excerpt; the excerpt may contain sensitive text and must be redacted before persistence.
- Malformed successful-HTTP JSON: \`HeadlessAiProviderResponseException\` / \`malformed_provider_json\`.
- Valid JSON that is unsupported, incomplete, a refusal, or a tool/action outcome: \`HeadlessAiProviderResponseException\` / \`invalid_provider_response\`.
- Configured timeout: \`TimeoutException\`.
- Caller cancellation: the caller's \`OperationCanceledException\` is preserved.
- Oversized response: \`InvalidDataException\` from the bounded transport path.

## Host handling

Catch the typed exception at the host boundary and branch on its stable code. Do not retry billable POST requests automatically, do not log provider bodies, and do not interpret either code as a model answer.

\`\`\`csharp
try
{
    var output = await agent.SendAsync(input, cancellationToken);
}
catch (HeadlessAiProviderResponseException exception)
{
    switch (exception.ErrorCode)
    {
        case HeadlessAiProviderResponseException.MalformedJsonErrorCode:
            // Record a safe parse-failure category; no provider body is available.
            break;
        case HeadlessAiProviderResponseException.InvalidResponseErrorCode:
            // Stop or request host-side review; never promote partial/tool output.
            break;
    }
}
\`\`\`

See [Provider Failure Contract](../provider-failure-contract.md), [Security Model](../security.md), and [HeadlessAiAgent](HeadlessAiAgent.md).

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>