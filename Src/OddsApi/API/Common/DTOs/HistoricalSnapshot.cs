namespace OddsApi.DTOs;

/// <summary>
///     The envelope returned by the historical endpoints. <typeparamref name="T" /> is the shape of <see cref="Data" />, a
///     list of events for the historical odds/events endpoints, or a single event for the historical event odds endpoint.
/// </summary>
/// <typeparam name="T">The type of the snapshot payload.</typeparam>
public class HistoricalSnapshot<T>
{
    /// <summary>
    ///     Gets or sets the timestamp of the returned snapshot (the closest available at or before the requested date).
    /// </summary>
    [JsonPropertyName("timestamp")]
    public DateTimeOffset? Timestamp { get; set; }

    /// <summary>
    ///     Gets or sets the timestamp of the preceding snapshot, if any.
    /// </summary>
    [JsonPropertyName("previous_timestamp")]
    public DateTimeOffset? PreviousTimestamp { get; set; }

    /// <summary>
    ///     Gets or sets the timestamp of the following snapshot, if any.
    /// </summary>
    [JsonPropertyName("next_timestamp")]
    public DateTimeOffset? NextTimestamp { get; set; }

    /// <summary>
    ///     Gets or sets the snapshot payload.
    /// </summary>
    [JsonPropertyName("data")]
    public T? Data { get; set; }
}
