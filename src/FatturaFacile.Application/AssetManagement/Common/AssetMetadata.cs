// <copyright file="AssetMetadata.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Nodes;

namespace FatturaFacile.Application.AssetManagement.Common;

/// <summary>Reads and writes single values of the free JSON metadata stored with assets, valuations and disposals.</summary>
public static class AssetMetadata
{
    /// <summary>Reads a whole number.</summary>
    /// <param name="json">The stored JSON object, or <see langword="null"/>.</param>
    /// <param name="key">The key.</param>
    /// <returns>The number, or 0 when the key is missing or is not a number.</returns>
    public static int ReadInt(string? json, string key)
    {
        ArgumentNullException.ThrowIfNull(key);
        return Parse(json)?[key] is JsonValue value && value.TryGetValue<int>(out var number) ? number : 0;
    }

    /// <summary>Reads a flag.</summary>
    /// <param name="json">The stored JSON object, or <see langword="null"/>.</param>
    /// <param name="key">The key.</param>
    /// <param name="fallback">The value when the key is missing or is not a flag.</param>
    /// <returns>The flag.</returns>
    public static bool ReadBool(string? json, string key, bool fallback)
    {
        ArgumentNullException.ThrowIfNull(key);
        return Parse(json)?[key] is JsonValue value && value.TryGetValue<bool>(out var flag) ? flag : fallback;
    }

    /// <summary>Sets a value, keeping the other keys.</summary>
    /// <param name="json">The stored JSON object, or <see langword="null"/>.</param>
    /// <param name="key">The key.</param>
    /// <param name="value">The value, a number, a flag or a text.</param>
    /// <returns>The new JSON object.</returns>
    public static string Set(string? json, string key, object value)
    {
        ArgumentNullException.ThrowIfNull(key);
        ArgumentNullException.ThrowIfNull(value);
        var node = Parse(json) ?? [];
        node[key] = JsonSerializer.SerializeToNode(value);
        return node.ToJsonString();
    }

    /// <summary>Reads a text.</summary>
    /// <param name="json">The stored JSON object, or <see langword="null"/>.</param>
    /// <param name="key">The key.</param>
    /// <returns>The text, or <see langword="null"/> when the key is missing or is not a text.</returns>
    public static string? ReadString(string? json, string key)
    {
        ArgumentNullException.ThrowIfNull(key);
        return Parse(json)?[key] is JsonValue value && value.TryGetValue<string>(out var text) ? text : null;
    }

    /// <summary>Removes a key, keeping the other keys.</summary>
    /// <param name="json">The stored JSON object, or <see langword="null"/>.</param>
    /// <param name="key">The key.</param>
    /// <returns>The new JSON object.</returns>
    public static string Remove(string? json, string key)
    {
        ArgumentNullException.ThrowIfNull(key);
        var node = Parse(json) ?? [];
        _ = node.Remove(key);
        return node.ToJsonString();
    }

    private static JsonObject? Parse(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return null;
        }

        try
        {
            return JsonNode.Parse(json) as JsonObject;
        }
        catch (JsonException)
        {
            return null;
        }
    }
}
