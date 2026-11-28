namespace OddsApi.SDK.Tests.Sanity.Setup;

[Collection(Constants.SanityTests)]
public abstract class IntegrationTestBase(OddsApiTestFixture fixture, ITestOutputHelper logger)
{
    // Used to skip sanity tests on a free-tier key rather than fail them.
    private const string HistoricalPlanRestrictionErrorCode = "HISTORICAL_UNAVAILABLE_ON_FREE_USAGE_PLAN";

    protected ITestOutputHelper Logger { get; } = logger;

    protected IOddsApiHttpClient Client => fixture.Client;

    protected async Task<TResponse?> ExecuteClientRequestAsync<TRequest, TResponse>(
        TRequest request,
        Func<TRequest, CancellationToken, Task<TResponse>> clientMethod,
        CancellationToken cancellationToken = default)
    {
        TResponse? response = default;

        try
        {
            response = await clientMethod(request, cancellationToken);
        }
        catch (OddsApiException oddsApiException)
        {
            LogException(oddsApiException);

            Assert.Fail("An error occurred while executing the client request. Check the log output for details.");
        }

        return response;
    }

    /// <summary>
    ///     Executes a client request like <see cref="ExecuteClientRequestAsync{TRequest, TResponse}" />, but
    ///     if the API rejects the call because the subscription does not include historical data, the test is
    ///     skipped (via <see cref="Assert.SkipWhen" />) instead of failing.
    /// </summary>
    protected async Task<TResponse?> ExecuteSkippableClientRequestAsync<TRequest, TResponse>(
        TRequest request,
        Func<TRequest, CancellationToken, Task<TResponse>> clientMethod,
        CancellationToken cancellationToken = default)
    {
        TResponse? response = default;

        try
        {
            response = await clientMethod(request, cancellationToken);
        }
        catch (OddsApiException oddsApiException)
        {
            LogException(oddsApiException);

            Assert.SkipWhen(
                oddsApiException.ResponseText?.Contains(HistoricalPlanRestrictionErrorCode, StringComparison.OrdinalIgnoreCase) == true,
                "Historical data is only available on paid usage plans; skipping on this API key.");

            Assert.Fail("An error occurred while executing the client request. Check the log output for details.");
        }

        return response;
    }

    private void LogException(OddsApiException oddsApiException)
    {
        Logger.WriteLine("Status Code: {0}", oddsApiException.StatusCode);
        Logger.WriteLine("Message: {0}", oddsApiException.Message);

        if (oddsApiException.Headers is not null)
        {
            foreach (var header in oddsApiException.Headers)
            {
                Logger.WriteLine("Header: {0} - {1}", header.Key, header.Value);
            }
        }

        Logger.WriteLine($"Response Text: {oddsApiException.ResponseText}");
    }
}
