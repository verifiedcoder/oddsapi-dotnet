namespace OddsApi.Handlers;

/// <summary>
///     Handles HTTP 5xx server errors that remain after the resilience policies have completed.
/// </summary>
internal sealed class ErrorStatusCodeHandler : IStatusCodeHandler
{
    /// <inheritdoc />
    public bool CanHandle(int statusCode) => statusCode is >= 500 and <= 599;

    /// <inheritdoc />
    public async Task<T> HandleAsync<T>(
        HttpResponseMessage responseMessage,
        IReadOnlyDictionary<string, IEnumerable<string>> headers,
        IHttpResponseMessageProcessor processor,
        CancellationToken cancellationToken)
    {
        var statusCode = (int)responseMessage.StatusCode;
        var responseText = await processor.DeserializeResponseText(responseMessage, cancellationToken).ConfigureAwait(false);
        var error = processor.TryParseError(responseText);
        var message = statusCode == 500 ? "Internal Server Error" : "Server Error";

        throw new OddsApiException(message, statusCode, responseText, headers, error: error);
    }
}
