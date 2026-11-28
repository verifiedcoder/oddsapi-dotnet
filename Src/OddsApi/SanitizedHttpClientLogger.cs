using Microsoft.Extensions.Http.Logging;
using Microsoft.Extensions.Logging;

namespace OddsApi;

/// <summary>
///     Replaces the default <see cref="IHttpClientFactory" /> request logging, which writes the final request
///     URI, including the <c>apiKey</c> query parameter appended by <see cref="OddsApiKeyQueryHandler" />, to
///     the log at Information level. This logger emits the same start/stop/failure events with the key masked.
/// </summary>
internal sealed partial class SanitizedHttpClientLogger(ILogger<SanitizedHttpClientLogger> logger) : IHttpClientLogger
{
    /// <inheritdoc />
    public object? LogRequestStart(HttpRequestMessage request)
    {
        LogRequestStart(request.Method.Method, UriSanitizer.MaskApiKey(request.RequestUri));

        return null;
    }

    /// <inheritdoc />
    public void LogRequestStop(object? context, HttpRequestMessage request, HttpResponseMessage response, TimeSpan elapsed)
        => LogRequestStop(request.Method.Method, UriSanitizer.MaskApiKey(request.RequestUri), (int)response.StatusCode, elapsed.TotalMilliseconds);

    /// <inheritdoc />
    public void LogRequestFailed(object? context, HttpRequestMessage request, HttpResponseMessage? response, Exception exception, TimeSpan elapsed)
        => LogRequestFailed(exception, request.Method.Method, UriSanitizer.MaskApiKey(request.RequestUri), elapsed.TotalMilliseconds);

    [LoggerMessage(LogLevel.Information, "Sending HTTP request {HttpMethod} {Uri}")]
    partial void LogRequestStart(string httpMethod, string uri);

    [LoggerMessage(LogLevel.Information, "Received HTTP response after {ElapsedMilliseconds}ms - {StatusCode} for {HttpMethod} {Uri}")]
    partial void LogRequestStop(string httpMethod, string uri, int statusCode, double elapsedMilliseconds);

    [LoggerMessage(LogLevel.Warning, "HTTP request {HttpMethod} {Uri} failed after {ElapsedMilliseconds}ms")]
    partial void LogRequestFailed(Exception exception, string httpMethod, string uri, double elapsedMilliseconds);
}
