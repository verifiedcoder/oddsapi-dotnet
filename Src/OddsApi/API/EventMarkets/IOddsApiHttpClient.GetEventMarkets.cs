namespace OddsApi;

public partial interface IOddsApiHttpClient
{
    /// <summary>
    ///     Asynchronously retrieves the list of available markets for a single event (without outcomes). Useful for
    ///     discovering which markets can be queried via the event odds endpoint.
    /// </summary>
    /// <param name="request">The request containing the sport, event id and regions. Cannot be null.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A task whose result contains the event and its bookmakers' available markets.</returns>
    Task<GetEventMarketsResponse> GetEventMarketsAsync(GetEventMarketsRequest request, CancellationToken cancellationToken = default);
}
