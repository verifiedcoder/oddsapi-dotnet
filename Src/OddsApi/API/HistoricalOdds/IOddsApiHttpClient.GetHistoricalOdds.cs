namespace OddsApi;

public partial interface IOddsApiHttpClient
{
    /// <summary>
    ///     Asynchronously retrieves a historical snapshot of odds for a given sport at (or before) a point in time.
    /// </summary>
    /// <param name="request">The request containing the sport, regions, markets and snapshot date. Cannot be null.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A task whose result contains the snapshot envelope with the list of events.</returns>
    Task<GetHistoricalOddsResponse> GetHistoricalOddsAsync(GetHistoricalOddsRequest request, CancellationToken cancellationToken = default);
}
