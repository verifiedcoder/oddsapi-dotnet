namespace OddsApi;

/// <summary>
///     Common market keys for the <c>markets</c> parameter. This is not exhaustive, the API supports many additional
///     markets (e.g. player props), so <c>markets</c> remains a free-form string; these constants just cover the
///     frequently used core markets. Combine multiple with a comma.
/// </summary>
public static class OddsApiMarkets
{
    /// <summary>
    ///     Head-to-head / moneyline (<c>h2h</c>).
    /// </summary>
    public const string HeadToHead = "h2h";

    /// <summary>
    ///     Points spread / handicap (<c>spreads</c>).
    /// </summary>
    public const string Spreads = "spreads";

    /// <summary>
    ///     Over/under totals (<c>totals</c>).
    /// </summary>
    public const string Totals = "totals";

    /// <summary>
    ///     Outrights / futures (<c>outrights</c>).
    /// </summary>
    public const string Outrights = "outrights";

    /// <summary>
    ///     Head-to-head lay odds, for exchanges (<c>h2h_lay</c>).
    /// </summary>
    public const string HeadToHeadLay = "h2h_lay";

    /// <summary>
    ///     Outrights lay odds, for exchanges (<c>outrights_lay</c>).
    /// </summary>
    public const string OutrightsLay = "outrights_lay";
}
