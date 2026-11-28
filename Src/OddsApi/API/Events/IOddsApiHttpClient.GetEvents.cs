namespace OddsApi;

public partial interface IOddsApiHttpClient
{
    /// <summary>
    ///     Asynchronously retrieves the upcoming and live games (without odds) for a given sport.
    /// </summary>
    /// <param name="request">The request containing the sport and optional filters. Cannot be null.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A task whose result contains the list of events.</returns>
    Task<GetEventsResponse> GetEventsAsync(GetEventsRequest request, CancellationToken cancellationToken = default);
}
