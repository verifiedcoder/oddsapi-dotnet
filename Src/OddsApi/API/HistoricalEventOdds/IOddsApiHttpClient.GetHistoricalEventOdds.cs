namespace OddsApi;

public partial interface IOddsApiHttpClient
{
    /// <summary>
    ///     Asynchronously retrieves a historical snapshot of the odds for a single event at (or before)
    ///     a point in time, including additional markets not available on the bulk historical odds endpoint.
    /// </summary>
    /// <param name="request">The request containing the sport, event id, regions, markets and snapshot date. Cannot be null.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A task whose result contains the snapshot envelope with the event and its odds.</returns>
    Task<GetHistoricalEventOddsResponse> GetHistoricalEventOddsAsync(GetHistoricalEventOddsRequest request, CancellationToken cancellationToken = default);
}
