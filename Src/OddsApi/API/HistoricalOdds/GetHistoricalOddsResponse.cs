using OddsApi.DTOs;

namespace OddsApi;

/// <summary>
///     The response from the historical odds endpoint: a point-in-time snapshot of events and their odds.
/// </summary>
public class GetHistoricalOddsResponse(HistoricalSnapshot<IReadOnlyList<SportingEvent>> snapshot, IReadOnlyDictionary<string, IEnumerable<string>>? headers = null) : OddsApiResponse(headers)
{
    /// <summary>
    ///     The timestamp of this snapshot.
    /// </summary>
    public DateTimeOffset? Timestamp { get; init; } = snapshot.Timestamp;

    /// <summary>
    ///     The timestamp of the preceding snapshot, if any.
    /// </summary>
    public DateTimeOffset? PreviousTimestamp { get; init; } = snapshot.PreviousTimestamp;

    /// <summary>
    ///     The timestamp of the following snapshot, if any.
    /// </summary>
    public DateTimeOffset? NextTimestamp { get; init; } = snapshot.NextTimestamp;

    /// <summary>
    ///     The events and their bookmaker odds at the snapshot time.
    /// </summary>
    public IReadOnlyList<SportingEvent>? Data { get; init; } = snapshot.Data;
}
