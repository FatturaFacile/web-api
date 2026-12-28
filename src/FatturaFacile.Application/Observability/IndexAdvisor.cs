// <copyright file="IndexAdvisor.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using System.Text.RegularExpressions;

namespace FatturaFacile.Application.Observability;

/// <summary>Proposes indexes for the expensive filtered sequential scans of a PostgreSQL plan.</summary>
public static partial class IndexAdvisor
{
    private const int MaxSuggestions = 5;

    private static readonly HashSet<string> Keywords =
    [
        with(StringComparer.Ordinal),
        "and", "or", "not", "null", "true", "false", "any", "all", "is", "in", "like", "ilike", "between",
        "distinct", "from", "text", "varchar", "uuid", "date", "timestamp", "numeric", "integer", "bigint", "boolean",
    ];

    [GeneratedRegex("^[a-z_][a-z0-9_]*$", RegexOptions.None, 1000)]
    private static partial Regex Identifier { get; }

    [GeneratedRegex(@"\b(?<column>[a-z_][a-z0-9_]*)\)?(?:::[a-z ]+)?\s*(?:=|<>|<=|>=|<|>|~~\*?)", RegexOptions.ExplicitCapture, 1000)]
    private static partial Regex Compared { get; }

    /// <summary>Reads a plan.</summary>
    /// <param name="planJson">The plan as JSON.</param>
    /// <param name="minTotalCost">The cost below which a scan is ignored.</param>
    /// <returns>The suggestions.</returns>
    public static IReadOnlyList<IndexSuggestionDto> Advise(string planJson, double minTotalCost)
    {
        ArgumentNullException.ThrowIfNull(planJson);
        using var document = JsonDocument.Parse(planJson);
        var found = new Dictionary<string, IndexSuggestionDto>(StringComparer.Ordinal);
        if (document.RootElement.ValueKind == JsonValueKind.Object && document.RootElement.TryGetProperty("Plan", out var root))
        {
            Visit(root, minTotalCost, found);
        }

        return [.. found.Values.Take(MaxSuggestions)];
    }

    private static void Visit(JsonElement node, double minTotalCost, Dictionary<string, IndexSuggestionDto> found)
    {
        if (IsExpensiveScan(node, minTotalCost) && Text(node, "Relation Name") is { } table && Identifier.IsMatch(table))
        {
            var columns = Columns(Text(node, "Filter") ?? string.Empty);
            if (columns.Count > 0)
            {
                var statement = $"CREATE INDEX idx_{table}_{string.Join('_', columns)} ON {table} ({string.Join(", ", columns)});";
                _ = found.TryAdd(table + "|" + string.Join(',', columns), new IndexSuggestionDto(table, columns, "seq_scan_filter", statement));
            }
        }

        if (node.TryGetProperty("Plans", out var children) && children.ValueKind == JsonValueKind.Array)
        {
            for (var i = 0; i < children.GetArrayLength(); i++)
            {
                Visit(children[i], minTotalCost, found);
            }
        }
    }

    private static bool IsExpensiveScan(JsonElement node, double minTotalCost) =>
        string.Equals(Text(node, "Node Type"), "Seq Scan", StringComparison.Ordinal)
        && node.TryGetProperty("Total Cost", out var cost)
        && cost.TryGetDouble(out var total)
        && total >= minTotalCost;

    private static string? Text(JsonElement node, string name) =>
        node.TryGetProperty(name, out var value) && value.ValueKind == JsonValueKind.String ? value.GetString() : null;

    private static List<string> Columns(string filter) =>
    [
        .. Compared.Matches(filter).Select(m => m.Groups["column"].Value).Where(c => !Keywords.Contains(c)).Distinct(StringComparer.Ordinal).Take(3),
    ];
}
