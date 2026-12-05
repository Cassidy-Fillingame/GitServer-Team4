using System.Text.Json;
using GitServerApi.Contracts;
using Xunit;

namespace GitServerApi.Tests;

public sealed class ExplicitOffsetDateTimeJsonConverterTests
{
    [Fact]
    public void Write_UsesRoundTripTimestampFormat()
    {
        var options = new JsonSerializerOptions();
        options.Converters.Add(new ExplicitOffsetDateTimeJsonConverter());
        var dueDate = DateTimeOffset.Parse("2026-12-18T17:00:00-05:00");

        var serialized = JsonSerializer.Serialize(dueDate, options);
        var deserialized = JsonSerializer.Deserialize<DateTimeOffset>(serialized, options);

        Assert.Equal(dueDate, deserialized);
        Assert.Equal(dueDate.Offset, deserialized.Offset);
    }
}
