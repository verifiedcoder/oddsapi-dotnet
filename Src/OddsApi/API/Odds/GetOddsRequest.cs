namespace OddsApi;

/// <summary>
///     Parameters for the odds endpoint.
/// </summary>
public sealed class GetOddsRequest
{
    /// <summary>
    ///     Gets or sets the sport key (from the sports endpoint), or <c>upcoming</c> for the next games across all sports.
    /// </summary>
    /// <remarks>Required.</remarks>
    public required string Sport { get; set; }

    /// <summary>
    ///     Gets or sets the comma-delimited region(s): <c>us</c>, <c>us2</c>, <c>uk</c>, <c>au</c>, <c>eu</c>.
    /// </summary>
    /// <remarks>Required.</remarks>
    public required string Regions { get; set; }

    /// <summary>
    ///     Gets or sets the comma-delimited markets (e.g. <c>h2h</c>, <c>spreads</c>, <c>totals</c>, <c>outrights</c>).
    ///     Defaults to <c>h2h</c>.
    /// </summary>
    /// <remarks>Optional.</remarks>
    public string? Markets { get; set; }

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
    ///     Gets or sets the filter to games commencing at or after this timestamp (sent to the API as ISO 8601 UTC at second
    ///     precision).
    /// </summary>
    /// <remarks>Optional.</remarks>
    public DateTimeOffset? CommenceTimeFrom { get; set; }

    /// <summary>
    ///     Gets or sets the filter to games commencing at or before this timestamp (sent to the API as ISO 8601 UTC at second
    ///     precision).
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

    /// <summary>
    ///     Gets or sets whether to include rotation numbers.
    /// </summary>
    /// <remarks>Optional.</remarks>
    public bool? IncludeRotationNumbers { get; set; }
}
