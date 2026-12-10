// <copyright file="QuoteRevisionDiffer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using System.Text.Json.Nodes;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sales.Quotes;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// Side-by-side comparison of two revisions of the same quote (Laravel "QuoteRevisionDiffService"): lines added, removed and
/// modified (quantity, price, discount, selected variant) and the effect on totals and margin. Lines are matched by product and
/// description; a line that appears more than once is matched in order.
/// </summary>
public static class QuoteRevisionDiffer
{
    private const int ComparisonDecimals = 4;

    /// <summary>
    /// Compares two revisions.
    /// </summary>
    /// <param name="from">The first revision.</param>
    /// <param name="fromItems">The lines of the first revision.</param>
    /// <param name="to">The second revision.</param>
    /// <param name="toItems">The lines of the second revision.</param>
    /// <param name="showCost">Whether the caller sees costs and margins; when false they are left out of the result.</param>
    /// <returns>The differences.</returns>
    /// <exception cref="RequestValidationException">The quotes are not revisions of the same quote (error on "quote").</exception>
    public static QuoteDiffDto Compare(Quote from, IReadOnlyList<QuoteItem> fromItems, Quote to, IReadOnlyList<QuoteItem> toItems, bool showCost)
    {
        ArgumentNullException.ThrowIfNull(from);
        ArgumentNullException.ThrowIfNull(fromItems);
        ArgumentNullException.ThrowIfNull(to);
        ArgumentNullException.ThrowIfNull(toItems);
        if ((from.QuoteGroupUuid ?? from.Id) != (to.QuoteGroupUuid ?? to.Id))
        {
            throw RequestValidationException.ForField("quote", "The two quotes are not revisions of the same quote.");
        }

        var before = Keyed(fromItems);
        var after = Keyed(toItems);
        var beforeByKey = before.ToDictionary(entry => entry.Key, entry => entry.Item, StringComparer.Ordinal);
        var afterKeys = after.Select(entry => entry.Key).ToHashSet(StringComparer.Ordinal);
        List<QuoteDiffLine> added = [];
        List<QuoteDiffModifiedLine> modified = [];
        foreach (var (key, item) in after)
        {
            if (!beforeByKey.TryGetValue(key, out var old))
            {
                added.Add(Summary(item));
                continue;
            }

            var changes = Changes(old, item, showCost);
            if (changes.Count > 0)
            {
                modified.Add(new QuoteDiffModifiedLine(item.Description, item.ProductId, changes));
            }
        }

        var removed = before.Where(entry => !afterKeys.Contains(entry.Key)).Select(entry => Summary(entry.Item)).ToList();
        return new QuoteDiffDto(Header(from), Header(to), new QuoteDiffItems(added, removed, modified), Totals(from, fromItems, to, toItems, showCost));
    }

    private static List<(string Key, QuoteItem Item)> Keyed(IReadOnlyList<QuoteItem> items)
    {
        Dictionary<string, int> seen = [with(StringComparer.Ordinal)];
        List<(string Key, QuoteItem Item)> keyed = [];
        foreach (var item in items)
        {
            var product = item.ProductId?.ToString() ?? "-";
            var stem = $"{product}|{item.Description.Trim().ToLowerInvariant()}";
            seen[stem] = seen.GetValueOrDefault(stem) + 1;
            keyed.Add((string.Create(CultureInfo.InvariantCulture, $"{stem}#{seen[stem]}"), item));
        }

        return keyed;
    }

    private static Dictionary<string, QuoteDiffChange> Changes(QuoteItem from, QuoteItem to, bool showCost)
    {
        Dictionary<string, QuoteDiffChange> changes = [with(StringComparer.Ordinal)];
        AddNumber(changes, "quantity", from.Quantity, to.Quantity);
        AddNumber(changes, "unit_price", from.UnitPrice, to.UnitPrice);
        AddNumber(changes, "discount_percentage", from.DiscountPercentage, to.DiscountPercentage);
        AddNumber(changes, "tax_rate", from.TaxRate, to.TaxRate);
        AddNumber(changes, "line_total", from.LineTotal, to.LineTotal);
        if (showCost)
        {
            AddNumber(changes, "cost_price", from.CostPrice, to.CostPrice);
            AddNumber(changes, "labor_cost", from.LaborCost, to.LaborCost);
        }

        if (from.IsOptional != to.IsOptional)
        {
            changes["is_optional"] = new QuoteDiffChange(from.IsOptional, to.IsOptional);
        }

        if (from.IsSelected != to.IsSelected)
        {
            changes["is_selected"] = new QuoteDiffChange(from.IsSelected, to.IsSelected);
        }

        var oldSelection = Selection(from, showCost);
        var newSelection = Selection(to, showCost);
        if (!string.Equals(oldSelection.GetRawText(), newSelection.GetRawText(), StringComparison.Ordinal))
        {
            changes["configuration"] = new QuoteDiffChange(oldSelection, newSelection);
        }

        return changes;
    }

    private static void AddNumber(Dictionary<string, QuoteDiffChange> changes, string field, decimal from, decimal to)
    {
        if (Math.Round(from, ComparisonDecimals, MidpointRounding.AwayFromZero) != Math.Round(to, ComparisonDecimals, MidpointRounding.AwayFromZero))
        {
            changes[field] = new QuoteDiffChange(from, to);
        }
    }

    private static JsonElement Selection(QuoteItem item, bool showCost)
    {
        var snapshot = ConfigurationSnapshots.Parse(item.ConfigurationSnapshot);
        if (!showCost)
        {
            snapshot = ConfigurationSnapshots.Redact(snapshot);
        }

        JsonObject sorted = [];
        if (snapshot is { ValueKind: JsonValueKind.Object } root)
        {
            var source = root.TryGetProperty("selection", out var selection) && selection.ValueKind == JsonValueKind.Object ? selection : root;
            sorted = JsonNode.Parse(source.GetRawText())!.AsObject();
            foreach (var entry in sorted.OrderBy(p => p.Key, StringComparer.Ordinal).ToList())
            {
                _ = sorted.Remove(entry.Key);
                sorted[entry.Key] = entry.Value;
            }
        }

        return JsonSerializer.SerializeToElement(sorted);
    }

    private static QuoteDiffLine Summary(QuoteItem item) =>
        new(item.Description, item.ProductId, item.Quantity, item.UnitPrice, item.DiscountPercentage, item.LineTotal);

    private static QuoteDiffHeader Header(Quote quote) =>
        new(quote.Id, quote.QuoteNumber, quote.RevisionNumber, quote.Status, quote.RevisionNotes);

    private static Dictionary<string, QuoteDiffTotal> Totals(Quote from, IReadOnlyList<QuoteItem> fromItems, Quote to, IReadOnlyList<QuoteItem> toItems, bool showCost)
    {
        Dictionary<string, QuoteDiffTotal> totals = new(StringComparer.Ordinal)
        {
            ["total_net"] = Total(from.TotalNet, to.TotalNet),
            ["total_tax"] = Total(from.TotalTax, to.TotalTax),
            ["total_gross"] = Total(from.TotalGross, to.TotalGross),
        };
        if (!showCost)
        {
            return totals;
        }

        var before = MarginCalculator.Calculate(QuoteMarginLines.From(fromItems)).Totals;
        var after = MarginCalculator.Calculate(QuoteMarginLines.From(toItems)).Totals;
        totals["cost_total"] = Total(before.CostTotal, after.CostTotal);
        totals["margin_amount"] = Total(before.MarginAmount, after.MarginAmount);
        totals["margin_percent"] = Total(before.MarginPercent, after.MarginPercent);
        return totals;
    }

    private static QuoteDiffTotal Total(decimal? from, decimal? to) =>
        new(from, to, from is { } old && to is { } current ? MarginCalculator.Round2(current - old) : null);
}
