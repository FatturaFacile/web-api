// <copyright file="ArchiveValueCodec.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

#pragma warning disable IDE0010, IDE0046, IDE0066, IDISP004, S1067 // Plumbing: the switches are deliberately partial and the enumerators are plain structs.

using System.Globalization;
using System.Text.Json;

namespace FatturaFacile.Infrastructure.TenantBackups;

/// <summary>
/// Writes the values of the cells of a backup as JSON and reads them back with their type. Text, integers and booleans are plain
/// JSON; every other type is an object with one tag: "f" (floating point), "m" (decimal), "g" (GUID), "t" (date and time), "o" (date
/// and time with offset), "s" (time span), "d" (date), "n" (time), "b" (bytes in Base64) and "a" (array of text).
/// </summary>
public static class ArchiveValueCodec
{
    private const string RoundTrip = "O";

    /// <summary>Writes a value.</summary>
    /// <param name="writer">The writer.</param>
    /// <param name="value">The value read from the database; <see langword="null"/> and <see cref="DBNull"/> are null.</param>
    public static void Write(Utf8JsonWriter writer, object? value)
    {
        ArgumentNullException.ThrowIfNull(writer);
        switch (value)
        {
            case null or DBNull:
                writer.WriteNullValue();
                break;
            case string text:
                writer.WriteStringValue(text);
                break;
            case bool flag:
                writer.WriteBooleanValue(flag);
                break;
            case byte or sbyte or short or ushort or int or uint or long:
                writer.WriteNumberValue(Convert.ToInt64(value, CultureInfo.InvariantCulture));
                break;
            case ulong big:
                writer.WriteNumberValue(big);
                break;
            case float or double:
                Tagged(writer, "f", Convert.ToDouble(value, CultureInfo.InvariantCulture).ToString("R", CultureInfo.InvariantCulture));
                break;
            case decimal money:
                Tagged(writer, "m", money.ToString(CultureInfo.InvariantCulture));
                break;
            case Guid guid:
                Tagged(writer, "g", guid.ToString("D"));
                break;
            case DateTime moment:
                Tagged(writer, "t", moment.ToString(RoundTrip, CultureInfo.InvariantCulture));
                break;
            case DateTimeOffset offset:
                Tagged(writer, "o", offset.ToString(RoundTrip, CultureInfo.InvariantCulture));
                break;
            case TimeSpan span:
                Tagged(writer, "s", span.ToString("c", CultureInfo.InvariantCulture));
                break;
            case DateOnly day:
                Tagged(writer, "d", day.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
                break;
            case TimeOnly time:
                Tagged(writer, "n", time.ToString(RoundTrip, CultureInfo.InvariantCulture));
                break;
            case byte[] bytes:
                Tagged(writer, "b", Convert.ToBase64String(bytes));
                break;
            case string[] texts:
                writer.WriteStartObject();
                writer.WritePropertyName("a");
                writer.WriteStartArray();
                foreach (var item in texts)
                {
                    writer.WriteStringValue(item);
                }

                writer.WriteEndArray();
                writer.WriteEndObject();
                break;
            default:
                writer.WriteStringValue(Convert.ToString(value, CultureInfo.InvariantCulture));
                break;
        }
    }

    /// <summary>Reads a value.</summary>
    /// <param name="element">The JSON value.</param>
    /// <returns>The value as a database parameter takes it; <see cref="DBNull"/> for null.</returns>
    /// <exception cref="JsonException">The value is not one the codec wrote.</exception>
    public static object Read(JsonElement element)
    {
        switch (element.ValueKind)
        {
            case JsonValueKind.Null:
                return DBNull.Value;
            case JsonValueKind.String:
                return element.GetString()!;
            case JsonValueKind.True:
                return true;
            case JsonValueKind.False:
                return false;
            case JsonValueKind.Number:
                return ReadNumber(element);
            case JsonValueKind.Object:
                return ReadTagged(element);
            default:
                throw new JsonException("Unexpected value in the data file.");
        }
    }

    private static object ReadNumber(JsonElement element)
    {
        if (element.TryGetInt64(out var number))
        {
            return number;
        }

        return element.TryGetUInt64(out var big) ? big : throw new JsonException("Number out of range in the data file.");
    }

    private static object ReadTagged(JsonElement element)
    {
        try
        {
            return ReadTaggedCore(element);
        }
        catch (Exception exception) when (exception is FormatException or InvalidOperationException or OverflowException)
        {
            throw new JsonException("Invalid value in the data file.", exception);
        }
    }

    private static object ReadTaggedCore(JsonElement element)
    {
        var tag = element.EnumerateObject().FirstOrDefault();
        if (tag.Value.ValueKind == JsonValueKind.Undefined)
        {
            throw new JsonException("Empty tagged value in the data file.");
        }

        if (string.Equals(tag.Name, "a", StringComparison.Ordinal))
        {
            return tag.Value.EnumerateArray().Select(item => item.GetString() ?? string.Empty).ToArray();
        }

        var text = tag.Value.GetString() ?? throw new JsonException("Tagged value without text in the data file.");
        return tag.Name switch
        {
            "f" => double.Parse(text, CultureInfo.InvariantCulture),
            "m" => decimal.Parse(text, CultureInfo.InvariantCulture),
            "g" => Guid.Parse(text),
            "t" => DateTime.Parse(text, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind),
            "o" => DateTimeOffset.Parse(text, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind),
            "s" => TimeSpan.Parse(text, CultureInfo.InvariantCulture),
            "d" => DateOnly.ParseExact(text, "yyyy-MM-dd", CultureInfo.InvariantCulture),
            "n" => TimeOnly.Parse(text, CultureInfo.InvariantCulture),
            "b" => Convert.FromBase64String(text),
            _ => throw new JsonException("Unknown value tag in the data file."),
        };
    }

    private static void Tagged(Utf8JsonWriter writer, string tag, string text)
    {
        writer.WriteStartObject();
        writer.WriteString(tag, text);
        writer.WriteEndObject();
    }
}
