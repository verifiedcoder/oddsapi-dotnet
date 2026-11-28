namespace OddsApi;

internal static partial class Endpoint
{
    /// <summary>
    ///     Routes for the event odds endpoint.
    /// </summary>
    public static class EventOdds
    {
        /// <summary>
        ///     The event odds route (<c>{0}</c> = sport key, <c>{1}</c> = event id). See
        ///     <see href="https://the-odds-api.com/liveapi/guides/v4/#get-event-odds">GET event odds</see>.
        /// </summary>
        public const string GetEventOdds = "v4/sports/{0}/events/{1}/odds";
    }
}
