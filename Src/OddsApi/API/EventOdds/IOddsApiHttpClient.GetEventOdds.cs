namespace OddsApi;

public partial interface IOddsApiHttpClient
{
    /// <summary>
    ///     Asynchronously retrieves the odds for a single event, including additional markets (e.g. player props) not
    ///     available on the bulk odds endpoint.
    /// </summary>
    /// <param name="request">The request containing the sport, event id, regions and markets. Cannot be null.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A task whose result contains the event with its bookmaker odds.</returns>
    Task<GetEventOddsResponse> GetEventOddsAsync(GetEventOddsRequest request, CancellationToken cancellationToken = default);
}
