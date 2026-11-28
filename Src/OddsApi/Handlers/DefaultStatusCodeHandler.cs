namespace OddsApi.Handlers;

/// <summary>
///     Handles HTTP status codes that are not specifically handled by other implementations of
///     <see cref="IStatusCodeHandler" />. This class cannot be inherited.
/// </summary>
internal sealed class DefaultStatusCodeHandler : IStatusCodeHandler
{
    /// <inheritdoc />
    public bool CanHandle(int statusCode) => true;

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

        throw new OddsApiException("Unprocessable Response", statusCode, responseText, headers, error: error);
    }
}
