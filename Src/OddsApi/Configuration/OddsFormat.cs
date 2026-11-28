namespace OddsApi;

/// <summary>
///     The format used for odds in API responses. The enum names map directly (lower-cased) to the API's <c>oddsFormat</c>
///     query values.
/// </summary>
public enum OddsFormat
{
    /// <summary>
    ///     Decimal odds (the API default).
    /// </summary>
    Decimal,

    /// <summary>
    ///     American (moneyline) odds.
    /// </summary>
    American
}
