namespace OddsApi;

public partial interface IOddsApiHttpClient
{
    /// <summary>
    ///     Asynchronously retrieves odds for the upcoming and live games of a given sport.
    /// </summary>
    /// <param name="request">The request containing the sport, regions and optional filters. Cannot be null.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A task whose result contains the list of events with their bookmaker odds.</returns>
    Task<GetOddsResponse> GetOddsAsync(GetOddsRequest request, CancellationToken cancellationToken = default);
}
