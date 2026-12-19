// <copyright file="PrintLayoutDiff.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Nodes;

namespace FatturaFacile.Domain.PrintDesigner;

/// <summary>The element-level difference between two versions of a layout (by element id): what the version history shows next to each entry.</summary>
public static class PrintLayoutDiff
{
    /// <summary>Counts the elements added, removed and changed.</summary>
    /// <param name="before">The older layout, if any.</param>
    /// <param name="after">The newer layout.</param>
    /// <returns>The counts.</returns>
    public static PrintLayoutDiffCounts Counts(JsonElement? before, JsonElement after)
    {
        var old = ById(before);
        var current = ById(after);
        var changed = current.Count(pair => old.TryGetValue(pair.Key, out var previous) && !string.Equals(previous, pair.Value, StringComparison.Ordinal));
        return new PrintLayoutDiffCounts(current.Keys.Count(id => !old.ContainsKey(id)), old.Keys.Count(id => !current.ContainsKey(id)), changed);
    }

    private static Dictionary<string, string> ById(JsonElement? layout)
    {
        var map = new Dictionary<string, string>(StringComparer.Ordinal);
        if (layout is not { } value)
        {
            return map;
        }

        foreach (var element in PrintLayoutWalker.Flatten(value))
        {
            if (element.Id.Length > 0)
            {
                map[element.Id] = Normalise(element.Raw);
            }
        }

        return map;
    }

    private static string Normalise(JsonElement element)
    {
        var node = JsonNode.Parse(element.GetRawText());
        return Sort(node)?.ToJsonString() ?? string.Empty;
    }

    private static JsonNode? Sort(JsonNode? node)
    {
        switch (node)
        {
            case JsonObject obj:
                var sorted = new JsonObject();
                foreach (var pair in obj.OrderBy(p => p.Key, StringComparer.Ordinal))
                {
                    sorted[pair.Key] = Sort(pair.Value?.DeepClone());
                }

                return sorted;
            case JsonArray array:
                var list = new JsonArray();
                foreach (var item in array)
                {
                    list.Add(Sort(item?.DeepClone()));
                }

                return list;
            default:
                return node;
        }
    }
}
