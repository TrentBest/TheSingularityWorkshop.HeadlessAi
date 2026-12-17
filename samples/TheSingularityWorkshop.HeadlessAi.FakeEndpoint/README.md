# Offline fake-provider example

Run this deterministic example with .NET 10:

```bash
dotnet run --project samples/TheSingularityWorkshop.HeadlessAi.FakeEndpoint
```

The sample injects an in-memory `HttpMessageHandler` into `HttpClient`. It demonstrates a completed OpenAI Responses-shaped payload and a synthetic HTTP 429 with typed `Retry-After` metadata. It makes no network calls, requires no API key, and verifies by visible request count that HeadlessAi performs exactly one attempt. Retry policy remains with the host.

This is a transport/adapter teaching fixture, not a live-provider compatibility test or an authentication example.
