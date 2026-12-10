// <copyright file="QuoteJson.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Security.Cryptography;
using System.Text;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace FatturaFacile.Application.Quoting.Snapshots;

/// <summary>
/// Reads and writes the JSON documents of the quoting module (snapshots, price tiers, customer selections) and hashes them in
/// a canonical form (Laravel "DocumentHash").
/// </summary>
public static class QuoteJson
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        DictionaryKeyPolicy = JsonNamingPolicy.SnakeCaseLower,
        Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
    };

    /// <summary>
    /// Serializes a value with the snake case names of the API.
    /// </summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="value">The value.</param>
    /// <returns>The JSON text.</returns>
    public static string Write<T>(T value) => JsonSerializer.Serialize(value, Options);

    /// <summary>
    /// Converts a value to a JSON element with the snake case names of the API.
    /// </summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="value">The value.</param>
    /// <returns>The element.</returns>
    public static JsonElement ToElement<T>(T value) => JsonSerializer.SerializeToElement(value, Options);

    /// <summary>
    /// Reads a snapshot.
    /// </summary>
    /// <param name="json">The JSON text.</param>
    /// <returns>The snapshot.</returns>
    /// <exception cref="InvalidOperationException">The text is not a snapshot.</exception>
    public static QuoteSnapshot ReadSnapshot(string json)
    {
        ArgumentNullException.ThrowIfNull(json);
        return JsonSerializer.Deserialize<QuoteSnapshot>(json, Options) ?? throw new InvalidOperationException("The quote snapshot is empty.");
    }

    /// <summary>
    /// Reads the price tiers of a line.
    /// </summary>
    /// <param name="json">The JSON array, or <see langword="null"/>.</param>
    /// <returns>The tiers; empty without any.</returns>
    public static IReadOnlyList<QuoteTierPrice> ReadTiers(string? json) =>
        string.IsNullOrWhiteSpace(json) ? [] : JsonSerializer.Deserialize<List<QuoteTierPrice>>(json, Options) ?? [];

    /// <summary>
    /// Reads the selections of the customer.
    /// </summary>
    /// <param name="json">The JSON object of booleans by line, or <see langword="null"/>.</param>
    /// <returns>The selections; empty without any.</returns>
    public static IReadOnlyDictionary<Guid, bool> ReadSelections(string? json)
    {
        var selections = new Dictionary<Guid, bool>();
        if (string.IsNullOrWhiteSpace(json))
        {
            return selections;
        }

        if (JsonNode.Parse(json) is not JsonObject root)
        {
            return selections;
        }

        foreach (var (key, node) in root)
        {
            if (Guid.TryParse(key, out var id) && node is JsonValue value && value.TryGetValue<bool>(out var flag))
            {
                selections[id] = flag;
            }
        }

        return selections;
    }

    /// <summary>
    /// Hashes a value in canonical form: the object keys sorted, then SHA-256 of the compact JSON text.
    /// </summary>
    /// <typeparam name="T">The type of the value.</typeparam>
    /// <param name="value">The value.</param>
    /// <returns>The 64 lowercase hexadecimal characters of the hash.</returns>
    public static string Hash<T>(T value)
    {
        var node = JsonSerializer.SerializeToNode(value, Options);
        var canonical = Canonical(node)?.ToJsonString(Options) ?? "null";
        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(canonical)));
    }

    private static JsonNode? Canonical(JsonNode? node)
    {
        switch (node)
        {
            case JsonObject obj:
                var sorted = new JsonObject();
                foreach (var key in obj.Select(p => p.Key).Order(StringComparer.Ordinal))
                {
                    sorted[key] = Canonical(obj[key]?.DeepClone());
                }

                return sorted;
            case JsonArray array:
                var items = new JsonArray();
                foreach (var item in array)
                {
                    items.Add(Canonical(item?.DeepClone()));
                }

                return items;
            default:
                return node?.DeepClone();
        }
    }
}
