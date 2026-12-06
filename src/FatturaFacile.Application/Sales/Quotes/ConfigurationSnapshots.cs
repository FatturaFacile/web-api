// <copyright file="ConfigurationSnapshots.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Nodes;

namespace FatturaFacile.Application.Sales.Quotes;

/// <summary>
/// Conversions of the configuration snapshot of a quote line (a JSON structure stored as text) and the removal of the
/// cost figures it carries for the callers that may not see costs.
/// </summary>
public static class ConfigurationSnapshots
{
    private static readonly string[] CostKeys = ["cost", "costs", "margin"];

    /// <summary>
    /// Parses a stored snapshot.
    /// </summary>
    /// <param name="json">The stored text.</param>
    /// <returns>The structure, or <see langword="null"/> when nothing is stored.</returns>
    public static JsonElement? Parse(string? json) =>
        string.IsNullOrWhiteSpace(json) ? null : JsonElement.Parse(json);

    /// <summary>
    /// Serializes a snapshot for storage.
    /// </summary>
    /// <param name="snapshot">The structure.</param>
    /// <returns>The JSON text, or <see langword="null"/> when there is no snapshot.</returns>
    public static string? Serialize(JsonElement? snapshot) =>
        snapshot is { ValueKind: JsonValueKind.Object or JsonValueKind.Array } element ? element.GetRawText() : null;

    /// <summary>
    /// Removes the cost, costs and margin keys of a snapshot object; any other snapshot is returned unchanged.
    /// </summary>
    /// <param name="snapshot">The structure.</param>
    /// <returns>The snapshot without cost figures.</returns>
    public static JsonElement? Redact(JsonElement? snapshot)
    {
        if (snapshot is not { ValueKind: JsonValueKind.Object } element)
        {
            return snapshot;
        }

        var node = JsonNode.Parse(element.GetRawText())!.AsObject();
        foreach (var key in CostKeys)
        {
            _ = node.Remove(key);
        }

        return JsonSerializer.SerializeToElement(node);
    }
}
