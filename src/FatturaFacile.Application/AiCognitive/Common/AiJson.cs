// <copyright file="AiJson.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace FatturaFacile.Application.AiCognitive.Common;

/// <summary>
/// Reads and writes the JSON texts of the AI layer: the payloads of the suggestions and the data of the audit entries are kept
/// as JSON text, like the "jsonb" columns of the Laravel schema.
/// </summary>
public static class AiJson
{
    private static readonly JsonSerializerOptions WriteOptions = new() { Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping };

    /// <summary>Writes a JSON node as compact text, keeping non-ASCII characters readable.</summary>
    /// <param name="node">The node.</param>
    /// <returns>The text.</returns>
    public static string Write(JsonNode? node) => node is null ? "null" : node.ToJsonString(WriteOptions);

    /// <summary>Reads a stored JSON text as an element; a missing or unreadable text is an empty object.</summary>
    /// <param name="json">The stored text.</param>
    /// <returns>The element.</returns>
    public static JsonElement ObjectOrEmpty(string? json) => Read(json, JsonValueKind.Object) ?? EmptyObject();

    /// <summary>Reads a stored JSON text as an element; a missing or unreadable text is an empty array.</summary>
    /// <param name="json">The stored text.</param>
    /// <returns>The element.</returns>
    public static JsonElement ArrayOrEmpty(string? json) => Read(json, JsonValueKind.Array) ?? EmptyArray();

    /// <summary>Reads a stored JSON object text as an element.</summary>
    /// <param name="json">The stored text.</param>
    /// <returns>The element, or <see langword="null"/> when there is no object.</returns>
    public static JsonElement? ObjectOrNull(string? json) => Read(json, JsonValueKind.Object);

    /// <summary>Reads a stored JSON text as a mutable object.</summary>
    /// <param name="json">The stored text.</param>
    /// <returns>The object; a missing or unreadable text is an empty object.</returns>
#pragma warning disable IDE0028 // A JsonObject is not a collection expression target.
    public static JsonObject ToObject(string? json) => ParseNode(json) as JsonObject ?? new JsonObject();
#pragma warning restore IDE0028

    /// <summary>Copies an element into a mutable object.</summary>
    /// <param name="element">The element.</param>
    /// <returns>The object, or <see langword="null"/> when the element is not an object.</returns>
    public static JsonObject? ToObject(JsonElement element) =>
        element.ValueKind == JsonValueKind.Object ? JsonNode.Parse(element.GetRawText()) as JsonObject : null;

    /// <summary>Copies a JSON node into an immutable element.</summary>
    /// <param name="node">The node.</param>
    /// <returns>The element, or <see langword="null"/> for a missing node.</returns>
    public static JsonElement? ToElement(JsonNode? node) => node is null ? null : JsonSerializer.SerializeToElement(node);

    /// <summary>Builds a JSON array of strings.</summary>
    /// <param name="values">The values.</param>
    /// <returns>The array.</returns>
    public static JsonArray Strings(IEnumerable<string> values)
    {
        ArgumentNullException.ThrowIfNull(values);
        var array = new JsonArray();
        foreach (var value in values)
        {
            array.Add(JsonValue.Create(value));
        }

        return array;
    }

    private static JsonNode? ParseNode(string? json)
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

    private static JsonElement? Read(string? json, JsonValueKind kind)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return null;
        }

        try
        {
            using var document = JsonDocument.Parse(json);
            return document.RootElement.ValueKind == kind ? document.RootElement.Clone() : null;
        }
        catch (JsonException)
        {
            return null;
        }
    }

    private static JsonElement EmptyObject()
    {
        using var document = JsonDocument.Parse("{}");
        return document.RootElement.Clone();
    }

    private static JsonElement EmptyArray()
    {
        using var document = JsonDocument.Parse("[]");
        return document.RootElement.Clone();
    }
}
