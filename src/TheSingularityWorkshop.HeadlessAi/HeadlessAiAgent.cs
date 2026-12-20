using System.Buffers;
using System.Diagnostics;
using System.Net;
using System.Text;

namespace TheSingularityWorkshop.HeadlessAi;

/// <summary>A lightweight caller bound to one profile, adapter, and shared HTTP transport.</summary>
public sealed class HeadlessAiAgent
{
    // These headers control HTTP routing/framing or connection behavior and must remain owned by
    // the host's HttpClient/handler rather than endpoint profiles or credential providers.
    private static readonly HashSet<string> TransportControlledHeaders = new(StringComparer.OrdinalIgnoreCase)
    {
        "Connection", "Content-Length", "Expect", "Host", "Keep-Alive",
        "Proxy-Authenticate", "Proxy-Authorization", "Proxy-Connection",
        "TE", "Trailer", "Transfer-Encoding", "Upgrade"
    };

    private readonly HttpClient _httpClient;
    private readonly HeadlessAiProfile _profile;
    private readonly IHeadlessAiAdapter _adapter;
    private readonly IHeadlessAiRequestHeaderProvider? _headerProvider;
    private readonly IHeadlessAiDiagnostics? _diagnostics;

    /// <summary>Creates an agent that uses the supplied shared transport and endpoint protocol.</summary>
    /// <param name="httpClient">Reusable transport owned by the host, not by this agent.</param>
    /// <param name="profile">Endpoint settings for this agent.</param>
    /// <param name="adapter">Protocol-specific request and response mapping.</param>
    /// <param name="headerProvider">Optional request-time header source, commonly backed by a host secret provider.</param>
    /// <param name="diagnostics">Optional observer for content-free invocation outcomes.</param>
    public HeadlessAiAgent(HttpClient httpClient, HeadlessAiProfile profile, IHeadlessAiAdapter adapter,
        IHeadlessAiRequestHeaderProvider? headerProvider = null, IHeadlessAiDiagnostics? diagnostics = null)
    {
        _httpClient = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
        _profile = profile ?? throw new ArgumentNullException(nameof(profile));
        _adapter = adapter ?? throw new ArgumentNullException(nameof(adapter));
        _headerProvider = headerProvider;
        _diagnostics = diagnostics;
        ArgumentException.ThrowIfNullOrWhiteSpace(adapter.Id);
    }

    /// <summary>Gets the identifier of the endpoint profile used by this agent.</summary>
    public string ProfileId => _profile.Id;

    /// <summary>Gets the identifier of the protocol adapter used by this agent.</summary>
    public string AdapterId => _adapter.Id;

    /// <summary>Calls the configured endpoint without owning or disposing the injected HttpClient.</summary>
    /// <param name="input">Normalized input that the adapter maps to the endpoint protocol.</param>
    /// <param name="cancellationToken">Token used to cancel the request.</param>
    /// <returns>The adapter-normalized endpoint response.</returns>
    /// <exception cref="HeadlessAiHttpException">The endpoint returns a non-success HTTP status.</exception>
    /// <exception cref="TimeoutException">The configured profile timeout expires before caller cancellation.</exception>
    /// <exception cref="InvalidDataException">The adapter returns null instead of a normalized output.</exception>
    /// <exception cref="HeadlessAiProviderResponseException">The provider returned malformed JSON or a response that violates its adapter contract.</exception>
    public async Task<HeadlessAiOutput> SendAsync(HeadlessAiInput input, CancellationToken cancellationToken = default)
    {
        ArgumentNullException.ThrowIfNull(input);
        var correlationId = Guid.NewGuid();
        var started = Stopwatch.GetTimestamp();
        var outcome = HeadlessAiInvocationOutcome.InvocationFailed;
        var errorCode = (string?)null;
        HttpStatusCode? statusCode = null;

        using var timeoutSource = CancellationTokenSource.CreateLinkedTokenSource(cancellationToken);
        if (_profile.Timeout != System.Threading.Timeout.InfiniteTimeSpan)
            timeoutSource.CancelAfter(_profile.Timeout);

        try
        {
            using var request = _adapter.CreateRequest(_profile, input)
                ?? throw new InvalidOperationException($"Adapter '{_adapter.Id}' returned a null request.");
            request.RequestUri = _profile.Endpoint;
            request.Method = _profile.Method;
            ApplyHeaders(request, _profile.Headers);

            if (_headerProvider is not null)
            {
                var dynamicHeaders = await _headerProvider.GetHeadersAsync(_profile, timeoutSource.Token).ConfigureAwait(false)
                    ?? throw new InvalidOperationException("The request header provider returned null.");
                ApplyHeaders(request, dynamicHeaders, replaceExisting: true);
            }

            using var response = await _httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead,
                timeoutSource.Token).ConfigureAwait(false);
            statusCode = response.StatusCode;
            if (!response.IsSuccessStatusCode)
            {
                var excerpt = await ReadBoundedExcerptAsync(response.Content, timeoutSource.Token).ConfigureAwait(false);
                throw new HeadlessAiHttpException(_profile.Id, response.StatusCode, excerpt, response.Headers.RetryAfter);
            }

            await BufferResponseAsync(response, _profile.MaxResponseBytes, timeoutSource.Token).ConfigureAwait(false);
            var output = await _adapter.ReadResponseAsync(response, timeoutSource.Token).ConfigureAwait(false)
                ?? throw new InvalidDataException($"Adapter '{_adapter.Id}' returned a null normalized output.");
            outcome = HeadlessAiInvocationOutcome.Succeeded;
            return output;
        }
        catch (OperationCanceledException) when (
            !cancellationToken.IsCancellationRequested && timeoutSource.IsCancellationRequested)
        {
            outcome = HeadlessAiInvocationOutcome.TimedOut;
            errorCode = "timeout";
            throw new TimeoutException($"The request for profile '{_profile.Id}' exceeded its configured timeout.");
        }
        catch (HeadlessAiHttpException)
        {
            outcome = HeadlessAiInvocationOutcome.HttpError;
            errorCode = "http_error";
            throw;
        }
        catch (HeadlessAiProviderResponseException exception)
        {
            outcome = HeadlessAiInvocationOutcome.ProviderResponseError;
            errorCode = exception.ErrorCode;
            throw;
        }
        catch (OperationCanceledException)
        {
            outcome = HeadlessAiInvocationOutcome.Cancelled;
            errorCode = "cancelled";
            throw;
        }
        catch (HttpRequestException)
        {
            outcome = HeadlessAiInvocationOutcome.TransportError;
            errorCode = "transport_error";
            throw;
        }
        catch
        {
            outcome = HeadlessAiInvocationOutcome.InvocationFailed;
            errorCode = "invocation_failed";
            throw;
        }
        finally
        {
            if (_diagnostics is not null)
            {
                var diagnostic = new HeadlessAiInvocationDiagnostic(
                    correlationId, _profile.Id, _adapter.Id, outcome,
                    Stopwatch.GetElapsedTime(started), statusCode, errorCode);
                try
                {
                    _diagnostics.OnInvocationCompleted(diagnostic);
                }
                catch
                {
                    // Diagnostics are observational; a faulty observer must not replace the invocation result.
                }
            }
        }
    }

    private static void ApplyHeaders(HttpRequestMessage request, IReadOnlyDictionary<string, string> headers,
        bool replaceExisting = false)
    {
        if (headers.Count > HeadlessAiProfile.MaxHeaders)
            throw new InvalidOperationException($"A request cannot apply more than {HeadlessAiProfile.MaxHeaders} headers at one time.");

        var seen = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        var headerCount = 0;
        foreach (var header in headers)
        {
            if (++headerCount > HeadlessAiProfile.MaxHeaders)
                throw new InvalidOperationException($"A request cannot apply more than {HeadlessAiProfile.MaxHeaders} headers at one time.");
            if (string.IsNullOrWhiteSpace(header.Key) ||
                header.Key.Length > HeadlessAiProfile.MaxConfigurationKeyCharacters ||
                header.Key.Any(character => !(char.IsAsciiLetterOrDigit(character) || "!#$%&'*+-.^_`|~".Contains(character))))
                throw new InvalidOperationException("Request header names must use valid HTTP token characters and remain within the configured bound.");
            if (TransportControlledHeaders.Contains(header.Key))
                throw new InvalidOperationException($"Request header '{header.Key}' is transport-controlled and cannot be supplied by a profile or header provider.");
            if (header.Value is null ||
                header.Value.Length > HeadlessAiProfile.MaxConfigurationValueCharacters ||
                header.Value.Any(character => (character < ' ' && character != '\t') || character == '\x7f'))
                throw new InvalidOperationException("Request header values must be bounded and cannot contain CR, LF, or NUL characters.");
            if (!seen.Add(header.Key))
                throw new InvalidOperationException($"Request headers contain a duplicate key '{header.Key}' (case-insensitive).");

            if (replaceExisting)
            {
                foreach (var existing in request.Headers.Select(item => item.Key)
                    .Where(name => string.Equals(name, header.Key, StringComparison.OrdinalIgnoreCase)).ToArray())
                    request.Headers.Remove(existing);

                if (request.Content is not null)
                {
                    foreach (var existing in request.Content.Headers.Select(item => item.Key)
                        .Where(name => string.Equals(name, header.Key, StringComparison.OrdinalIgnoreCase)).ToArray())
                        request.Content.Headers.Remove(existing);
                }
            }

            if (!request.Headers.TryAddWithoutValidation(header.Key, header.Value) &&
                (request.Content is null || !request.Content.Headers.TryAddWithoutValidation(header.Key, header.Value)))
                throw new InvalidOperationException($"Profile header '{header.Key}' could not be applied.");
        }
    }

    private static async Task BufferResponseAsync(HttpResponseMessage response, int maxBytes, CancellationToken cancellationToken)
    {
        var original = response.Content;
        var initialCapacity = (int)Math.Min(81920, Math.Min(maxBytes, original.Headers.ContentLength ?? 16384));
        using var buffer = new MemoryStream(initialCapacity);
        var chunk = ArrayPool<byte>.Shared.Rent(81920);
        try
        {
            await using var stream = await original.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
            long total = 0;
            while (true)
            {
                var requested = (int)Math.Min(chunk.Length, (long)maxBytes - total + 1);
                var read = await stream.ReadAsync(chunk.AsMemory(0, requested), cancellationToken).ConfigureAwait(false);
                if (read == 0)
                    break;
                if (total + read > maxBytes)
                    throw new InvalidDataException($"Response body exceeds the configured {maxBytes}-byte limit.");
                buffer.Write(chunk, 0, read);
                total += read;
            }
        }
        finally
        {
            ArrayPool<byte>.Shared.Return(chunk);
        }

        var replacement = new ByteArrayContent(buffer.GetBuffer(), 0, (int)buffer.Length);
        foreach (var header in original.Headers)
        {
            if (!string.Equals(header.Key, "Content-Length", StringComparison.OrdinalIgnoreCase))
                replacement.Headers.TryAddWithoutValidation(header.Key, header.Value);
        }
        response.Content = replacement;
        original.Dispose();
    }

    private static async Task<string> ReadBoundedExcerptAsync(HttpContent content, CancellationToken cancellationToken)
    {
        await using var stream = await content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);
        var buffer = new byte[2049];
        var total = 0;
        while (total < buffer.Length)
        {
            var read = await stream.ReadAsync(buffer.AsMemory(total, buffer.Length - total), cancellationToken)
                .ConfigureAwait(false);
            if (read == 0)
                break;
            total += read;
        }
        return Encoding.UTF8.GetString(buffer, 0, Math.Min(total, 2048));
    }
}
