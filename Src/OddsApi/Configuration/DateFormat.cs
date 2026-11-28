namespace OddsApi;

/// <summary>
///     The format used for timestamps in API responses. The enum names map directly (lower-cased) to the API's
///     <c>dateFormat</c> query values.
/// </summary>
public enum DateFormat
{
    /// <summary>
    ///     ISO 8601 timestamps (the API default).
    /// </summary>
    Iso,

    /// <summary>
    ///     Unix epoch seconds.
    /// </summary>
    Unix
}
