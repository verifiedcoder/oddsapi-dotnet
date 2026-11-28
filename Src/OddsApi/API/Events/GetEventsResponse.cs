using OddsApi.DTOs;

namespace OddsApi;

/// <summary>
///     The response from the events endpoint.
/// </summary>
public class GetEventsResponse(IReadOnlyList<SportingEvent> data, IReadOnlyDictionary<string, IEnumerable<string>>? headers = null) : OddsApiResponse(headers)
{
    /// <summary>
    ///     Gets the upcoming and live events (without odds).
    /// </summary>
    public IReadOnlyList<SportingEvent> Data { get; init; } = data;
}
