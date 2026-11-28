using OddsApi.Utilities;

namespace OddsApi.Tests.Unit.Utilities;

public sealed class UriSanitizerTests
{
    [Theory]
    [InlineData("https://api.the-odds-api.com/v4/sports?apiKey=secret123", "https://api.the-odds-api.com/v4/sports?apiKey=***")]
    [InlineData("https://api.the-odds-api.com/v4/sports?all=true&apiKey=secret123", "https://api.the-odds-api.com/v4/sports?all=true&apiKey=***")]
    [InlineData("https://api.the-odds-api.com/v4/sports?apikey=secret123&regions=us", "https://api.the-odds-api.com/v4/sports?apikey=***&regions=us")]
    [InlineData("https://api.the-odds-api.com/v4/sports", "https://api.the-odds-api.com/v4/sports")]
    public void MaskApiKey_MasksTheKeyValueOnly(string uri, string expected)
        => UriSanitizer.MaskApiKey(new Uri(uri)).ShouldBe(expected);

    [Fact]
    public void MaskApiKey_WithNullUri_ReturnsEmptyString()
        => UriSanitizer.MaskApiKey(null).ShouldBe("");
}
