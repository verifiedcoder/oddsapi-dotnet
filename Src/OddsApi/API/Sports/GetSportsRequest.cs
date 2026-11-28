namespace OddsApi;

/// <summary>
///     Parameters for the sports endpoint.
/// </summary>
public sealed class GetSportsRequest
{
    /// <summary>
    ///     When <c>true</c>, return both in- and out-of-season sports.
    /// </summary>
    /// <remarks>Optional.</remarks>
    public bool All { get; set; }
}
