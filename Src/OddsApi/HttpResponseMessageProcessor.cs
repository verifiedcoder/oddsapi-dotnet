using Microsoft.Extensions.Logging;
using OddsApi.DTOs;
using OddsApi.Handlers;

namespace OddsApi;

/// <summary>
///     Processes HTTP response messages by handling status codes, deserializing response content, and logging relevant
///     information. This class provides functionality for handling HTTP responses in a structured and extensible manner.
/// </summary>
/// <param name="jsonSerializerOptions">The serializer options used to deserialize response payloads.</param>
/// <param name="statusCodeHandlerFactory">Resolves the handler for each HTTP status code.</param>
/// <param name="sanitizer">Masks sensitive values before payloads are logged.</param>
/// <param name="logResponsePayloads">
///     Whether response payloads may be written to the log (at Trace level, sanitized). Bound from
///     <see cref="Models.OddsApiOptions.EnableRequestLogging" /> so payload data never reaches logs unless
///     explicitly opted in.
/// </param>
/// <param name="logger">The logger instance.</param>
[UsedImplicitly]
internal partial class HttpResponseMessageProcessor(
    JsonSerializerOptions jsonSerializerOptions,
    StatusCodeHandlerFactory statusCodeHandlerFactory,
    ISensitiveDataSanitizer sanitizer,
    bool logResponsePayloads,
    ILogger<HttpResponseMessageProcessor> logger) : IHttpResponseMessageProcessor
{
    /// <inheritdoc />
    public virtual async Task<T> ProcessResponseMessage<T>(
        HttpResponseMessage responseMessage,
        CancellationToken cancellationToken)
    {
        LogResponseMessage(responseMessage.ToString());

        var headers = HttpResponseHeaderReader.Read(responseMessage);

        var statusCode = (int)responseMessage.StatusCode;

        return await statusCodeHandlerFactory
                     .GetHandler(statusCode)
                     .HandleAsync<T>(responseMessage, headers, this, cancellationToken)
                     .ConfigureAwait(false);
    }

    /// <inheritdoc />
    public ApiError? TryParseError(string? responseText)
    {
        if (string.IsNullOrWhiteSpace(responseText))
        {
            return null;
        }

        try
        {
            return JsonSerializer.Deserialize<ApiError>(responseText, jsonSerializerOptions);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    /// <inheritdoc />
    public virtual async Task<ObjectResponseResult<T>> ReadObjectResponseAsync<T>(
        HttpResponseMessage? responseMessage,
        IReadOnlyDictionary<string, IEnumerable<string>> headers,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(responseMessage);

        var responseText = await DeserializeResponseText(responseMessage, cancellationToken).ConfigureAwait(false);

        try
        {
            var typedBody = JsonSerializer.Deserialize<T>(responseText, jsonSerializerOptions);

            if (typedBody is not null)
            {
                return new ObjectResponseResult<T>(typedBody, responseText);
            }

            var message = $"The response body string could not be deserialized as '{typeof(T).FullName}'. Null deserialized response text.";

            throw new OddsApiException(message, (int)responseMessage.StatusCode, responseText, headers);
        }
        catch (Exception exception) when (exception is JsonException or NotSupportedException)
        {
            var message = $"Could not deserialize the response body string as '{typeof(T).FullName}'. {exception.Message}";

            throw new OddsApiException(message, (int)responseMessage.StatusCode, responseText, headers, exception);
        }
    }

    /// <inheritdoc />
    public virtual async Task<string> DeserializeResponseText(
        HttpResponseMessage responseMessage,
        CancellationToken cancellationToken)
    {
        // Read the response as a stream and perform cancellation-aware reads so
        // long-running or network-bound reads honor the provided token.
        await using var responseStream = await responseMessage.Content.ReadAsStreamAsync(cancellationToken).ConfigureAwait(false);

        // Read into a MemoryStream using ReadAsync that accepts a CancellationToken.
        var buffer = new byte[81920];

        await using var ms = new MemoryStream();

        int bytesRead;

        while ((bytesRead = await responseStream.ReadAsync(buffer.AsMemory(0, buffer.Length), cancellationToken).ConfigureAwait(false)) > 0)
        {
            await ms.WriteAsync(buffer.AsMemory(0, bytesRead), cancellationToken).ConfigureAwait(false);
        }

        // Decode using charset from content headers if present; default to UTF8. A malformed or
        // unknown charset falls back to UTF8 rather than throwing.
        var charset = responseMessage.Content.Headers.ContentType?.CharSet;

        var encoding = Encoding.UTF8;

        if (!string.IsNullOrWhiteSpace(charset))
        {
            try
            {
                encoding = Encoding.GetEncoding(charset);
            }
            catch (ArgumentException)
            {
                // Unknown/invalid charset, keep UTF8.
            }
        }

        ms.Position = 0;

        using var reader = new StreamReader(ms, encoding, false, leaveOpen: true);

        var responseText = await reader.ReadToEndAsync(cancellationToken).ConfigureAwait(false);

        if (logResponsePayloads && logger.IsEnabled(LogLevel.Trace))
        {
            LogResponseText(sanitizer.Sanitize(responseText));
        }

        return responseText;
    }

    [LoggerMessage(LogLevel.Debug, "{ResponseMessage}")]
    partial void LogResponseMessage(string responseMessage);

    [LoggerMessage(LogLevel.Trace, "{ResponseText}")]
    partial void LogResponseText(string responseText);
}
