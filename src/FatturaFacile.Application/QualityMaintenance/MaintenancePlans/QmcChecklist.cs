// <copyright file="QmcChecklist.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.QualityMaintenance.MaintenancePlans;

/// <summary>Reads and writes the checklist stored on the plans of the asset module.</summary>
public static class QmcChecklist
{
    private static readonly JsonSerializerOptions Options = new(JsonSerializerDefaults.Web);

    /// <summary>Reads a stored checklist; plans of the asset module store plain titles.</summary>
    /// <param name="stored">The stored JSON.</param>
    /// <returns>The steps in order.</returns>
    public static IReadOnlyList<QmcChecklistItem> Read(string? stored)
    {
        if (stored is null)
        {
            return [];
        }

        var root = JsonSerializer.Deserialize<JsonElement>(stored);
        return root.ValueKind == JsonValueKind.Array ? [.. Enumerable.Range(0, root.GetArrayLength()).Select(x => Item(root[x], x)).OrderBy(x => x.Sort)] : [];
    }

    /// <summary>Writes the steps sent.</summary>
    /// <param name="items">The steps.</param>
    /// <returns>The JSON.</returns>
    public static string Write(IEnumerable<QmcChecklistInput> items) =>
        JsonSerializer.Serialize(items.Select((x, index) => new QmcChecklistItem { Title = x.Title!, Required = x.Required ?? true, Sort = x.Sort ?? index }), Options);

    private static QmcChecklistItem Item(JsonElement element, int index) => element.ValueKind == JsonValueKind.String
        ? new QmcChecklistItem { Title = element.GetString()!, Sort = index }
        : element.Deserialize<QmcChecklistItem>(Options)!;
}
