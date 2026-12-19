// <copyright file="OffboardingAssets.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.HumanResources.Offboarding;

/// <summary>Reads the assets handed to an employee, which the employee metadata keeps under "equipment_assigned".</summary>
public static class OffboardingAssets
{
    private const string Key = "equipment_assigned";
    private static readonly string[] NameFields = ["name", "description", "type", "asset_tag"];

    /// <summary>Reads the names of the assets.</summary>
    /// <param name="metadata">The metadata of the employee, as JSON.</param>
    /// <returns>The names of the assets, in order, without the blank ones.</returns>
    public static IReadOnlyList<string> NamesOf(string? metadata)
    {
        if (string.IsNullOrWhiteSpace(metadata))
        {
            return [];
        }

        try
        {
            using var document = JsonDocument.Parse(metadata);
            return NamesIn(document.RootElement);
        }
        catch (JsonException)
        {
            return [];
        }
    }

    private static List<string> NamesIn(JsonElement root)
    {
        var names = new List<string>();
        if (root.ValueKind != JsonValueKind.Object || !root.TryGetProperty(Key, out var items) || items.ValueKind != JsonValueKind.Array)
        {
            return names;
        }

        for (var index = 0; index < items.GetArrayLength(); index++)
        {
            var name = NameOf(items[index]);
            if (name.Length > 0)
            {
                names.Add(name);
            }
        }

        return names;
    }

    private static string NameOf(JsonElement item)
    {
        if (item.ValueKind == JsonValueKind.String)
        {
            return item.GetString()!.Trim();
        }

        if (item.ValueKind != JsonValueKind.Object)
        {
            return string.Empty;
        }

        foreach (var field in NameFields)
        {
            if (item.TryGetProperty(field, out var value) && value.ValueKind == JsonValueKind.String && !string.IsNullOrWhiteSpace(value.GetString()))
            {
                return value.GetString()!.Trim();
            }
        }

        return string.Empty;
    }
}
