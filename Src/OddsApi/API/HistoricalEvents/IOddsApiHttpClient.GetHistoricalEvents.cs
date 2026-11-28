namespace OddsApi;

public partial interface IOddsApiHttpClient
{
    /// <summary>
    ///     Asynchronously retrieves a historical snapshot of events (without odds) for a given sport
    ///     at (or before) a point in time.
    /// </summary>
    /// <param name="request">The request containing the sport and snapshot date. Cannot be null.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A task whose result contains the snapshot envelope with the list of events.</returns>
    Task<GetHistoricalEventsResponse> GetHistoricalEventsAsync(GetHistoricalEventsRequest request, CancellationToken cancellationToken = default);
}
