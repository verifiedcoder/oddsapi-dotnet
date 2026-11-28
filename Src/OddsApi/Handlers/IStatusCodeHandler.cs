namespace OddsApi.Handlers;

/// <summary>
///     Defines a contract for handling HTTP status codes and processing response messages.
/// </summary>
internal interface IStatusCodeHandler
{
    /// <summary>
    ///     Determines if this handler can process the specified status code.
    /// </summary>
    /// <param name="statusCode">The HTTP status code to check.</param>
    /// <returns>True if this handler can process the status code; otherwise, false.</returns>
    bool CanHandle(int statusCode);

    /// <summary>
    ///     Handles the HTTP response message for the specific status code.
    /// </summary>
    /// <typeparam name="T">The type to deserialize the response content to.</typeparam>
    /// <param name="responseMessage">The HTTP response message to handle.</param>
    /// <param name="headers">The HTTP headers from the response.</param>
    /// <param name="processor">The HTTP response message processor for additional operations.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The processed response as type T.</returns>
    Task<T> HandleAsync<T>(
        HttpResponseMessage responseMessage,
        IReadOnlyDictionary<string, IEnumerable<string>> headers,
        IHttpResponseMessageProcessor processor,
        CancellationToken cancellationToken);
}
