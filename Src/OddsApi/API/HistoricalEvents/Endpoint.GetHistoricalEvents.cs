namespace OddsApi;

internal static partial class Endpoint
{
    /// <summary>
    ///     Routes for the historical events endpoint.
    /// </summary>
    public static class HistoricalEvents
    {
        /// <summary>
        ///     The historical events route (<c>{0}</c> = sport key). See
        ///     <see href="https://the-odds-api.com/liveapi/guides/v4/#get-historical-events">GET historical events</see>.
        /// </summary>
        public const string GetHistoricalEvents = "v4/historical/sports/{0}/events";
    }
}
