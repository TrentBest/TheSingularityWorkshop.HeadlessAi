<!-- The Singularity Workshop moniker -->
<p align="center"><a href="https://github.com/TrentBest"><img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop — animated workshop moniker" width="720" /></a></p>

# HeadlessAiProviderResponseException — UML

The JSON adapter converts provider parse/shape failures into one stable, provider-neutral exception. It does not retain the raw response body.

\`\`\`mermaid
classDiagram
    class IHeadlessAiAdapter {
        <<interface>>
        +ReadResponseAsync(response, cancellationToken) ValueTask~HeadlessAiOutput~
    }
    class JsonHeadlessAiAdapter {
        +ReadResponseAsync(response, cancellationToken) ValueTask~HeadlessAiOutput~
    }
    class HeadlessAiProviderResponseException {
        +MalformedJsonErrorCode$
        +InvalidResponseErrorCode$
        +ErrorCode string
    }
    IHeadlessAiAdapter <|.. JsonHeadlessAiAdapter
    JsonHeadlessAiAdapter ..> HeadlessAiProviderResponseException : throws on JSON parse/shape failure
\`\`\`

The host catches the exception and decides whether to stop, report, or request human review. The type carries no authority and no provider body.

---

<!-- THE SINGULARITY WORKSHOP FOOTER -->
<p align="center"><img src="https://raw.githubusercontent.com/TrentBest/FSM_API/master/Documentation/Branding/TheSingularityWorkshop.png" alt="The Singularity Workshop avatar" width="200" /></p>