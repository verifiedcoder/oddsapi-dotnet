namespace OddsApi;

internal static partial class Endpoint
{
    /// <summary>
    ///     Routes for the participants endpoint.
    /// </summary>
    public static class Participants
    {
        /// <summary>
        ///     The participants route (<c>{0}</c> = sport key). See
        ///     <see href="https://the-odds-api.com/liveapi/guides/v4/#get-participants">GET participants</see>.
        /// </summary>
        public const string GetParticipants = "v4/sports/{0}/participants";
    }
}
