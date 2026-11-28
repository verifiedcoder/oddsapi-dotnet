namespace OddsApi;

/// <summary>
///     Represents the result of an object response, encapsulating both the deserialized object and the raw response text.
/// </summary>
/// <typeparam name="T">The type of the object contained in the response.</typeparam>
internal readonly struct ObjectResponseResult<T>(T responseObject, string responseText)
{
    /// <summary>
    ///     Gets the deserialized object from the response.
    /// </summary>
    /// <remarks>
    ///     This property contains the object of type <typeparamref name="T" /> that was deserialized from the response.
    /// </remarks>
    public T Object { get; } = responseObject;

    /// <summary>
    ///     Gets the raw response text returned by the API.
    /// </summary>
    /// <remarks>
    ///     This property contains the unprocessed response text as received from the API,
    ///     which can be useful for debugging or logging purposes.
    /// </remarks>
    public string Text { get; } = responseText;
}
