namespace OddsApi;

public partial interface IOddsApiHttpClient
{
    /// <summary>
    ///     Asynchronously retrieves scores for live, completed and upcoming games of a given sport.
    /// </summary>
    /// <param name="request">The request containing the sport and optional filters. Cannot be null.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A task whose result contains the list of games and their scores.</returns>
    Task<GetScoresResponse> GetScoresAsync(GetScoresRequest request, CancellationToken cancellationToken = default);
}
