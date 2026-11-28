namespace OddsApi;

internal static partial class Endpoint
{
    /// <summary>
    ///     Routes for the event markets endpoint.
    /// </summary>
    public static class EventMarkets
    {
        /// <summary>
        ///     The event markets route (<c>{0}</c> = sport key, <c>{1}</c> = event id). See
        ///     <see href="https://the-odds-api.com/liveapi/guides/v4/#get-event-markets">GET event markets</see>.
        /// </summary>
        public const string GetEventMarkets = "v4/sports/{0}/events/{1}/markets";
    }
}
