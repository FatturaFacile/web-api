// <copyright file="QuoteRevisionDiffer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Application.Quoting.Snapshots;

namespace FatturaFacile.Application.Quoting.Compare;

/// <summary>
/// Compares two snapshots of a quote (Laravel "QuoteRevisionDiffService"): rows are matched by their origin, so a line kept
/// across revisions shows what changed and a new or dropped one shows as added or removed.
/// </summary>
public static class QuoteRevisionDiffer
{
    private static readonly string[] SectionFields = ["title", "discount_percent"];

    private static readonly string[] LineFields =
    [
        "description", "quantity", "unit_price", "discount_percent", "discount_fixed", "tax_rate", "selection_mode", "alternative_group", "is_default_selected", "section_origin_id",
    ];

    /// <summary>
    /// Compares two snapshots.
    /// </summary>
    /// <param name="fromNumber">The number of the first revision.</param>
    /// <param name="from">The first snapshot.</param>
    /// <param name="toNumber">The number of the second revision.</param>
    /// <param name="to">The second snapshot.</param>
    /// <returns>The difference.</returns>
    public static CpqComparisonDto Diff(string fromNumber, QuoteSnapshot from, string toNumber, QuoteSnapshot to)
    {
        ArgumentNullException.ThrowIfNull(from);
        ArgumentNullException.ThrowIfNull(to);
        return new CpqComparisonDto(
            fromNumber,
            toNumber,
            DiffSet(from.Sections.Select(QuoteJson.ToElement), to.Sections.Select(QuoteJson.ToElement), SectionFields),
            DiffSet(from.Lines.Select(QuoteJson.ToElement), to.Lines.Select(QuoteJson.ToElement), LineFields),
            DiffTotals(from.Totals, to.Totals));
    }

    private static IReadOnlyDictionary<string, CpqTotalDiffDto> DiffTotals(QuoteTotals from, QuoteTotals to) =>
        new Dictionary<string, CpqTotalDiffDto>(StringComparer.Ordinal)
        {
            ["net"] = Total(from.Net, to.Net),
            ["tax"] = Total(from.Tax, to.Tax),
            ["gross"] = Total(from.Gross, to.Gross),
            ["margin"] = Total(from.Margin, to.Margin),
        };

    private static CpqTotalDiffDto Total(decimal from, decimal to) => new(Money(from), Money(to), Money(Math.Round(to, 2, MidpointRounding.AwayFromZero) - Math.Round(from, 2, MidpointRounding.AwayFromZero)));

    private static string Money(decimal value) => Math.Round(value, 2, MidpointRounding.AwayFromZero).ToString("F2", CultureInfo.InvariantCulture);

    private static string KeyOf(JsonElement row) =>
        (row.TryGetProperty("origin_id", out var origin) ? origin.GetString() : null) ?? row.GetProperty("id").GetString()!;

    private static JsonElement? Field(JsonElement row, string name) =>
        row.TryGetProperty(name, out var value) && value.ValueKind != JsonValueKind.Null ? value : null;

    private static bool Same(JsonElement? left, JsonElement? right)
    {
        var numbers = left is { ValueKind: JsonValueKind.Number } && right is { ValueKind: JsonValueKind.Number };
        return numbers
            ? Math.Round(left!.Value.GetDecimal(), 4, MidpointRounding.AwayFromZero) == Math.Round(right!.Value.GetDecimal(), 4, MidpointRounding.AwayFromZero)
            : string.Equals(left?.GetRawText(), right?.GetRawText(), StringComparison.Ordinal);
    }

    private static CpqDiffSetDto DiffSet(IEnumerable<JsonElement> before, IEnumerable<JsonElement> after, IReadOnlyList<string> fields)
    {
        var beforeByKey = before.ToDictionary(KeyOf, StringComparer.Ordinal);
        var afterByKey = after.ToDictionary(KeyOf, StringComparer.Ordinal);
        var modified = new List<CpqModifiedRowDto>();

        foreach (var (key, row) in afterByKey)
        {
            if (!beforeByKey.TryGetValue(key, out var old))
            {
                continue;
            }

            var changes = new Dictionary<string, CpqFieldChangeDto>(StringComparer.Ordinal);
            foreach (var field in fields)
            {
                var oldValue = Field(old, field);
                var newValue = Field(row, field);
                if (!Same(oldValue, newValue))
                {
                    changes[field] = new CpqFieldChangeDto(oldValue, newValue);
                }
            }

            if (changes.Count > 0)
            {
                var label = Field(row, "description")?.GetString() ?? Field(row, "title")?.GetString() ?? key;
                modified.Add(new CpqModifiedRowDto(key, label, changes));
            }
        }

        return new CpqDiffSetDto(
            [.. afterByKey.Where(p => !beforeByKey.ContainsKey(p.Key)).Select(p => p.Value)],
            [.. beforeByKey.Where(p => !afterByKey.ContainsKey(p.Key)).Select(p => p.Value)],
            modified);
    }
}
