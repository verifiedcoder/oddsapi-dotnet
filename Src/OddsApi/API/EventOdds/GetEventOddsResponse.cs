using OddsApi.DTOs;

namespace OddsApi;

/// <summary>
///     The response from the event odds endpoint.
/// </summary>
public class GetEventOddsResponse(SportingEvent data, IReadOnlyDictionary<string, IEnumerable<string>>? headers = null) : OddsApiResponse(headers)
{
    /// <summary>
    ///     The event and its bookmaker odds.
    /// </summary>
    public SportingEvent Data { get; init; } = data;
}
