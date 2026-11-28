using OddsApi.DTOs;

namespace OddsApi;

/// <summary>
///     The response from the event markets endpoint.
/// </summary>
public class GetEventMarketsResponse(SportingEvent data, IReadOnlyDictionary<string, IEnumerable<string>>? headers = null) : OddsApiResponse(headers)
{
    /// <summary>
    ///     The event and its bookmakers' available markets (without outcomes).
    /// </summary>
    public SportingEvent Data { get; init; } = data;
}
