namespace OddsApi;

internal static partial class Endpoint
{
    /// <summary>
    ///     Routes for the odds endpoint.
    /// </summary>
    public static class Odds
    {
        /// <summary>
        ///     The odds route (<c>{0}</c> = sport key). See
        ///     <see href="https://the-odds-api.com/liveapi/guides/v4/#get-odds">GET odds</see>.
        /// </summary>
        public const string GetOdds = "v4/sports/{0}/odds";
    }
}
