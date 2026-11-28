using Microsoft.Extensions.Logging;

namespace OddsApi;

/// <summary>
///     Represents an HTTP client for interacting with the Odds API.
/// </summary>
/// <remarks>
///     This class provides functionality for sending HTTP requests and processing HTTP responses
///     when communicating with the Odds API. It is built on top of <see cref="HttpClientBase" />
///     and implements the <see cref="IOddsApiHttpClient" /> interface.
/// </remarks>
/// <param name="httpClientFactory">A factory for creating <see cref="System.Net.Http.HttpClient" /> instances.</param>
/// <param name="httpResponseMessageProcessor">
///     An instance of <see cref="IHttpResponseMessageProcessor" /> for processing
///     HTTP responses.
/// </param>
/// <param name="logger">A logger instance for logging diagnostic information.</param>
[UsedImplicitly]
internal partial class OddsApiHttpClient(
    IHttpClientFactory httpClientFactory,
    IHttpResponseMessageProcessor httpResponseMessageProcessor,
    ILogger<OddsApiHttpClient> logger) : HttpClientBase(httpClientFactory, logger), IOddsApiHttpClient;
