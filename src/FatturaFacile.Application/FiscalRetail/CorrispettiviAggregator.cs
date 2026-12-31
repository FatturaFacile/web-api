// <copyright file="CorrispettiviAggregator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Adds up the commercial documents by day and VAT rate: sales count, voids and returns are subtracted.</summary>
/// <param name="documents">The documents.</param>
/// <param name="lines">The lines.</param>
public sealed class CorrispettiviAggregator(IRepository<CommercialDocument> documents, IRepository<CommercialDocumentLine> lines)
{
    /// <summary>Gets the totals of a period.</summary>
    /// <param name="from">The first day.</param>
    /// <param name="to">The last day.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The rows ordered by day and rate.</returns>
    public async Task<IReadOnlyList<CorrispettiviRowDto>> BetweenAsync(DateOnly from, DateOnly to, CancellationToken cancellationToken)
    {
        var found = (await documents.ListAsync(d => d.IssueDate >= from && d.IssueDate <= to, cancellationToken).ConfigureAwait(false)).ToDictionary(d => d.Id);
        var ids = found.Keys.ToArray();
        var rows = await lines.ListAsync(l => ids.Contains(l.CommercialDocumentId), cancellationToken).ConfigureAwait(false);
        return
        [
            .. rows
                .Select(line => (Document: found[line.CommercialDocumentId], Line: line))
                .GroupBy(x => (x.Document.IssueDate, x.Line.TaxRate, Nature: x.Line.VatNature ?? string.Empty))
                .OrderBy(g => g.Key.IssueDate)
                .ThenBy(g => g.Key.TaxRate)
                .ThenBy(g => g.Key.Nature, StringComparer.Ordinal)
                .Select(g => Row(g.Key.IssueDate, g.Key.TaxRate, g.Key.Nature, [.. g])),
        ];
    }

    private static CorrispettiviRowDto Row(DateOnly day, decimal rate, string nature, IReadOnlyList<(CommercialDocument Document, CommercialDocumentLine Line)> group)
    {
        var sales = group.Where(x => string.Equals(x.Document.DocumentType, CommercialDocument.SaleType, StringComparison.Ordinal)).Select(x => x.Line).ToList();
        var voids = group.Where(x => string.Equals(x.Document.DocumentType, CommercialDocument.VoidType, StringComparison.Ordinal)).Select(x => x.Line).ToList();
        var returns = group.Where(x => string.Equals(x.Document.DocumentType, CommercialDocument.ReturnType, StringComparison.Ordinal)).Select(x => x.Line).ToList();
        var salesNet = sales.Sum(l => l.NetAmount);
        var salesTax = sales.Sum(l => l.TaxAmount);
        var salesGross = sales.Sum(l => l.GrossAmount);
        return new CorrispettiviRowDto
        {
            BusinessDate = day,
            TaxRate = rate,
            VatNature = nature,
            SalesNet = salesNet,
            SalesTax = salesTax,
            SalesGross = salesGross,
            VoidedGross = voids.Sum(l => l.GrossAmount),
            ReturnedGross = returns.Sum(l => l.GrossAmount),
            TotalNet = salesNet - voids.Sum(l => l.NetAmount) - returns.Sum(l => l.NetAmount),
            TotalTax = salesTax - voids.Sum(l => l.TaxAmount) - returns.Sum(l => l.TaxAmount),
            TotalGross = salesGross - voids.Sum(l => l.GrossAmount) - returns.Sum(l => l.GrossAmount),
            DocumentCount = group.Select(x => x.Document.Id).Distinct().Count(),
        };
    }
}
