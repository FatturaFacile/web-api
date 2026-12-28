// <copyright file="ReportSpec.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json.Nodes;

namespace FatturaFacile.Application.Analytics.Semantic;

/// <summary>A checked report specification: every name in it is on the allow list of its dataset.</summary>
/// <param name="Dimensions">The groupings.</param>
/// <param name="Measures">The measures.</param>
/// <param name="Filters">The conditions, all of them required.</param>
/// <param name="FilterTree">A nested expression, required too.</param>
/// <param name="Sort">The ordering.</param>
/// <param name="Limit">The top-N limit.</param>
/// <param name="Period">The period.</param>
/// <param name="Compare">The comparison.</param>
public sealed record ReportSpec(
    IReadOnlyList<SpecDimension> Dimensions,
    IReadOnlyList<string> Measures,
    IReadOnlyList<SpecFilter> Filters,
    SpecFilter? FilterTree,
    IReadOnlyList<SpecSort> Sort,
    int? Limit,
    SpecPeriod? Period,
    string Compare)
{
    /// <summary>No comparison.</summary>
    public const string CompareNone = "none";

    /// <summary>The same number of days just before.</summary>
    public const string ComparePreviousPeriod = "previous_period";

    /// <summary>The same days one year before.</summary>
    public const string ComparePreviousYear = "previous_year";

    /// <summary>The normalised JSON that is stored with a saved report.</summary>
    /// <returns>The JSON.</returns>
    public string ToJson() => new JsonObject
    {
        ["dimensions"] = Strings(Dimensions.Select(d => d.Token)),
        ["measures"] = Strings(Measures),
        ["filters"] = new JsonArray([.. Filters.Select(Node)]),
        ["sort"] = new JsonArray([.. Sort.Select(s => new JsonObject { ["field"] = s.Field, ["direction"] = s.Descending ? "desc" : "asc" })]),
        ["limit"] = Limit,
        ["period"] = PeriodNode(),
        ["compare"] = Compare,
        ["filter_tree"] = FilterTree is null ? null : Node(FilterTree),
    }.ToJsonString();

    private static JsonArray Strings(IEnumerable<string> values) => [.. values.Select(v => (JsonNode?)JsonValue.Create(v))];

    private static JsonNode Node(SpecFilter filter)
    {
        if (filter.Children is { } children)
        {
            return new JsonObject { ["logic"] = filter.Logic, ["conditions"] = new JsonArray([.. children.Select(Node)]) };
        }

        JsonNode? value = null;
        if (filter.Operator.Equals("in", StringComparison.Ordinal) || filter.Operator.Equals("not_in", StringComparison.Ordinal) || filter.Operator.Equals("between", StringComparison.Ordinal))
        {
            value = Strings(filter.Values);
        }
        else if (filter.Values.Count > 0)
        {
            value = JsonValue.Create(filter.Values[0]);
        }

        return new JsonObject { ["field"] = filter.Field, ["operator"] = filter.Operator, ["value"] = value };
    }

    private static string Day(DateOnly? value) => value!.Value.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);

    private JsonObject? PeriodNode() => Period switch
    {
        null => null,
        { Preset: { } preset } => new JsonObject { ["preset"] = preset },
        _ => new JsonObject { ["from"] = Day(Period.From), ["to"] = Day(Period.To) },
    };
}
