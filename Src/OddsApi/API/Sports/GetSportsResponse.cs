using OddsApi.DTOs;

namespace OddsApi;

/// <summary>
///     The response from the sports endpoint.
/// </summary>
public class GetSportsResponse(IReadOnlyList<Sport> data, IReadOnlyDictionary<string, IEnumerable<string>>? headers = null) : OddsApiResponse(headers)
{
    /// <summary>
    ///     Gets the available sports.
    /// </summary>
    public IReadOnlyList<Sport> Data { get; init; } = data;
}
