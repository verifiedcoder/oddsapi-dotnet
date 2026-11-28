using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Logging.Abstractions;
using OddsApi.Handlers;
using OddsApi.Models;
using OddsApi.Serialization;
using Polly;
using Polly.Extensions.Http;
using Polly.Retry;
using Polly.Timeout;
using System.Net;
using System.Net.Http.Headers;
using System.Text.Json.Serialization.Metadata;

namespace OddsApi.Extensions;

/// <summary>
///     Provides extension methods for configuring and registering HTTP client services tailored for interacting with the
///     Odds API.
/// </summary>
/// <remarks>
///     This static class includes methods to set up resilient HTTP client configurations, such as retry policies, circuit
///     breaker policies, and JSON serialization options. It simplifies the process of integrating the Odds API into an
///     application by registering the necessary services and dependencies.
/// </remarks>
public static class OddsApiHttpClientExtensions
{
    /// <summary>
    ///     The maximum honored <c>Retry-After</c> delay. Prevents a large or hostile header value from
    ///     stalling a request pipeline for minutes.
    /// </summary>
    private static readonly TimeSpan MaxRetryAfter = TimeSpan.FromSeconds(60);

    /// <summary>
    ///     The name of the configuration section bound by
    ///     <see cref="AddOddsHttpClient(IServiceCollection, IConfiguration)" />.
    /// </summary>
    public const string ConfigurationSectionName = "OddsApi";

    /// <summary>
    ///     Gets the name of the resilient HTTP client used for making API requests.
    /// </summary>
    /// <remarks>
    ///     This property is utilized to register and retrieve a named <see cref="System.Net.Http.HttpClient" /> instance
    ///     configured with retry and circuit breaker policies.
    /// </remarks>
    public static string HttpClient { get; } = "OddsApi";

    /// <summary>
    ///     Configures and registers the necessary services for interacting with the Odds API.
    /// </summary>
    /// <param name="services">The <see cref="IServiceCollection" /> to which the services will be added.</param>
    /// <param name="config">The application configuration.</param>
    /// <returns>The updated <see cref="IServiceCollection" /> instance.</returns>
    /// <remarks>
    ///     This method sets up the required dependencies for the Odds API client, including:
    ///     <ul>
    ///         <li>JSON serialization options with camel case naming and null value ignoring.</li>
    ///         <li>Retry and circuit breaker policies for handling transient HTTP errors.</li>
    ///         <li>Registration of the <see cref="IOddsApiHttpClient" /> and related services.</li>
    ///     </ul>
    /// </remarks>
    public static IServiceCollection AddOddsHttpClient(this IServiceCollection services, IConfiguration config)
    {
        var httpClientConfig = new OddsApiOptions();

        config.Bind(ConfigurationSectionName, httpClientConfig);

        return AddOddsHttpClientCore(services, httpClientConfig);
    }

    /// <summary>
    ///     Configures and registers the Odds API client from code, without requiring a configuration section.
    /// </summary>
    /// <param name="services">The <see cref="IServiceCollection" /> to which the services will be added.</param>
    /// <param name="configure">
    ///     A delegate that populates the <see cref="OddsApiOptions" /> (at minimum <c>ApiKey</c> and <c>BaseAddress</c>).
    /// </param>
    /// <returns>The updated <see cref="IServiceCollection" /> instance.</returns>
    public static IServiceCollection AddOddsHttpClient(this IServiceCollection services, Action<OddsApiOptions> configure)
    {
        ArgumentNullException.ThrowIfNull(configure);

        var httpClientConfig = new OddsApiOptions();

        configure(httpClientConfig);

        return AddOddsHttpClientCore(services, httpClientConfig);
    }

    private static IServiceCollection AddOddsHttpClientCore(IServiceCollection services, OddsApiOptions httpClientConfig)
    {
        var jsonSerializerOptions = new JsonSerializerOptions
        {
            Converters =
            {
                new JsonStringEnumConverter(JsonNamingPolicy.CamelCase),
                new FlexibleDateTimeOffsetConverter()
            },
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            PropertyNameCaseInsensitive = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
            TypeInfoResolver = new DefaultJsonTypeInfoResolver()
        };

        // Fail fast on misconfiguration rather than deferring to an opaque 401 at call time.
        if (string.IsNullOrWhiteSpace(httpClientConfig.ApiKey))
        {
            throw new InvalidOperationException(
                $"{ConfigurationSectionName}:{nameof(OddsApiOptions.ApiKey)} must be provided (configuration section '{ConfigurationSectionName}', the {ConfigurationSectionName}__{nameof(OddsApiOptions.ApiKey)} environment variable, or the configure delegate).");
        }

        if (httpClientConfig.BaseAddress is null)
        {
            throw new InvalidOperationException($"{ConfigurationSectionName}:{nameof(OddsApiOptions.BaseAddress)} must be provided.");
        }

        // The API key travels as a query parameter, so a plaintext scheme would expose it to any
        // on-path observer. Loopback is exempt to allow local stubs/proxies during development.
        if (!httpClientConfig.BaseAddress.IsAbsoluteUri ||
            (httpClientConfig.BaseAddress.Scheme != Uri.UriSchemeHttps && !httpClientConfig.BaseAddress.IsLoopback))
        {
            throw new InvalidOperationException(
                $"{ConfigurationSectionName}:{nameof(OddsApiOptions.BaseAddress)} must be an absolute https:// URI (http is permitted only for loopback addresses) because the API key is sent as a query parameter.");
        }

        if (httpClientConfig.TimeoutSeconds <= 0)
        {
            throw new InvalidOperationException(
                $"{ConfigurationSectionName}:{nameof(OddsApiOptions.TimeoutSeconds)} must be greater than zero (got {httpClientConfig.TimeoutSeconds}).");
        }

        if (httpClientConfig.MaxRetryAttempts < 0)
        {
            throw new InvalidOperationException(
                $"{ConfigurationSectionName}:{nameof(OddsApiOptions.MaxRetryAttempts)} must be zero or greater (got {httpClientConfig.MaxRetryAttempts}).");
        }

        // Break on transient server/network faults and per-attempt timeouts (not on 429 rate limiting).
        // The threshold is kept above the per-request retry count so a single failing request cannot
        // trip the circuit. Built once here so the same instance (and its state) is shared across
        // handler rotations, and therefore across every endpoint.
        var circuitBreakerPolicy = HttpPolicyExtensions.HandleTransientHttpError()
                                                       .Or<TimeoutRejectedException>()
                                                       .CircuitBreakerAsync(httpClientConfig.MaxRetryAttempts + 2, TimeSpan.FromSeconds(30));

        // Bounds each individual attempt, including the response body read (see
        // ResponseBufferingHandler); retries get a fresh window. Innermost policy, so the retry and
        // circuit-breaker policies observe the resulting TimeoutRejectedException.
        var perAttemptTimeoutPolicy = Policy.TimeoutAsync<HttpResponseMessage>(TimeSpan.FromSeconds(httpClientConfig.TimeoutSeconds));

        // Uri combination drops the last path segment of a base address that lacks a trailing slash
        // (e.g. a gateway path like https://proxy/oddsapi), so normalize it here.
        var baseAddress = httpClientConfig.BaseAddress.AbsolutePath.EndsWith('/')
            ? httpClientConfig.BaseAddress
            : new Uri($"{httpClientConfig.BaseAddress.GetLeftPart(UriPartial.Path)}/");

        services.AddHttpClient(HttpClient, client =>
                {
                    client.BaseAddress = baseAddress;

                    // Overall ceiling sized so it can never fire before the per-attempt timeouts and the
                    // capped retry sleeps have run their course; TimeoutSeconds itself is per attempt.
                    client.Timeout = GetOverallTimeout(httpClientConfig);

                    if (!string.IsNullOrWhiteSpace(httpClientConfig.UserAgentName) &&
                        !string.IsNullOrWhiteSpace(httpClientConfig.UserAgentVersion))
                    {
                        client.DefaultRequestHeaders.UserAgent.Add(
                            new ProductInfoHeaderValue(httpClientConfig.UserAgentName, httpClientConfig.UserAgentVersion));
                    }
                })
                .AddHttpMessageHandler(() => new OddsApiKeyQueryHandler(httpClientConfig.ApiKey))
                .AddPolicyHandler((sp, _) => BuildRetryPolicy(
                                      httpClientConfig,
                                      sp.GetService<ILoggerFactory>()?.CreateLogger("OddsApi.Resilience") ?? NullLogger.Instance))
                .AddPolicyHandler(circuitBreakerPolicy)
                .AddPolicyHandler(perAttemptTimeoutPolicy)
                .AddHttpMessageHandler(() => new ResponseBufferingHandler())
                // The factory's built-in logger runs inside the api-key handler and would write the final
                // request URI (including the apiKey query value) at Information level. Replace it with a
                // logger that masks the key (see SanitizedHttpClientLogger).
                .RemoveAllLoggers()
                .AddLogger(sp => new SanitizedHttpClientLogger(sp.GetRequiredService<ILoggerFactory>().CreateLogger<SanitizedHttpClientLogger>()));

        // TryAdd + closure-captured configuration: nothing generic (OddsApiOptions, JsonSerializerOptions)
        // is registered in the consumer's container, so SDK registrations cannot collide with the host
        // application's own. AddHttpClient is not idempotent, though: AddOddsHttpClient must be called
        // once, because a second call appends a second api-key handler and policy set to the pipeline.
        services.TryAddSingleton<StatusCodeHandlerFactory>();
        services.TryAddSingleton<ISensitiveDataSanitizer, SensitiveDataSanitizer>();
        services.TryAddSingleton<IHttpResponseMessageProcessor>(sp => new HttpResponseMessageProcessor(
                                                                    jsonSerializerOptions,
                                                                    sp.GetRequiredService<StatusCodeHandlerFactory>(),
                                                                    sp.GetRequiredService<ISensitiveDataSanitizer>(),
                                                                    httpClientConfig.EnableRequestLogging,
                                                                    sp.GetRequiredService<ILogger<HttpResponseMessageProcessor>>()));
        services.TryAddSingleton<IOddsApiHttpClient, OddsApiHttpClient>();

        return services;
    }

    // Retry transient errors (5xx, 408, network failures), rate limiting (429) and per-attempt
    // timeouts. For 429 the API's Retry-After header is honored (relative delay or absolute date,
    // capped at MaxRetryAfter); otherwise a jittered exponential backoff is used.
    private static AsyncRetryPolicy<HttpResponseMessage> BuildRetryPolicy(OddsApiOptions httpClientConfig, ILogger logger)
        => HttpPolicyExtensions.HandleTransientHttpError()
                               .Or<TimeoutRejectedException>()
                               .OrResult(response => response.StatusCode == HttpStatusCode.TooManyRequests)
                               .WaitAndRetryAsync(
                                   httpClientConfig.MaxRetryAttempts,
                                   (retryAttempt, response, _) => GetRetryDelay(response, retryAttempt),
                                   (outcome, delay, retryAttempt, _) =>
                                   {
                                       logger.LogWarning(
                                           "Retrying request (attempt {RetryAttempt} of {MaxRetryAttempts}) after {DelayMs}ms. Cause: {Cause}",
                                           retryAttempt,
                                           httpClientConfig.MaxRetryAttempts,
                                           delay.TotalMilliseconds,
                                           outcome.Result is { } response ? $"HTTP {(int)response.StatusCode}" : outcome.Exception?.GetType().Name ?? "unknown");

                                       return Task.CompletedTask;
                                   });

    // Every attempt is bounded by the per-attempt timeout and every sleep by MaxRetryAfter, so this
    // ceiling (plus a small buffer) can never cut a legitimate retry sequence short.
    private static TimeSpan GetOverallTimeout(OddsApiOptions httpClientConfig)
        => TimeSpan.FromSeconds(
            (double)httpClientConfig.TimeoutSeconds * (httpClientConfig.MaxRetryAttempts + 1)
            + MaxRetryAfter.TotalSeconds * httpClientConfig.MaxRetryAttempts
            + 5);

    // Computes the delay before a retry: honor Retry-After (relative delta or absolute date, capped)
    // when the server supplies it (e.g. on 429), otherwise fall back to jittered exponential backoff.
    // Internal for unit testing.
    internal static TimeSpan GetRetryDelay(DelegateResult<HttpResponseMessage> response, int retryAttempt)
    {
        var retryAfter = response.Result?.Headers.RetryAfter;

        if (retryAfter?.Delta is { } delta && delta > TimeSpan.Zero)
        {
            return Cap(delta);
        }

        if (retryAfter?.Date is { } date && date - DateTimeOffset.UtcNow is { } wait && wait > TimeSpan.Zero)
        {
            return Cap(wait);
        }

        // Jitter avoids synchronized retry storms across concurrent callers. The backoff is capped like
        // Retry-After: GetOverallTimeout budgets MaxRetryAfter per sleep, and an uncapped 2^n overflows
        // TimeSpan for large retry counts.
        return TimeSpan.FromSeconds(Math.Min(Math.Pow(2, retryAttempt) + Random.Shared.NextDouble(), MaxRetryAfter.TotalSeconds));

        static TimeSpan Cap(TimeSpan delay) => delay > MaxRetryAfter ? MaxRetryAfter : delay;
    }
}
