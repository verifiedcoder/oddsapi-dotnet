namespace OddsApi;

internal static partial class Endpoint
{
    /// <summary>
    ///     Routes for the scores endpoint.
    /// </summary>
    public static class Scores
    {
        /// <summary>
        ///     The scores route (<c>{0}</c> = sport key). See
        ///     <see href="https://the-odds-api.com/liveapi/guides/v4/#get-scores">GET scores</see>.
        /// </summary>
        public const string GetScores = "v4/sports/{0}/scores";
    }
}
