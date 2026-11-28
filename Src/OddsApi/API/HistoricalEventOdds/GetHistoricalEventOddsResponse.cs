using OddsApi.DTOs;

namespace OddsApi;

/// <summary>
///     The response from the historical event odds endpoint: a point-in-time snapshot of a single event's odds.
/// </summary>
public class GetHistoricalEventOddsResponse(HistoricalSnapshot<SportingEvent> snapshot, IReadOnlyDictionary<string, IEnumerable<string>>? headers = null) : OddsApiResponse(headers)
{
    /// <summary>
    ///     Gets the timestamp of this snapshot.
    /// </summary>
    public DateTimeOffset? Timestamp { get; init; } = snapshot.Timestamp;

    /// <summary>
    ///     Gets the timestamp of the preceding snapshot, if any.
    /// </summary>
    public DateTimeOffset? PreviousTimestamp { get; init; } = snapshot.PreviousTimestamp;

    /// <summary>
    ///     Gets the timestamp of the following snapshot, if any.
    /// </summary>
    public DateTimeOffset? NextTimestamp { get; init; } = snapshot.NextTimestamp;

    /// <summary>
    ///     Gets the event and its bookmaker odds at the snapshot time.
    /// </summary>
    public SportingEvent? Data { get; init; } = snapshot.Data;
}
