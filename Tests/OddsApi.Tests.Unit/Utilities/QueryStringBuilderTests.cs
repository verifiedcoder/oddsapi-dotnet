using OddsApi.Utilities;

namespace OddsApi.Tests.Unit.Utilities;

public sealed class QueryStringBuilderTests
{
    [Fact]
    public void Append_ToUriWithoutQuery_UsesQuestionMark()
        => QueryStringBuilder.Append("v4/sports", "all", "true").ShouldBe("v4/sports?all=true");

    [Fact]
    public void Append_ToUriWithExistingQuery_UsesAmpersand()
        => QueryStringBuilder.Append("v4/sports?all=true", "dateFormat", "iso").ShouldBe("v4/sports?all=true&dateFormat=iso");

    [Fact]
    public void Append_SkipsNullValues()
        => QueryStringBuilder.Append("v4/sports", new Dictionary<string, string?> { ["a"] = null, ["b"] = "2" })
                             .ShouldBe("v4/sports?b=2");

    [Fact]
    public void Append_UrlEncodesKeysAndValues()
        => QueryStringBuilder.Append("v4/sports", "regions", "us,uk").ShouldBe("v4/sports?regions=us%2Cuk");

    [Fact]
    public void Append_WithNoParameters_ReturnsUriUnchanged()
        => QueryStringBuilder.Append("v4/sports", new Dictionary<string, string?>()).ShouldBe("v4/sports");
}
