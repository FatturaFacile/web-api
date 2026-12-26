// <copyright file="WidgetSpecOverlay.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.Json.Nodes;
using FatturaFacile.Application.Analytics.Semantic;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>Lays the period, the filters and the drill-down of a viewer over the specification of a widget.</summary>
public static class WidgetSpecOverlay
{
    /// <summary>Applies the dashboard filters first, then those of the viewer: the viewer's period replaces the dashboard's.</summary>
    /// <param name="spec">The specification.</param>
    /// <param name="dataset">The dataset; filters and periods it does not have are left out.</param>
    /// <param name="layers">The dashboard filters and the viewer filters, in this order.</param>
    public static void Filter(JsonObject spec, SemanticDataset dataset, params ReadOnlySpan<JsonElement?> layers)
    {
        ArgumentNullException.ThrowIfNull(spec);
        ArgumentNullException.ThrowIfNull(dataset);
        foreach (var layer in layers)
        {
            if (layer is not { ValueKind: JsonValueKind.Object } value)
            {
                continue;
            }

            if (dataset.PeriodDimension is not null && value.TryGetProperty("period", out var period) && Range(period) is { } chosen)
            {
                spec["period"] = chosen;
            }

            if (value.TryGetProperty("filters", out var list) && list.ValueKind == JsonValueKind.Array)
            {
                for (var index = 0; index < list.GetArrayLength(); index++)
                {
                    var item = list[index];
                    if (dataset.Dimension(item.GetProperty("field").GetString()!) is not null)
                    {
                        Filters(spec).Add(JsonNode.Parse(item.GetRawText()));
                    }
                }
            }
        }
    }

    /// <summary>Groups by the next dimension of the path and keeps only the members chosen so far.</summary>
    /// <param name="spec">The specification.</param>
    /// <param name="path">The drill path.</param>
    /// <param name="steps">The steps taken; fewer than the path has dimensions.</param>
    /// <param name="calculated">The calculated measure keys.</param>
    public static void Drill(JsonObject spec, IReadOnlyList<string> path, IReadOnlyList<BiDrillStep> steps, IReadOnlyList<string> calculated)
    {
        ArgumentNullException.ThrowIfNull(spec);
        ArgumentNullException.ThrowIfNull(path);
        ArgumentNullException.ThrowIfNull(steps);
        ArgumentNullException.ThrowIfNull(calculated);
        var dimension = path[steps.Count];
        spec["dimensions"] = new JsonArray(JsonValue.Create(dimension));
        foreach (var step in steps)
        {
            Filters(spec).Add(new JsonObject
            {
                ["field"] = step.Dimension,
                ["operator"] = step.Value is null ? "is_null" : "eq",
                ["value"] = step.Value,
            });
        }

        if (spec["sort"] is JsonArray sort)
        {
            var kept = new HashSet<string>(calculated, StringComparer.Ordinal) { dimension };
            if (spec["measures"] is JsonArray measures)
            {
                kept.UnionWith(measures.Select(m => m!.GetValue<string>()));
            }

            spec["sort"] = new JsonArray([.. sort.Where(s => s?["field"] is { } field && kept.Contains(field.GetValue<string>())).Select(s => s!.DeepClone())]);
        }
    }

    private static JsonArray Filters(JsonObject spec)
    {
        if (spec["filters"] is not JsonArray filters)
        {
            filters = [];
            spec["filters"] = filters;
        }

        return filters;
    }

    private static string? Text(JsonElement value, string name) =>
        value.TryGetProperty(name, out var found) && found.ValueKind == JsonValueKind.String ? found.GetString() : null;

    private static JsonObject? Range(JsonElement period)
    {
        if (period.ValueKind != JsonValueKind.Object)
        {
            return null;
        }

        if (period.TryGetProperty("preset", out var preset) && preset.ValueKind == JsonValueKind.String)
        {
            return new JsonObject { ["preset"] = preset.GetString() };
        }

        var from = Text(period, "from");
        var to = Text(period, "to");
        return from is null || to is null ? null : new JsonObject { ["from"] = from, ["to"] = to };
    }
}
