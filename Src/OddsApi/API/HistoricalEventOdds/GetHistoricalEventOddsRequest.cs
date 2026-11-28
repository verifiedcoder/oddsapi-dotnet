namespace OddsApi;

/// <summary>
///     Parameters for the historical event odds endpoint.
/// </summary>
public sealed class GetHistoricalEventOddsRequest
{
    /// <summary>Required. The sport key (from the sports endpoint).</summary>
    public required string Sport { get; set; }

    /// <summary>Required. The historical event id (from the historical events endpoint).</summary>
    public required string EventId { get; set; }

    /// <summary>Required. Comma-delimited region(s): <c>us</c>, <c>us2</c>, <c>uk</c>, <c>au</c>, <c>eu</c>.</summary>
    public required string Regions { get; set; }

    /// <summary>Required. Comma-delimited markets (e.g. <c>h2h</c>, <c>spreads</c>, <c>totals</c>, player props).</summary>
    public required string Markets { get; set; }

    /// <summary>
    ///     Required. The timestamp of the snapshot (sent to the API as ISO 8601 UTC at second precision) to return
    ///     (closest available at or before this time).
    /// </summary>
    public required DateTimeOffset Date { get; set; }

    /// <summary>Optional. Date format for timestamps (default ISO).</summary>
    public DateFormat? DateFormat { get; set; }

    /// <summary>Optional. Odds format (default decimal).</summary>
    public OddsFormat? OddsFormat { get; set; }

    /// <summary>Optional. Comma-delimited bookmaker keys. Takes priority over regions when supplied.</summary>
    public string? Bookmakers { get; set; }

    /// <summary>Optional. Include bookmaker/market/outcome links when <c>true</c>.</summary>
    public bool? IncludeLinks { get; set; }

    /// <summary>Optional. Include bookmaker source ids (sids) when <c>true</c>.</summary>
    public bool? IncludeSids { get; set; }

    /// <summary>Optional. Include bet limits when <c>true</c>.</summary>
    public bool? IncludeBetLimits { get; set; }

    /// <summary>Optional. Include multipliers (for US DFS sites) when <c>true</c>.</summary>
    public bool? IncludeMultipliers { get; set; }
}
