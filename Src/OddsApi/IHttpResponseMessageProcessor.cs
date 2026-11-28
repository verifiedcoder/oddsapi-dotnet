using OddsApi.DTOs;

namespace OddsApi;

/// <summary>
///     Defines a contract for processing HTTP response messages and converting their content into structured results.
/// </summary>
internal interface IHttpResponseMessageProcessor
{
    /// <summary>
    ///     Attempts to parse the raw error response body into a structured <see cref="ApiError" />.
    /// </summary>
    /// <param name="responseText">The raw response body.</param>
    /// <returns>The parsed <see cref="ApiError" />, or <c>null</c> if the body is empty or not a valid error object.</returns>
    ApiError? TryParseError(string? responseText);

    /// <summary>
    ///     Processes an HTTP response message and converts its content into a structured result of the specified type.
    /// </summary>
    /// <typeparam name="T">
    ///     The type of the result to be returned after processing the HTTP response message.
    /// </typeparam>
    /// <param name="responseMessage">
    ///     The <see cref="HttpResponseMessage" /> to be processed.
    /// </param>
    /// <param name="cancellationToken">
    ///     A <see cref="CancellationToken" /> to observe while waiting for the task to complete.
    /// </param>
    /// <returns>
    ///     A task that represents the asynchronous operation. The task result contains the processed response content as an
    ///     instance of type <typeparamref name="T" />.
    /// </returns>
    /// <exception cref="HttpRequestException">
    ///     Thrown when the HTTP response indicates an unsuccessful status code.
    /// </exception>
    /// <exception cref="JsonException">
    ///     Thrown when the response content cannot be deserialized into the specified type <typeparamref name="T" />.
    /// </exception>
    Task<T> ProcessResponseMessage<T>(HttpResponseMessage responseMessage, CancellationToken cancellationToken);

    /// <summary>
    ///     Reads and processes the content of an HTTP response message, deserializing it into an object of the specified type.
    /// </summary>
    /// <typeparam name="T">
    ///     The type of the object to be deserialized from the HTTP response content.
    /// </typeparam>
    /// <param name="responseMessage">
    ///     The <see cref="HttpResponseMessage" /> containing the response to be processed. Can be <c>null</c>.
    /// </param>
    /// <param name="headers">
    ///     A read-only dictionary containing the headers of the HTTP response.
    /// </param>
    /// <param name="cancellationToken">
    ///     A <see cref="CancellationToken" /> to observe while waiting for the task to complete.
    /// </param>
    /// <returns>
    ///     A task that represents the asynchronous operation. The task result contains an
    ///     <see cref="ObjectResponseResult{T}" />,
    ///     which encapsulates the deserialized object and the raw response text.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    ///     Thrown when <paramref name="responseMessage" /> is <c>null</c>.
    /// </exception>
    /// <exception cref="OddsApiException">
    ///     Thrown when the response content cannot be deserialized into the specified type <typeparamref name="T" />.
    /// </exception>
    /// <exception cref="JsonException">
    ///     Thrown when an error occurs during JSON deserialization.
    /// </exception>
    Task<ObjectResponseResult<T>> ReadObjectResponseAsync<T>(HttpResponseMessage? responseMessage, IReadOnlyDictionary<string, IEnumerable<string>> headers, CancellationToken cancellationToken);

    /// <summary>
    ///     Deserializes the content of an HTTP response message into a string.
    /// </summary>
    /// <param name="responseMessage">
    ///     The <see cref="HttpResponseMessage" /> containing the response content to be deserialized.
    /// </param>
    /// <param name="cancellationToken">
    ///     A <see cref="CancellationToken" /> to observe while waiting for the task to complete.
    /// </param>
    /// <returns>
    ///     A task that represents the asynchronous operation. The task result contains the deserialized response content as a
    ///     string.
    /// </returns>
    /// <exception cref="ArgumentNullException">
    ///     Thrown when <paramref name="responseMessage" /> is <c>null</c>.
    /// </exception>
    /// <exception cref="OperationCanceledException">
    ///     Thrown if the operation is canceled via the <paramref name="cancellationToken" />.
    /// </exception>
    Task<string> DeserializeResponseText(HttpResponseMessage responseMessage, CancellationToken cancellationToken);
}
