using OddsApi.Utilities;

namespace OddsApi.Tests.Unit.Utilities;

public sealed class PathSegmentBuilderTests
{
    [Fact]
    public void Required_WithPlainValue_ReturnsValue()
        => PathSegmentBuilder.Required("baseball_mlb", "Sport").ShouldBe("baseball_mlb");

    [Fact]
    public void Required_EscapesPathBreakingCharacters()
        => PathSegmentBuilder.Required("../secrets?x=1", "Sport").ShouldBe("..%2Fsecrets%3Fx%3D1");

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Required_WithMissingValue_Throws(string? value)
        => Should.Throw<ArgumentException>(() => PathSegmentBuilder.Required(value!, "Sport"));
}
