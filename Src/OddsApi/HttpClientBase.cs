using Microsoft.Extensions.Logging;
using OddsApi.Extensions;
using Polly.CircuitBreaker;
using Polly.Timeout;
using System.Net.Http.Headers;
using System.Net.Mime;

namespace OddsApi;

/// <summary>
///     Serves as a base class for HTTP client implementations interacting with external APIs.
/// </summary>
/// <remarks>
///     This abstract class provides common functionality for sending HTTP requests and processing responses. The
///     underlying <see cref="System.Net.Http.HttpClient" /> (base address, timeout, user-agent, API-key handler and
///     resilience policies) is configured once at registration in <see cref="Extensions.OddsApiHttpClientExtensions" />.
///     The Odds API v4 is a read-only API, so only <c>GET</c> is exposed.
/// </remarks>
internal abstract partial class HttpClientBase(
    IHttpClientFactory httpClientFactory,
    ILogger logger)
{
    /// <summary>
    ///     Sends an asynchronous HTTP GET request to the specified endpoint.
    /// </summary>
    /// <param name="endpoint">The relative URI of the endpoint to which the GET request is sent.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A task whose result contains the HTTP response message.</returns>
    /// <exception cref="HttpRequestException">Thrown when the HTTP request fails.</exception>
    /// <exception cref="OddsApiException">
    ///     Thrown when every attempt exceeds the configured per-attempt timeout (status 408), or when the circuit
    ///     breaker is open after repeated failures and the request was not sent (status 503).
    /// </exception>
    /// <exception cref="TaskCanceledException">Thrown when the operation is canceled.</exception>
    protected async Task<HttpResponseMessage> GetAsync(string endpoint, CancellationToken cancellationToken = default)
    {
        LogHttpMethodEndpoint(HttpMethod.Get.Method, endpoint);

        var httpClient = httpClientFactory.CreateClient(OddsApiHttpClientExtensions.HttpClient);

        using var request = new HttpRequestMessage(HttpMethod.Get, new Uri(endpoint, UriKind.Relative));

        request.Headers.Accept.Add(MediaTypeWithQualityHeaderValue.Parse(MediaTypeNames.Application.Json));

        try
        {
            // The body is already buffered inside the pipeline (ResponseBufferingHandler), under the
            // per-attempt timeout, so HttpClient need not buffer it again.
            return await httpClient.SendAsync(request, HttpCompletionOption.ResponseHeadersRead, cancellationToken).ConfigureAwait(false);
        }
        catch (TimeoutRejectedException exception)
        {
            // The per-attempt timeout policy fired on every attempt; surface it through the SDK's
            // documented exception contract rather than leaking the Polly type.
            throw new OddsApiException(
                "Request Timeout - no attempt completed within the configured per-attempt timeout (OddsApi:TimeoutSeconds), including retries.",
                408,
                innerException: exception);
        }
        catch (BrokenCircuitException exception)
        {
            // Same contract for an open circuit: the request was rejected locally without being sent.
            throw new OddsApiException(
                "Service Unavailable - the circuit breaker is open after repeated failures; the request was not sent. Retry after the break period.",
                503,
                innerException: exception);
        }
    }

    [LoggerMessage(LogLevel.Debug, "{HttpMethod} '{Endpoint}'")]
    partial void LogHttpMethodEndpoint(string httpMethod, string endpoint);
}
