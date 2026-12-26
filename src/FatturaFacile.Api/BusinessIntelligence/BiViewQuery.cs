// <copyright file="BiViewQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using System.Text.RegularExpressions;
using FatturaFacile.Application.BusinessIntelligence;

namespace FatturaFacile.Api.BusinessIntelligence;

/// <summary>
/// Reads the viewer's choices from the bracketed query string: "period[from]", "filters[0][field]",
/// "filters[0][value][1]" and "drill[0][dimension]".
/// </summary>
public static partial class BiViewQuery
{
    private const int MaxEntries = 100;

    private static readonly string[] ListOperators = ["in", "not_in", "between"];

    [GeneratedRegex(@"\Aperiod\[(?<name>preset|from|to)\]\z", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex PeriodKey { get; }

    [GeneratedRegex(@"\Afilters\[(?<index>\d{1,3})\]\[(?<name>field|operator|value)\](\[(?<item>\d{1,3})?\])?\z", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex FilterKey { get; }

    [GeneratedRegex(@"\Adrill\[(?<index>\d{1,3})\]\[(?<name>dimension|value)\]\z", RegexOptions.ExplicitCapture, matchTimeoutMilliseconds: 1000)]
    private static partial Regex DrillKey { get; }

    /// <summary>Reads the query string.</summary>
    /// <param name="query">The query string.</param>
    /// <returns>The view; the validator checks its content.</returns>
    public static BiViewRequest Read(IQueryCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);
        var period = new JsonObject();
        var filters = new SortedDictionary<int, JsonObject>();
        var lists = new SortedDictionary<int, SortedDictionary<int, string>>();
        var drill = new SortedDictionary<int, (string? Dimension, string? Value)>();
        foreach (var (key, values) in query)
        {
            var value = values.Count > 0 ? values[^1] : null;
            if (PeriodKey.Match(key) is { Success: true } bound)
            {
                period[bound.Groups["name"].Value] = value;
            }
            else if (FilterKey.Match(key) is { Success: true } filter)
            {
                var index = Number(filter, "index");
                if (!filters.TryGetValue(index, out var entry))
                {
                    filters[index] = entry = [];
                }

                if (filter.Groups["item"].Success)
                {
                    if (!lists.TryGetValue(index, out var items))
                    {
                        lists[index] = items = [];
                    }

                    items[Number(filter, "item")] = value ?? string.Empty;
                }
                else
                {
                    entry[filter.Groups["name"].Value] = value;
                }
            }
            else if (DrillKey.Match(key) is { Success: true } step)
            {
                var index = Number(step, "index");
                var (dimension, member) = drill.GetValueOrDefault(index);
                drill[index] = string.Equals(step.Groups["name"].Value, "dimension", StringComparison.Ordinal)
                    ? (value, member)
                    : (dimension, value);
            }
        }

        var envelope = new JsonObject();
        if (period.Count > 0)
        {
            envelope["period"] = period;
        }

        if (filters.Count > 0)
        {
            envelope["filters"] = new JsonArray([.. filters.Take(MaxEntries).Select(f => (JsonNode?)Complete(f.Value, lists.GetValueOrDefault(f.Key)))]);
        }

        return new BiViewRequest(
            envelope.Count == 0 ? null : JsonSerializer.SerializeToElement(envelope),
            [.. drill.Values.Take(MaxEntries).Select(s => new BiDrillStep(s.Dimension, s.Value))]);
    }

    private static int Number(Match match, string group) =>
        match.Groups[group].Length == 0 ? 0 : int.Parse(match.Groups[group].Value, CultureInfo.InvariantCulture);

    /// <summary>A list operator sent as one text is read as comma separated.</summary>
    /// <param name="filter">The filter as read.</param>
    /// <param name="items">Its values sent one by one.</param>
    /// <returns>The filter.</returns>
    private static JsonObject Complete(JsonObject filter, SortedDictionary<int, string>? items)
    {
        if (items is not null)
        {
            filter["value"] = new JsonArray([.. items.Values.Select(v => (JsonNode?)JsonValue.Create(v))]);
        }
        else if (ListOperators.Contains(filter["operator"]?.GetValue<string>() ?? string.Empty, StringComparer.Ordinal) && filter["value"] is { } single)
        {
            filter["value"] = new JsonArray([.. single.GetValue<string>().Split(',').Select(v => (JsonNode?)JsonValue.Create(v))]);
        }

        return filter;
    }
}
