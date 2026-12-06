// <copyright file="OrderLineAligner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.Application.Procurement.InvoiceMatching;

/// <summary>
/// Aligns every invoice line to an order line: by the part number or SKU quoted on the line, by the same description, by the
/// closest description (at least 70 % alike, the nearest unit price on a tie) and finally by an identical unit price when only
/// one order line has it.
/// </summary>
public static class OrderLineAligner
{
    private const double MinimumSimilarity = 70d;

    /// <summary>
    /// Aligns the lines.
    /// </summary>
    /// <param name="invoiceLines">The invoice lines.</param>
    /// <param name="orderLines">The order lines.</param>
    /// <returns>The order line of each invoice line that has one.</returns>
    public static IReadOnlyDictionary<Guid, MatchOrderLine> Align(IReadOnlyList<PassiveInvoiceLine> invoiceLines, IReadOnlyList<MatchOrderLine> orderLines)
    {
        ArgumentNullException.ThrowIfNull(invoiceLines);
        ArgumentNullException.ThrowIfNull(orderLines);
        var assigned = new Dictionary<Guid, MatchOrderLine>();
        foreach (var line in invoiceLines)
        {
            var match = Exact(line, orderLines) ?? ClosestByDescription(line, orderLines) ?? UniqueByPrice(line, orderLines);
            if (match is not null)
            {
                assigned[line.Id] = match;
            }
        }

        return assigned;
    }

    private static MatchOrderLine? Exact(PassiveInvoiceLine line, IReadOnlyList<MatchOrderLine> orderLines)
    {
        var text = OrderReferenceText.Description(line.Description);
        var haystack = OrderReferenceText.Normalize(line.Description);
        foreach (var orderLine in orderLines)
        {
            if (QuotesCode(haystack, orderLine) || (text.Length > 0 && string.Equals(text, OrderReferenceText.Description(orderLine.Line.Description), StringComparison.Ordinal)))
            {
                return orderLine;
            }
        }

        return null;
    }

    private static bool QuotesCode(string haystack, MatchOrderLine orderLine) =>
        new[] { orderLine.SupplierPartNumber, orderLine.InternalSku }
            .Where(code => !string.IsNullOrEmpty(code))
            .Select(OrderReferenceText.Normalize)
            .Any(needle => needle.Length > 0 && haystack.Contains(needle, StringComparison.Ordinal));

    private static MatchOrderLine? ClosestByDescription(PassiveInvoiceLine line, IReadOnlyList<MatchOrderLine> orderLines)
    {
        var text = OrderReferenceText.Description(line.Description);
        if (text.Length == 0)
        {
            return null;
        }

        MatchOrderLine? best = null;
        var bestScore = 0d;
        decimal? bestGap = null;
        var price = MatchAmounts.UnitPriceOf(line, MatchAmounts.QuantityOf(line));
        foreach (var orderLine in orderLines)
        {
            var score = TextSimilarity.Percent(text, OrderReferenceText.Description(orderLine.Line.Description));
            var gap = Math.Abs(price - orderLine.Line.UnitPrice);
            var better = score > bestScore || (score.CompareTo(bestScore) == 0 && bestGap is { } previous && MatchAmounts.Compare(gap, previous, 6) < 0);
            if (score >= MinimumSimilarity && better)
            {
                best = orderLine;
                bestScore = score;
                bestGap = gap;
            }
        }

        return best;
    }

    private static MatchOrderLine? UniqueByPrice(PassiveInvoiceLine line, IReadOnlyList<MatchOrderLine> orderLines)
    {
        var price = MatchAmounts.UnitPriceOf(line, MatchAmounts.QuantityOf(line));
        var candidates = orderLines.Where(o => MatchAmounts.Compare(o.Line.UnitPrice, price, 6) == 0).Take(2).ToList();
        return candidates.Count == 1 ? candidates[0] : null;
    }
}
