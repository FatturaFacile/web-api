// <copyright file="RfqLegacyComparisonBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.Common;
using FatturaFacile.Domain.Buying.Rfqs;
using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.Application.Procurement.Rfqs;

/// <summary>
/// Builds the legacy quote comparison of an RFQ: the quotes ranked by total, and for each RFQ line the offers ranked by unit
/// price.
/// </summary>
public static class RfqLegacyComparisonBuilder
{
    /// <summary>
    /// Builds the comparison.
    /// </summary>
    /// <param name="rfq">The RFQ.</param>
    /// <param name="lines">The RFQ lines.</param>
    /// <param name="quotes">The quotes of the RFQ.</param>
    /// <param name="quoteLines">The lines of the quotes, by quote.</param>
    /// <param name="suppliers">The suppliers by identifier.</param>
    /// <returns>The comparison.</returns>
    public static IReadOnlyDictionary<string, object?> Build(
        Rfq rfq,
        IReadOnlyList<RfqLine> lines,
        IReadOnlyList<RfqBid> quotes,
        IReadOnlyDictionary<Guid, IReadOnlyList<RfqBidLine>> quoteLines,
        IReadOnlyDictionary<Guid, Supplier> suppliers)
    {
        ArgumentNullException.ThrowIfNull(rfq);
        ArgumentNullException.ThrowIfNull(lines);
        ArgumentNullException.ThrowIfNull(quotes);
        ArgumentNullException.ThrowIfNull(quoteLines);
        ArgumentNullException.ThrowIfNull(suppliers);
        var ranked = quotes.OrderBy(q => q.TotalAmount).ThenBy(q => q.CreatedAt).ThenBy(q => q.Id).ToList();
        var lineCount = lines.Count;
        var summaries = ranked.ConvertAll(q => Summary(q, quoteLines.GetValueOrDefault(q.Id, []), lineCount, suppliers.GetValueOrDefault(q.SupplierId)));
        return new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["rfq_id"] = rfq.Id,
            ["lines"] = lines.OrderBy(l => l.LineNumber).Select(l => LineOffers(l, ranked, quoteLines)).ToList(),
            ["quotes"] = summaries,
            ["recommended_quote_id"] = summaries.FirstOrDefault(s => (bool)s["covers_all_lines"]!)?["quote_id"],
        };
    }

    private static Dictionary<string, object?> Summary(RfqBid quote, IReadOnlyList<RfqBidLine> lines, int lineCount, Supplier? supplier) => new(StringComparer.Ordinal)
    {
        ["quote_id"] = quote.Id,
        ["supplier_id"] = quote.SupplierId,
        ["supplier_name"] = supplier?.CompanyName,
        ["supplier_rating"] = supplier?.Rating,
        ["total_amount"] = ProcurementDecimal.Text(quote.TotalAmount, 2),
        ["lead_time_days"] = quote.LeadTimeDays,
        ["valid_until"] = quote.ValidUntil,
        ["lines_quoted"] = lines.Count,
        ["covers_all_lines"] = lines.Select(l => l.RfqLineId).Distinct().Take(lineCount + 1).Count() == lineCount,
        ["status"] = quote.Status,
    };

    private static Dictionary<string, object?> LineOffers(RfqLine line, IReadOnlyList<RfqBid> quotes, IReadOnlyDictionary<Guid, IReadOnlyList<RfqBidLine>> quoteLines)
    {
        var offers = quotes
            .SelectMany(q => quoteLines.GetValueOrDefault(q.Id, []).Where(l => l.RfqLineId == line.Id).Select(l => (Quote: q, Line: l)))
            .OrderBy(o => o.Line.UnitPrice)
            .Select(o => new Dictionary<string, object?>(StringComparer.Ordinal)
            {
                ["quote_id"] = o.Quote.Id,
                ["supplier_id"] = o.Quote.SupplierId,
                ["unit_price"] = ProcurementDecimal.Text(o.Line.UnitPrice, 4),
                ["line_total"] = ProcurementDecimal.Text(o.Line.LineTotal, 2),
                ["lead_time_days"] = o.Line.LeadTimeDays,
            })
            .ToList();
        return new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["rfq_line_id"] = line.Id,
            ["description"] = line.Description,
            ["quantity"] = ProcurementDecimal.Text(line.Quantity, 4),
            ["offers"] = offers,
            ["best_unit_price"] = offers.FirstOrDefault()?["unit_price"],
        };
    }
}
