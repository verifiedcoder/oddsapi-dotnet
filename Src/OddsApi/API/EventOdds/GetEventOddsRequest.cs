namespace OddsApi;

/// <summary>
///     Parameters for the event odds endpoint.
/// </summary>
public sealed class GetEventOddsRequest
{
    /// <summary>
    ///     Gets or sets the sport key (from the sports endpoint).
    /// </summary>
    /// <remarks>Required.</remarks>
    public required string Sport { get; set; }

    /// <summary>
    ///     Gets or sets the event id (from the events endpoint).
    /// </summary>
    /// <remarks>Required.</remarks>
    public required string EventId { get; set; }

    /// <summary>
    ///     Gets or sets the regions. Regions are comma-delimited: <c>us</c>, <c>us2</c>, <c>uk</c>, <c>au</c>, <c>eu</c>.
    /// </summary>
    /// <remarks>Required.</remarks>
    public required string Regions { get; set; }

    /// <summary>
    ///     Gets or sets the markets. Markets are comma-delimited (e.g. <c>h2h</c>, <c>spreads</c>, <c>totals</c>, player
    ///     props).
    /// </summary>
    /// <remarks>Required.</remarks>
    public required string Markets { get; set; }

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
    ///     Gets or sets the bookmaker keys. Takes priority over regions when supplied.
    /// </summary>
    /// <remarks>Optional.</remarks>
    public string? Bookmakers { get; set; }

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

    /// <summary>
    ///     Gets or sets whether to include multipliers (for US DFS sites).
    /// </summary>
    /// <remarks>Optional.</remarks>
    public bool? IncludeMultipliers { get; set; }
}
