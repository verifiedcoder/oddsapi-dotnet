using OddsApi.DTOs;

namespace OddsApi;

/// <summary>
///     The response from the odds endpoint.
/// </summary>
public class GetOddsResponse(IReadOnlyList<SportingEvent> data, IReadOnlyDictionary<string, IEnumerable<string>>? headers = null) : OddsApiResponse(headers)
{
    /// <summary>
    ///     The events and their bookmaker odds.
    /// </summary>
    public IReadOnlyList<SportingEvent> Data { get; init; } = data;
}
