// <copyright file="DashboardFilters.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;

namespace FatturaFacile.Application.BusinessIntelligence;

/// <summary>
/// The period and dimension filters of a dashboard. Only their shape is checked here: each dataset validates the fields
/// when a widget runs, and nothing else than the declared properties is stored.
/// </summary>
public static class DashboardFilters
{
    /// <summary>The most dimension filters.</summary>
    public const int MaxFilters = 10;

    /// <summary>The longest stored document.</summary>
    public const int MaxLength = 8000;

    private const string DateFormat = "yyyy-MM-dd";

    /// <summary>Lists what is wrong with the filters of a request.</summary>
    /// <param name="filters">The "filters" property.</param>
    /// <returns>The field and message of each error.</returns>
    public static IReadOnlyList<(string Field, string Message)> Errors(JsonElement? filters)
    {
        List<(string Field, string Message)> errors = [];
        if (IsAbsent(filters))
        {
            return errors;
        }

        var root = filters!.Value;
        if (root.ValueKind != JsonValueKind.Object)
        {
            errors.Add(("filters", "The filters field must be an object."));
            return errors;
        }

        if (root.TryGetProperty("period", out var period) && !IsAbsent(period))
        {
            CheckPeriod(period, errors);
        }

        if (root.TryGetProperty("filters", out var list) && !IsAbsent(list))
        {
            CheckList(list, errors);
        }

        if (errors.Count == 0 && root.GetRawText().Length > MaxLength)
        {
            errors.Add(("filters", "The filters field is too long."));
        }

        return errors;
    }

    /// <summary>The document to store for filters that passed <see cref="Errors"/>.</summary>
    /// <param name="filters">The "filters" property.</param>
    /// <returns>The JSON, or <see langword="null"/> when there is nothing to filter on.</returns>
    public static string? Normalize(JsonElement? filters)
    {
        if (IsAbsent(filters) || filters!.Value.ValueKind != JsonValueKind.Object)
        {
            return null;
        }

        var clean = new JsonObject();
        if (filters.Value.TryGetProperty("period", out var period) && period.ValueKind == JsonValueKind.Object)
        {
            var kept = Keep(period, "preset", "from", "to");
            if (kept.Count > 0)
            {
                clean["period"] = kept;
            }
        }

        if (filters.Value.TryGetProperty("filters", out var list) && list.ValueKind == JsonValueKind.Array && list.GetArrayLength() > 0)
        {
            clean["filters"] = new JsonArray([.. Enumerable.Range(0, list.GetArrayLength()).Select(index => (JsonNode?)Keep(list[index], "field", "operator", "value"))]);
        }

        return clean.Count == 0 ? null : clean.ToJsonString();
    }

    private static bool IsAbsent(JsonElement? value) =>
        value is null || value.Value.ValueKind is JsonValueKind.Null or JsonValueKind.Undefined
        || (value.Value.ValueKind == JsonValueKind.Array && value.Value.GetArrayLength() == 0);

    private static JsonObject Keep(JsonElement source, params string[] names)
    {
        var kept = new JsonObject();
        foreach (var name in names)
        {
            if (source.TryGetProperty(name, out var value) && value.ValueKind != JsonValueKind.Null)
            {
                kept[name] = JsonNode.Parse(value.GetRawText());
            }
        }

        return kept;
    }

    private static void CheckPeriod(JsonElement period, List<(string Field, string Message)> errors)
    {
        if (period.ValueKind != JsonValueKind.Object)
        {
            errors.Add(("filters.period", "The period field must be an object."));
            return;
        }

        if (period.TryGetProperty("preset", out var preset) && preset.ValueKind != JsonValueKind.Null
            && (preset.ValueKind != JsonValueKind.String || !BiVocabulary.PeriodPresets.Contains(preset.GetString(), StringComparer.Ordinal)))
        {
            errors.Add(("filters.period.preset", "The selected period preset is invalid."));
        }

        var (from, hasFrom) = ReadDate(period, "from", errors);
        var (to, hasTo) = ReadDate(period, "to", errors);
        if (hasFrom != hasTo)
        {
            errors.Add((hasFrom ? "filters.period.to" : "filters.period.from", "A period needs both its first and its last day."));
        }
        else if (from is not null && to is not null && to < from)
        {
            errors.Add(("filters.period.to", "The end of the period is before its start."));
        }
    }

    private static (DateOnly? Date, bool Present) ReadDate(JsonElement period, string name, List<(string Field, string Message)> errors)
    {
        if (!period.TryGetProperty(name, out var value) || value.ValueKind == JsonValueKind.Null)
        {
            return (null, false);
        }

        if (value.ValueKind == JsonValueKind.String
            && DateOnly.TryParseExact(value.GetString(), DateFormat, CultureInfo.InvariantCulture, DateTimeStyles.None, out var date))
        {
            return (date, true);
        }

        errors.Add(("filters.period." + name, "The date must use the format " + DateFormat + "."));
        return (null, true);
    }

    private static void CheckList(JsonElement list, List<(string Field, string Message)> errors)
    {
        if (list.ValueKind != JsonValueKind.Array || list.GetArrayLength() > MaxFilters)
        {
            errors.Add(("filters.filters", "The filters must be a list of at most 10 items."));
            return;
        }

        for (var index = 0; index < list.GetArrayLength(); index++)
        {
            var item = list[index];
            var prefix = string.Create(CultureInfo.InvariantCulture, $"filters.filters.{index}");
            if (item.ValueKind != JsonValueKind.Object)
            {
                errors.Add((prefix, "A filter must be an object."));
                continue;
            }

            CheckText(item, "field", 41, prefix, errors);
            CheckText(item, "operator", 20, prefix, errors);
        }
    }

    private static void CheckText(JsonElement item, string name, int max, string prefix, List<(string Field, string Message)> errors)
    {
        if (!item.TryGetProperty(name, out var value) || value.ValueKind != JsonValueKind.String
            || value.GetString() is not { Length: > 0 } text || text.Length > max)
        {
            errors.Add((prefix + "." + name, $"The {name} of a filter is required and limited to {max.ToString(CultureInfo.InvariantCulture)} characters."));
        }
    }
}
