using OddsApi.Serialization;
using System.Text.Json;

namespace OddsApi.Tests.Unit.Serialization;

public sealed class FlexibleDateTimeOffsetConverterTests
{
    private static readonly JsonSerializerOptions Options = new()
    {
        Converters = { new FlexibleDateTimeOffsetConverter() }
    };

    [Fact]
    public void Read_IsoString_ReturnsUtcInstant()
        => JsonSerializer.Deserialize<DateTimeOffset>("\"2023-11-29T22:40:00Z\"", Options)
                         .ShouldBe(new DateTimeOffset(2023, 11, 29, 22, 40, 0, TimeSpan.Zero));

    [Fact]
    public void Read_UnixSecondsNumber_ReturnsInstant()
        => JsonSerializer.Deserialize<DateTimeOffset>("1700000000", Options)
                         .ShouldBe(DateTimeOffset.FromUnixTimeSeconds(1700000000));

    [Fact]
    public void Read_UnixSecondsString_ReturnsInstant()
        => JsonSerializer.Deserialize<DateTimeOffset>("\"1700000000\"", Options)
                         .ShouldBe(DateTimeOffset.FromUnixTimeSeconds(1700000000));

    [Fact]
    public void Read_FractionalUnixSeconds_PreservesSubSecondPrecision()
        => JsonSerializer.Deserialize<DateTimeOffset>("1700000000.5", Options)
                         .ShouldBe(DateTimeOffset.FromUnixTimeSeconds(1700000000).AddMilliseconds(500));

    [Fact]
    public void Read_NullForNullableProperty_ReturnsNull()
        => JsonSerializer.Deserialize<DateTimeOffset?>("null", Options).ShouldBeNull();

    [Theory]
    [InlineData("\"\"")]
    [InlineData("\"   \"")]
    [InlineData("\"not-a-date\"")]
    [InlineData("true")]
    [InlineData("99999999999999999")]
    [InlineData("\"99999999999999999\"")]
    public void Read_UnparseableToken_ThrowsJsonException(string json)
        => Should.Throw<JsonException>(() => JsonSerializer.Deserialize<DateTimeOffset>(json, Options));

    [Fact]
    public void Write_ProducesRoundTrippableIsoString()
    {
        // Arrange
        var value = new DateTimeOffset(2023, 11, 29, 22, 40, 0, TimeSpan.Zero);

        // Act
        var json = JsonSerializer.Serialize(value, Options);

        // Assert
        JsonSerializer.Deserialize<DateTimeOffset>(json, Options).ShouldBe(value);
    }
}
