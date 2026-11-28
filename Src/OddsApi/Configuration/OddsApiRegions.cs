namespace OddsApi;

/// <summary>
///     Well-known region codes for the <c>regions</c> parameter. Combine multiple with a comma (e.g.
///     <c>$&quot;{OddsApiRegions.Us},{OddsApiRegions.Uk}&quot;</c>). Any region the API accepts can also be passed as a
///     raw string.
/// </summary>
public static class OddsApiRegions
{
    /// <summary>
    ///     United States (<c>us</c>).
    /// </summary>
    public const string Us = "us";

    /// <summary>
    ///     United States, additional bookmakers (<c>us2</c>).
    /// </summary>
    public const string Us2 = "us2";

    /// <summary>
    ///     United Kingdom (<c>uk</c>).
    /// </summary>
    public const string Uk = "uk";

    /// <summary>
    ///     Australia (<c>au</c>).
    /// </summary>
    public const string Au = "au";

    /// <summary>
    ///     Europe (<c>eu</c>).
    /// </summary>
    public const string Eu = "eu";
}
