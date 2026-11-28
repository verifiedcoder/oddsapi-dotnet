namespace OddsApi;

internal static partial class Endpoint
{
    /// <summary>
    ///     Routes for the historical odds endpoint.
    /// </summary>
    public static class HistoricalOdds
    {
        /// <summary>
        ///     The historical odds route (<c>{0}</c> = sport key). See
        ///     <see href="https://the-odds-api.com/liveapi/guides/v4/#get-historical-odds">GET historical odds</see>.
        /// </summary>
        public const string GetHistoricalOdds = "v4/historical/sports/{0}/odds";
    }
}
