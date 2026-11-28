namespace OddsApi;

internal static partial class Endpoint
{
    /// <summary>
    ///     Routes for the events endpoint.
    /// </summary>
    public static class Events
    {
        /// <summary>
        ///     The events route (<c>{0}</c> = sport key). See
        ///     <see href="https://the-odds-api.com/liveapi/guides/v4/#get-events">GET events</see>.
        /// </summary>
        public const string GetEvents = "v4/sports/{0}/events";
    }
}
