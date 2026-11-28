namespace OddsApi;

/// <summary>
///     Parameters for the historical odds endpoint.
/// </summary>
public sealed class GetHistoricalOddsRequest
{
    /// <summary>
    ///     Gets or sets the sport key (from the sports endpoint).
    /// </summary>
    /// <remarks>Required.</remarks>
    public required string Sport { get; set; }

    /// <summary>
    ///     Gets or sets the comma-delimited region(s): <c>us</c>, <c>us2</c>, <c>uk</c>, <c>au</c>, <c>eu</c>.
    /// </summary>
    /// <remarks>Required.</remarks>
    public required string Regions { get; set; }

    /// <summary>
    ///     Gets or sets the comma-delimited markets (e.g. <c>h2h</c>, <c>spreads</c>, <c>totals</c>).
    /// </summary>
    /// <remarks>Required.</remarks>
    public required string Markets { get; set; }

    /// <summary>
    ///     Gets or sets the timestamp of the snapshot to return, sent as ISO 8601 UTC at second precision (closest available
    ///     at or before this time).
    /// </summary>
    /// <remarks>Required.</remarks>
    public required DateTimeOffset Date { get; set; }

    /// <summary>
    ///     Gets or sets the date format for timestamps (default ISO).
    /// </summary>
    /// <remarks>Optional.</remarks>
    public DateFormat? DateFormat { get; set; }

    /// <summary>
    ///     Gets or sets the odds format (default decimal).
    /// </summary>
    /// <remarks>Optional.</remarks>
    public OddsFormat? OddsFormat { get; set; }

    /// <summary>
    ///     Gets or sets the comma-delimited event ids to filter to specific games.
    /// </summary>
    /// <remarks>Optional.</remarks>
    public string? EventIds { get; set; }

    /// <summary>
    ///     Gets or sets the comma-delimited bookmaker keys. Takes priority over regions when supplied.
    /// </summary>
    /// <remarks>Optional.</remarks>
    public string? Bookmakers { get; set; }

    /// <summary>
    ///     Gets or sets the timestamp (sent as ISO 8601 UTC at second precision) for filtering games commencing at or after
    ///     this time.
    /// </summary>
    /// <remarks>Optional.</remarks>
    public DateTimeOffset? CommenceTimeFrom { get; set; }

    /// <summary>
    ///     Gets or sets the timestamp (sent as ISO 8601 UTC at second precision) for filtering games commencing at or before
    ///     this time.
    /// </summary>
    /// <remarks>Optional.</remarks>
    public DateTimeOffset? CommenceTimeTo { get; set; }

    /// <summary>
    ///     Gets or sets whether to include bookmaker/market/outcome links.
    /// </summary>
    /// <remarks>Optional.</remarks>
    public bool? IncludeLinks { get; set; }

    /// <summary>
    ///     Gets or sets whether to include bookmaker source ids (sids).
    /// </summary>
    /// <remarks>Optional.</remarks>
    public bool? IncludeSids { get; set; }

    /// <summary>
    ///     Gets or sets whether to include bet limits.
    /// </summary>
    /// <remarks>Optional.</remarks>
    public bool? IncludeBetLimits { get; set; }
}
