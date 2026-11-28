namespace OddsApi;

public partial interface IOddsApiHttpClient
{
    /// <summary>
    ///     Asynchronously retrieves the list of available sports.
    /// </summary>
    /// <param name="request">The request, optionally including out-of-season sports. Cannot be null.</param>
    /// <param name="cancellationToken">A token to monitor for cancellation requests.</param>
    /// <returns>A task whose result contains the list of sports.</returns>
    Task<GetSportsResponse> GetSportsAsync(GetSportsRequest request, CancellationToken cancellationToken = default);
}
