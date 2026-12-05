using System.Globalization;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Text.RegularExpressions;

namespace GitServerApi.Contracts;

/// <summary>Reads ISO 8601 timestamps that include an explicit UTC offset.</summary>
public sealed class ExplicitOffsetDateTimeJsonConverter : JsonConverter<DateTimeOffset>
{
    private static readonly Regex OffsetTimestampPattern = new(
        @"^\d{4}-\d{2}-\d{2}T\d{2}:\d{2}(?::\d{2}(?:\.\d{1,7})?)?(?:Z|[+-]\d{2}:\d{2})$",
        RegexOptions.CultureInvariant | RegexOptions.IgnoreCase);

    /// <inheritdoc />
    public override DateTimeOffset Read(
        ref Utf8JsonReader reader,
        Type typeToConvert,
        JsonSerializerOptions options)
    {
        if (reader.TokenType != JsonTokenType.String)
        {
            throw new JsonException("Due date must be a timestamp string with an explicit UTC offset.");
        }

        var value = reader.GetString();
        if (value is null
            || !OffsetTimestampPattern.IsMatch(value)
            || !DateTimeOffset.TryParse(
                value,
                CultureInfo.InvariantCulture,
                DateTimeStyles.None,
                out var dueDate))
        {
            throw new JsonException("Due date must be a valid ISO 8601 timestamp with an explicit UTC offset.");
        }

        return dueDate;
    }

    /// <inheritdoc />
    public override void Write(
        Utf8JsonWriter writer,
        DateTimeOffset value,
        JsonSerializerOptions options)
    {
        writer.WriteStringValue(value.ToString("O", CultureInfo.InvariantCulture));
    }
}
