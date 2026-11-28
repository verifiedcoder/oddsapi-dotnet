namespace OddsApi;

/// <summary>
///     Parameters for the scores endpoint.
/// </summary>
public sealed class GetScoresRequest
{
    /// <summary>Required. The sport key (from the sports endpoint).</summary>
    public required string Sport { get; set; }

    /// <summary>
    ///     Gets or sets the number of days (1-3) in the past to include completed games. Live and upcoming games are always
    ///     returned; omitting this returns only those.
    /// </summary>
    /// <remarks>Optional.</remarks>
    public int? DaysFrom { get; set; }

    /// <summary>
    ///     Gets or sets the date format for timestamps (default ISO).
    /// </summary>
    /// <remarks>Optional.</remarks>
    public DateFormat? DateFormat { get; set; }

    /// <summary>
    ///     Gets or sets the comma-delimited event identifiers to filter to specific games.
    /// </summary>
    /// <remarks>Optional.</remarks>
    public string? EventIds { get; set; }
}
