namespace OddsApi.Handlers;

/// <summary>
///     Base class for handlers that surface a failed HTTP response as an <see cref="OddsApiException" />. Reads the
///     response body, attempts to parse it into a structured <see cref="DTOs.ApiError" />, and throws with a clear
///     per-status message plus the parsed error (exposing <c>ErrorCode</c> to callers).
/// </summary>
internal abstract class ErrorStatusCodeHandlerBase : IStatusCodeHandler
{
    /// <summary>
    ///     Gets the single HTTP status code this handler is responsible for.
    /// </summary>
    protected abstract int StatusCode { get; }

    /// <summary>
    ///     Gets the human-readable message used when the API does not supply one.
    /// </summary>
    protected abstract string DefaultMessage { get; }

    /// <inheritdoc />
    public bool CanHandle(int statusCode) => statusCode == StatusCode;

    /// <inheritdoc />
    public async Task<T> HandleAsync<T>(
        HttpResponseMessage responseMessage,
        IReadOnlyDictionary<string, IEnumerable<string>> headers,
        IHttpResponseMessageProcessor processor,
        CancellationToken cancellationToken)
    {
        var responseText = await processor.DeserializeResponseText(responseMessage, cancellationToken).ConfigureAwait(false);

        var error = processor.TryParseError(responseText);

        throw new OddsApiException(DefaultMessage, StatusCode, responseText, headers, error: error);
    }
}
