namespace OddsApi.Handlers;

/// <summary>
///     Handles HTTP status code 429 (Too Many Requests) returned when the API rate limit is exceeded. This class cannot be
///     inherited.
/// </summary>
/// <remarks>
///     Transient 429s are retried (honoring any <c>Retry-After</c> header) by the resilience pipeline configured in
///     <see cref="Extensions.OddsApiHttpClientExtensions" />. A 429 that survives the retries reaches this handler and is
///     surfaced as an <see cref="OddsApiException" /> with the response headers (including <c>x-requests-remaining</c> and
///     <c>Retry-After</c>) attached.
/// </remarks>
internal sealed class TooManyRequestsStatusCodeHandler : ErrorStatusCodeHandlerBase
{
    /// <inheritdoc />
    protected override int StatusCode => 429;

    /// <inheritdoc />
    protected override string DefaultMessage => "Too Many Requests";
}
