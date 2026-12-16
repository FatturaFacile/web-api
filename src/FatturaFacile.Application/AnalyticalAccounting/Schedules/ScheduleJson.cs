// <copyright file="ScheduleJson.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.AnalyticalAccounting.Runs;

namespace FatturaFacile.Application.AnalyticalAccounting.Schedules;

/// <summary>Reads the JSON columns of the schedule steps (the fixed percentages and the filter on the receivers) for the engine.</summary>
public static class ScheduleJson
{
    /// <summary>Reads the fixed percentages of a step, in the order they were stored.</summary>
    /// <param name="json">The stored JSON object, or null.</param>
    /// <returns>The percentages by center; the entries that are not a center and a number are left out.</returns>
    public static IReadOnlyList<StepDownWeight> ReadWeights(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return [];
        }

        using var document = JsonDocument.Parse(json);
        if (document.RootElement.ValueKind != JsonValueKind.Object)
        {
            return [];
        }

        var weights = new List<StepDownWeight>();
        using var properties = document.RootElement.EnumerateObject();
        foreach (var property in properties)
        {
            if (Guid.TryParse(property.Name, CultureInfo.InvariantCulture, out var center) && property.Value.ValueKind == JsonValueKind.Number && property.Value.TryGetDecimal(out var value))
            {
                weights.Add(new StepDownWeight(center, value));
            }
        }

        return weights;
    }

    /// <summary>Reads the filter on the receivers of a step.</summary>
    /// <param name="json">The stored JSON object, or null.</param>
    /// <returns>The filter, or null when the step has none.</returns>
    public static StepDownTargetFilter? ReadFilter(string? json)
    {
        if (string.IsNullOrWhiteSpace(json))
        {
            return null;
        }

        using var document = JsonDocument.Parse(json);
        var root = document.RootElement;
        if (root.ValueKind != JsonValueKind.Object)
        {
            return null;
        }

        var ids = Strings(root, "center_ids")?.Select(text => Guid.TryParse(text, CultureInfo.InvariantCulture, out var id) ? id : Guid.Empty).ToList();
        return new StepDownTargetFilter(ids, Strings(root, "categories"));
    }

    private static List<string>? Strings(JsonElement root, string name) =>
        root.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.Array ? Texts(value) : null;

    private static List<string> Texts(JsonElement array)
    {
        using var items = array.EnumerateArray();
        return [.. items.Where(item => item.ValueKind == JsonValueKind.String).Select(item => item.GetString()!)];
    }
}
