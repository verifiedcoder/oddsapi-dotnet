namespace OddsApi.Models;

/// <summary>
///     Configuration options for the Odds API integration.
/// </summary>
[UsedImplicitly]
public sealed class OddsApiOptions
{
    /// <summary>
    ///     Gets or sets the Odds API subscription key.
    /// </summary>
    /// <remarks>Required.</remarks>
    public string ApiKey { get; set; } = "";

    /// <summary>
    ///     Gets or sets the API base address, e.g. <c>https://api.the-odds-api.com</c>.
    /// </summary>
    /// <remarks>Required.</remarks>
    public Uri? BaseAddress { get; set; }

    /// <summary>
    ///     Gets or sets whether response payloads may be written to the log. Even when enabled, payloads
    ///     are only emitted at Trace level and are run through the sensitive-data sanitizer first.
    ///     Disabled by default so payload data never reaches logs unless explicitly opted in.
    /// </summary>
    public bool EnableRequestLogging { get; set; }

    /// <summary>
    ///     Gets or sets the maximum number of retry attempts for failed requests.
    /// </summary>
    public int MaxRetryAttempts { get; set; } = 3;

    /// <summary>
    ///     Gets or sets the timeout in seconds applied to each individual request attempt. A timed-out
    ///     attempt counts as transient and is retried up to <see cref="MaxRetryAttempts" /> times; when
    ///     every attempt times out the call fails with an <see cref="OddsApiException" /> (status 408).
    /// </summary>
    public int TimeoutSeconds { get; set; } = 30;

    /// <summary>
    ///     Gets the composed <c>User-Agent</c> header value, in the form <c>{UserAgentName}/{UserAgentVersion}</c>.
    ///     The header is only sent when both <see cref="UserAgentName" /> and <see cref="UserAgentVersion" /> are set.
    /// </summary>
    public string UserAgent => $"{UserAgentName}/{UserAgentVersion}";

    /// <summary>
    ///     Gets or sets the product name used in the <c>User-Agent</c> header.
    /// </summary>
    public string UserAgentName { get; set; } = "";

    /// <summary>
    ///     Gets or sets the product version used in the <c>User-Agent</c> header.
    /// </summary>
    public string UserAgentVersion { get; set; } = "";
}
