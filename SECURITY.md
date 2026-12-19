<!-- The Singularity Workshop moniker -->
<p align="center">
  <a href="https://github.com/TrentBest">
    <img src="https://raw.githubusercontent.com/TrentBest/TheSingularityWorkshop.Visualize/development/docs/assets/moniker.svg" alt="The Singularity Workshop — animated workshop moniker" width="720" />
  </a>
</p>

# Security policy

Report exploitable vulnerabilities privately through the contact method on the repository owner's GitHub profile rather than in public issues.

Include affected commit/version, environment, reproduction steps, impact, and mitigation if known. Do not include credentials, private prompts, or personal data.

HeadlessAi is early development; do not assume it is production-hardened for untrusted endpoint configuration or privileged agent workflows.

## Endpoint and transport trust

HeadlessAi validates endpoint URI shape, requires HTTPS unless the host explicitly opts into HTTP, rejects URI user-info and common credential-bearing query parameter names, and bounds request/response data. These checks do **not** establish that a destination is trusted. The host must apply an endpoint allowlist and appropriate network-egress controls; do not accept arbitrary model- or user-selected URLs as trusted provider endpoints.

The host supplies the `HttpClient`, so HeadlessAi does not control its redirect policy. For requests carrying credentials in headers (including custom API-key headers from an `IHeadlessAiRequestHeaderProvider`), configure the transport to reject automatic redirects unless the host has an explicit, tested redirect policy:

```csharp
var handler = new SocketsHttpHandler
{
    AllowAutoRedirect = false
};

var httpClient = new HttpClient(handler);
// The host owns and disposes both the client and handler.
```

If redirects are required, inspect each `Location` and validate its scheme, host, port, and destination policy before issuing another request. Resolve credentials only for an approved destination. Do not assume that a transport strips every custom credential header when following a cross-origin redirect.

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
