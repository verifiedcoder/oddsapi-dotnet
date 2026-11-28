using OddsApi.SDK.Tests.Sanity.Setup;

namespace OddsApi.SDK.Tests.Sanity.HistoricalOdds;

[Collection(Constants.SanityTests)]
public sealed class HistoricalPlanRestrictionTests(OddsApiTestFixture fixture, ITestOutputHelper logger) : IntegrationTestBase(fixture, logger)
{
    // Replays the real free-plan 401 recorded from the live API, proving the typed error surface
    // (StatusCode, ErrorCode, ResponseText) that the skippable-test logic keys off.
    [Fact]
    public async Task FreePlanHistoricalRequestSurfacesTypedError()
    {
        // Arrange
        var request = new GetHistoricalOddsRequest
        {
            Sport = Constants.FreePlanSport,
            Regions = "us",
            Markets = "h2h",
            Date = new DateTimeOffset(2023, 11, 29, 22, 42, 0, TimeSpan.Zero)
        };

        // Act
        var exception = await Should.ThrowAsync<OddsApiException>(() => Client.GetHistoricalOddsAsync(request, TestContext.Current.CancellationToken));

        // Assert
        exception.StatusCode.ShouldBe(401);
        exception.ErrorCode.ShouldBe("HISTORICAL_UNAVAILABLE_ON_FREE_USAGE_PLAN");
        exception.ResponseText.ShouldNotBeNull();
        exception.ResponseText.ShouldContain("HISTORICAL_UNAVAILABLE_ON_FREE_USAGE_PLAN");
    }
}
