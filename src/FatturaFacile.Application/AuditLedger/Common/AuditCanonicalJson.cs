// <copyright file="AuditCanonicalJson.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace FatturaFacile.Application.AuditLedger.Common;

/// <summary>
/// Serializes JSON in a canonical form (object keys sorted ordinally, no insignificant white space, Unicode normalized to NFC), so
/// that the hash of an entry does not depend on how its documents were written or read back.
/// </summary>
public static class AuditCanonicalJson
{
    /// <summary>
    /// The canonical format of a timestamp.
    /// </summary>
    public const string TimestampFormat = "yyyy-MM-dd'T'HH:mm:ss.ffffff'Z'";

    /// <summary>
    /// The format of the instants the API presents (ISO 8601, UTC).
    /// </summary>
    public const string IsoFormat = "yyyy-MM-dd'T'HH:mm:ss'+00:00'";

    private static readonly JsonWriterOptions WriterOptions = new() { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

    /// <summary>
    /// Formats an instant as a canonical UTC timestamp.
    /// </summary>
    /// <param name="moment">The instant (treated as UTC when its kind is unspecified).</param>
    /// <returns>The timestamp.</returns>
    public static string Timestamp(DateTime moment) =>
        (moment.Kind == DateTimeKind.Local ? moment.ToUniversalTime() : moment).ToString(TimestampFormat, CultureInfo.InvariantCulture);

    /// <summary>
    /// Formats an instant as an ISO 8601 UTC text.
    /// </summary>
    /// <param name="moment">The instant (treated as UTC when its kind is unspecified).</param>
    /// <returns>The text.</returns>
    public static string Iso(DateTime moment) =>
        (moment.Kind == DateTimeKind.Local ? moment.ToUniversalTime() : moment).ToString(IsoFormat, CultureInfo.InvariantCulture);

    /// <summary>
    /// Formats an optional instant as an ISO 8601 UTC text.
    /// </summary>
    /// <param name="moment">The instant.</param>
    /// <returns>The text, or <see langword="null"/>.</returns>
    public static string? Iso(DateTime? moment) => moment is { } value ? Iso(value) : null;

    /// <summary>
    /// Serializes a node canonically.
    /// </summary>
    /// <param name="node">The node.</param>
    /// <returns>The canonical JSON.</returns>
    public static string Serialize(JsonNode? node)
    {
        using var stream = new MemoryStream();
        using (var writer = new Utf8JsonWriter(stream, WriterOptions))
        {
            Write(writer, node);
        }

        return Encoding.UTF8.GetString(stream.ToArray());
    }

    /// <summary>
    /// Canonicalizes a JSON text.
    /// </summary>
    /// <param name="json">The JSON text.</param>
    /// <returns>The canonical JSON, or <see langword="null"/> for an empty or invalid text.</returns>
    public static string? Canonicalize(string? json)
    {
        var node = Parse(json);
        return node is null ? null : Serialize(node);
    }

    /// <summary>
    /// Parses a stored JSON text into a node.
    /// </summary>
    /// <param name="json">The JSON text.</param>
    /// <returns>The node, or <see langword="null"/> for an empty or invalid text.</returns>
    public static JsonNode? Parse(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return null;
        }

        try
        {
            return JsonNode.Parse(json);
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private static void Write(Utf8JsonWriter writer, JsonNode? node)
    {
        switch (node)
        {
            case null:
                writer.WriteNullValue();
                break;
            case JsonObject obj:
                writer.WriteStartObject();
                foreach (var property in obj.OrderBy(p => p.Key, StringComparer.Ordinal))
                {
                    writer.WritePropertyName(property.Key.Normalize(NormalizationForm.FormC));
                    Write(writer, property.Value);
                }

                writer.WriteEndObject();
                break;
            case JsonArray array:
                writer.WriteStartArray();
                foreach (var item in array)
                {
                    Write(writer, item);
                }

                writer.WriteEndArray();
                break;
            default:
                WriteValue(writer, JsonSerializer.SerializeToElement(node));
                break;
        }
    }

    private static void WriteValue(Utf8JsonWriter writer, JsonElement value)
    {
        if (value.ValueKind == JsonValueKind.String)
        {
            writer.WriteStringValue(value.GetString()!.Normalize(NormalizationForm.FormC));
        }
        else
        {
            value.WriteTo(writer);
        }
    }
}
