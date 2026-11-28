namespace OddsApi;

internal static partial class Endpoint
{
    /// <summary>
    ///     Routes for the historical event odds endpoint.
    /// </summary>
    public static class HistoricalEventOdds
    {
        /// <summary>
        ///     The historical event odds route (<c>{0}</c> = sport key, <c>{1}</c> = event id). See
        ///     <see href="https://the-odds-api.com/liveapi/guides/v4/#get-historical-event-odds">GET historical event odds</see>.
        /// </summary>
        public const string GetHistoricalEventOdds = "v4/historical/sports/{0}/events/{1}/odds";
    }
}
