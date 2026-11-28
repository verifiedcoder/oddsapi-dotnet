using OddsApi.DTOs;

namespace OddsApi;

/// <summary>
///     Represents an exception that occurs during API communication.
/// </summary>
/// <remarks>
///     This exception provides detailed information about the HTTP response, including the status code,
///     response content, and headers, to help diagnose issues with API requests.
/// </remarks>
/// <param name="message">The error message that describes the reason for the exception.</param>
/// <param name="statusCode">The HTTP status code returned by the API.</param>
/// <param name="responseText">The content of the HTTP response, if available.</param>
/// <param name="headers">The HTTP headers returned by the API.</param>
/// <param name="innerException">The exception that caused the current exception, if any.</param>
/// <param name="error">The structured error body parsed from the response, if available.</param>
public class OddsApiException(
    string message,
    int statusCode,
    string? responseText = null,
    IReadOnlyDictionary<string, IEnumerable<string>>? headers = null,
    Exception? innerException = null,
    ApiError? error = null) : Exception($"{message}\n\nStatus: {statusCode}", innerException)
{
    // Cap the retained body so an arbitrarily large (or hostile) response cannot bloat exception
    // payloads that consumers commonly serialize into logs and telemetry.
    private const int MaxResponseTextLength = 8192;

    /// <summary>
    ///     Gets the HTTP status code returned by the API.
    /// </summary>
    /// <value>
    ///     The HTTP status code that indicates the outcome of the API request.
    /// </value>
    public int StatusCode { get; } = statusCode;

    /// <summary>
    ///     Gets the content of the HTTP response associated with the exception, if available.
    /// </summary>
    /// <value>
    ///     A <see cref="string" /> representing the body of the HTTP response, or <c>null</c> if no response content is
    ///     available.
    /// </value>
    /// <remarks>
    ///     This property provides the raw response content returned by the API, which can be useful for debugging
    ///     or logging purposes. Note that the content may be truncated if it exceeds a certain length.
    /// </remarks>
    public string? ResponseText { get; } = responseText is { Length: > MaxResponseTextLength }
        ? responseText[..MaxResponseTextLength] + "... (truncated)"
        : responseText;

    /// <summary>
    ///     Gets the HTTP headers returned by the API response.
    /// </summary>
    /// <value>
    ///     A read-only dictionary containing the HTTP headers, where the key is the header name
    ///     and the value is a collection of header values.
    /// </value>
    /// <remarks>
    ///     This property provides access to the headers included in the HTTP response, which can
    ///     be useful for debugging or extracting additional metadata from the API response.
    /// </remarks>
    public IReadOnlyDictionary<string, IEnumerable<string>>? Headers { get; } = headers;

    /// <summary>
    ///     Gets the structured error returned by the API, if the response body could be parsed as one.
    /// </summary>
    public ApiError? Error { get; } = error;

    /// <summary>
    ///     Gets the machine-readable error code from <see cref="Error" /> (e.g. <c>INVALID_KEY</c>,
    ///     <c>INVALID_MARKET</c>), or <c>null</c> if no structured error was returned.
    /// </summary>
    public string? ErrorCode => Error?.ErrorCode;
}
