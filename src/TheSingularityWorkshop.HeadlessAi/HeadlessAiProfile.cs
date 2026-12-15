using System.Collections.ObjectModel;

namespace TheSingularityWorkshop.HeadlessAi;

/// <summary>Describes an endpoint and the non-secret defaults used for invocation.</summary>
public sealed class HeadlessAiProfile
{
    /// <summary>Maximum profile identifier length, in UTF-16 characters.</summary>
    public const int MaxIdCharacters = 128;
    /// <summary>Maximum absolute endpoint URI length, in UTF-16 characters.</summary>
    public const int MaxEndpointCharacters = 2_048;
    /// <summary>Maximum number of configured headers.</summary>
    public const int MaxHeaders = 64;
    /// <summary>Maximum number of provider settings.</summary>
    public const int MaxSettings = 128;
    /// <summary>Maximum header or setting key length, in UTF-16 characters.</summary>
    public const int MaxConfigurationKeyCharacters = 256;
    /// <summary>Maximum header or setting value length, in UTF-16 characters.</summary>
    public const int MaxConfigurationValueCharacters = 8_192;
    /// <summary>Maximum buffered response body size, in bytes.</summary>
    public const int MaxResponseBytesLimit = 64 * 1024 * 1024;
    /// <summary>Creates validated settings for one endpoint profile.</summary>
    /// <param name="id">Stable profile identifier.</param>
    /// <param name="endpoint">Absolute endpoint URI. HTTPS is required by default.</param>
    /// <param name="method">HTTP method, defaulting to POST.</param>
    /// <param name="headers">Default request headers. Treat values as sensitive if they contain credentials.</param>
    /// <param name="timeout">Request timeout; null selects 100 seconds and infinite is allowed explicitly.</param>
    /// <param name="allowInsecureHttp">Explicitly permits HTTP, intended for trusted local/test endpoints.</param>
    /// <param name="settings">Provider-specific non-secret string settings exposed to the adapter.</param>
    /// <param name="maxResponseBytes">Maximum buffered response body size in bytes.</param>
    public HeadlessAiProfile(string id, Uri endpoint, HttpMethod? method = null,
        IReadOnlyDictionary<string, string>? headers = null, TimeSpan? timeout = null,
        bool allowInsecureHttp = false, IReadOnlyDictionary<string, string>? settings = null,
        int maxResponseBytes = 4 * 1024 * 1024)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(id);
        if (id.Length > MaxIdCharacters)
            throw new ArgumentException($"Profile IDs cannot exceed {MaxIdCharacters} characters.", nameof(id));
        ArgumentNullException.ThrowIfNull(endpoint);
        if (!endpoint.IsAbsoluteUri)
            throw new ArgumentException("The endpoint must be an absolute URI.", nameof(endpoint));
        if (endpoint.AbsoluteUri.Length > MaxEndpointCharacters)
            throw new ArgumentException($"Endpoint URIs cannot exceed {MaxEndpointCharacters} characters.", nameof(endpoint));
        if (!string.IsNullOrEmpty(endpoint.UserInfo))
            throw new ArgumentException("Endpoint credentials must be supplied through a host-managed header provider, not embedded in the URI.", nameof(endpoint));
        if (ContainsCredentialQueryParameter(endpoint))
            throw new ArgumentException("Credential-bearing query parameters are not permitted; supply credentials through a host-managed header provider.", nameof(endpoint));
        if (!string.IsNullOrEmpty(endpoint.Fragment))
            throw new ArgumentException("Endpoint URIs cannot contain fragments.", nameof(endpoint));
        if (endpoint.Scheme != Uri.UriSchemeHttps &&
            !(allowInsecureHttp && endpoint.Scheme == Uri.UriSchemeHttp))
            throw new ArgumentException("HTTPS is required unless insecure HTTP is explicitly enabled.", nameof(endpoint));
        var effectiveTimeout = timeout ?? TimeSpan.FromSeconds(100);
        if (effectiveTimeout <= TimeSpan.Zero && effectiveTimeout != System.Threading.Timeout.InfiniteTimeSpan)
            throw new ArgumentOutOfRangeException(nameof(timeout), "Timeout must be positive or infinite.");
        if (maxResponseBytes <= 0 || maxResponseBytes > MaxResponseBytesLimit)
            throw new ArgumentOutOfRangeException(nameof(maxResponseBytes), $"Response size limit must be between 1 and {MaxResponseBytesLimit} bytes.");

        Id = id;
        Endpoint = endpoint;
        Method = method ?? HttpMethod.Post;
        Headers = CopyReadOnly(headers, MaxHeaders, nameof(headers));
        Settings = CopyReadOnly(settings, MaxSettings, nameof(settings));
        Timeout = effectiveTimeout;
        MaxResponseBytes = maxResponseBytes;
    }

    /// <summary>Gets the stable profile identifier.</summary>
    public string Id { get; }

    /// <summary>Gets the absolute endpoint URI.</summary>
    public Uri Endpoint { get; }

    /// <summary>Gets the HTTP method used for requests.</summary>
    public HttpMethod Method { get; }

    /// <summary>Gets immutable profile default headers. Prefer request-time header providers for rotating secrets.</summary>
    public IReadOnlyDictionary<string, string> Headers { get; }

    /// <summary>Gets immutable, provider-specific non-secret settings for adapter use.</summary>
    public IReadOnlyDictionary<string, string> Settings { get; }

    /// <summary>Gets the timeout for each request, or infinite when explicitly configured.</summary>
    public TimeSpan Timeout { get; }

    /// <summary>Gets the maximum buffered response body size in bytes.</summary>
    public int MaxResponseBytes { get; }

    private static bool ContainsCredentialQueryParameter(Uri endpoint)
    {
        // Normalize separators and percent-encoding before comparing names so aliases such
        // as accessToken, api-key, and x-amz-signature cannot bypass the check.
        var sensitiveNames = new HashSet<string>(StringComparer.Ordinal)
        {
            "accesskey", "accesstoken", "apikey", "authtoken", "authorization",
            "bearertoken", "clientassertion", "clientsecret", "credential",
            "key", "ocpapimsubscriptionkey", "password", "privatekey", "secret", "signature", "sig",
            "subscriptionkey", "token", "xapikey", "xamzcredential", "xamzsecuritytoken",
            "xamzsignature", "xgoogapikey"
        };

        foreach (var pair in endpoint.Query.TrimStart('?').Split(new[] { '&', ';' }, StringSplitOptions.RemoveEmptyEntries))
        {
            var separator = pair.IndexOf('=');
            var encodedName = separator < 0 ? pair : pair[..separator];
            var decodedName = encodedName;
            var fullyDecoded = false;
            for (var decodePass = 0; decodePass < 8; decodePass++)
            {
                decodedName = decodedName.Replace("+", " ", StringComparison.Ordinal);
                var next = Uri.UnescapeDataString(decodedName);
                if (string.Equals(next, decodedName, StringComparison.Ordinal))
                {
                    fullyDecoded = true;
                    break;
                }

                decodedName = next;
            }

            // A deeply nested escape sequence is ambiguous across intermediaries that may
            // decode a different number of times. Reject it rather than risk forwarding a
            // credential alias that becomes visible only after another decoding pass.
            if (!fullyDecoded)
                return true;

            var normalizedName = new string(decodedName.Where(char.IsAsciiLetterOrDigit)
                .Select(char.ToLowerInvariant).ToArray());
            if (sensitiveNames.Contains(normalizedName))
                return true;
        }

        return false;
    }

    private static IReadOnlyDictionary<string, string> CopyReadOnly(
        IReadOnlyDictionary<string, string>? source, int maxEntries, string parameterName)
    {
        var copy = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);
        if (source is not null)
        {
            foreach (var pair in source)
            {
                if (copy.Count >= maxEntries)
                    throw new ArgumentException($"Configuration cannot contain more than {maxEntries} entries.", parameterName);
                if (string.IsNullOrWhiteSpace(pair.Key) || pair.Key.Length > MaxConfigurationKeyCharacters)
                    throw new ArgumentException($"Configuration keys must contain 1–{MaxConfigurationKeyCharacters} non-whitespace characters.", parameterName);
                if (pair.Value is null || pair.Value.Length > MaxConfigurationValueCharacters)
                    throw new ArgumentException($"Configuration values cannot exceed {MaxConfigurationValueCharacters} characters or be null.", parameterName);
                if (!copy.TryAdd(pair.Key, pair.Value))
                    throw new ArgumentException($"Configuration contains duplicate key '{pair.Key}' (case-insensitive).", parameterName);
            }
        }

        return new ReadOnlyDictionary<string, string>(copy);
    }
}
