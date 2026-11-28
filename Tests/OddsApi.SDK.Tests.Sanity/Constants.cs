namespace OddsApi.SDK.Tests.Sanity;

internal static class Constants
{
    public const string SanityTests = "OddsApiSanityTests";

    /// <summary>
    ///     The sport the recorded fixtures were captured for (in season at capture time). Keep test requests
    ///     and fixture content aligned when re-capturing.
    /// </summary>
    public const string Sport = "baseball_mlb";

    /// <summary>
    ///     Sentinel sport key: historical requests for it replay the recorded live free-plan 401 fixture so
    ///     the plan-restriction error path stays covered.
    /// </summary>
    public const string FreePlanSport = "free-plan-probe";
}
