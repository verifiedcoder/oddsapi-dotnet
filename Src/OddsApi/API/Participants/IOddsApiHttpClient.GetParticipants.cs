namespace OddsApi;

public partial interface IOddsApiHttpClient
{
    /// <summary>
    ///     Asynchronously retrieves the teams or players (participants) for a given sport.
    /// </summary>
    /// <param name="request">The request containing the sport. Cannot be null.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A task whose result contains the list of participants.</returns>
    Task<GetParticipantsResponse> GetParticipantsAsync(GetParticipantsRequest request, CancellationToken cancellationToken = default);
}
