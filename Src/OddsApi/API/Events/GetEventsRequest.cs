namespace OddsApi;

/// <summary>
///     Parameters for the events endpoint.
/// </summary>
public sealed class GetEventsRequest
{
    /// <summary>
    ///     Gets or sets the sport key (from the sports endpoint).
    /// </summary>
    /// <remarks>Required.</remarks>
    public required string Sport { get; set; }

    /// <summary>
    ///     Gets or sets the date format for timestamps (default ISO).
    /// </summary>
    /// <remarks>Optional.</remarks>
    public DateFormat? DateFormat { get; set; }

    /// <summary>
    ///     Gets or sets the comma-delimited event ids to filter to specific games.
    /// </summary>
    /// <remarks>Optional.</remarks>
    public string? EventIds { get; set; }

    /// <summary>
    ///     Gets or sets the timestamp (sent as ISO 8601 UTC at second precision) for the start time of games to include.
    /// </summary>
    /// <remarks>Optional.</remarks>
    public DateTimeOffset? CommenceTimeFrom { get; set; }

    /// <summary>
    ///     Gets or sets the timestamp (sent as ISO 8601 UTC at second precision) for the end time of games to include.
    /// </summary>
    /// <remarks>Optional.</remarks>
    public DateTimeOffset? CommenceTimeTo { get; set; }

    /// <summary>
    ///     Gets or sets whether to include rotation numbers.
    /// </summary>
    /// <remarks>Optional.</remarks>
    public bool? IncludeRotationNumbers { get; set; }
}
