namespace OddsApi;

/// <summary>
///     Parameters for the event markets endpoint.
/// </summary>
public sealed class GetEventMarketsRequest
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
    ///     Gets or sets the comma-delimited region(s): <c>us</c>, <c>us2</c>, <c>uk</c>, <c>au</c>, <c>eu</c>.
    /// </summary>
    /// <remarks>Required.</remarks>
    public required string Regions { get; set; }

    /// <summary>
    ///     Gets or sets the comma-delimited bookmaker keys. Takes priority over regions when supplied.
    /// </summary>
    /// <remarks>Optional.</remarks>
    public string? Bookmakers { get; set; }

    /// <summary>
    ///     Gets or sets the date format for timestamps (default ISO).
    /// </summary>
    /// <remarks>Optional.</remarks>
    public DateFormat? DateFormat { get; set; }
}
