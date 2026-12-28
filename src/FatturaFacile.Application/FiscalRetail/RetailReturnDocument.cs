// <copyright file="RetailReturnDocument.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.FiscalRetail;
using FatturaFacile.Domain.PointOfSale;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>The return document of the commercial document of a returned sale.</summary>
/// <param name="documents">The documents.</param>
/// <param name="lines">The document lines.</param>
/// <param name="issuer">The one issue path.</param>
public sealed class RetailReturnDocument(
    IRepository<CommercialDocument> documents,
    IRepository<CommercialDocumentLine> lines,
    CommercialDocumentIssuer issuer)
{
    /// <summary>
    /// Stages the return document. The document of a sale has one line per sale line, in the order of the sale. Nothing is
    /// staged when the sale has no document, it was voided, or the quantities were already corrected on the document.
    /// </summary>
    /// <param name="saleId">The sale.</param>
    /// <param name="sold">The sale lines, by position.</param>
    /// <param name="returned">The lines given back.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The staged document, or null.</returns>
    public Task<Guid?> StageAsync(Guid saleId, IReadOnlyList<PosOrderLine> sold, IReadOnlyList<RetailReturnLine> returned, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(sold);
        ArgumentNullException.ThrowIfNull(returned);
        return StageCoreAsync(saleId, sold, returned, cancellationToken);
    }

    private async Task<Guid?> StageCoreAsync(Guid saleId, IReadOnlyList<PosOrderLine> sold, IReadOnlyList<RetailReturnLine> returned, CancellationToken cancellationToken)
    {
        var found = await documents.ListAsync(d => d.PosSaleId == saleId && d.DocumentType == CommercialDocument.SaleType, cancellationToken).ConfigureAwait(false);
        if (found.Count == 0)
        {
            return null;
        }

        var sale = found[0];
        if (await documents.AnyAsync(d => d.RelatedDocumentId == sale.Id && d.DocumentType == CommercialDocument.VoidType, cancellationToken).ConfigureAwait(false))
        {
            return null;
        }

        var issued = (await lines.ListAsync(l => l.CommercialDocumentId == sale.Id, cancellationToken).ConfigureAwait(false))
            .OrderBy(l => l.Position)
            .ToList();
        var ids = issued.Select(l => (Guid?)l.Id).ToArray();
        var earlier = (await lines.ListAsync(l => ids.Contains(l.SourceLineId), cancellationToken).ConfigureAwait(false)).ToLookup(l => l.SourceLineId!.Value);
        var parts = new List<CommercialDocumentLineDraft>();
        for (var index = 0; index < sold.Count && index < issued.Count; index++)
        {
            var given = returned.FirstOrDefault(r => r.PosSaleItemId == sold[index].Id);
            if (given is null)
            {
                continue;
            }

            IReadOnlyList<CommercialDocumentLine> corrected = [.. earlier[issued[index].Id]];
            var quantity = Math.Min(given.Quantity, issued[index].Quantity - corrected.Sum(c => c.Quantity));
            if (quantity > 0m)
            {
                parts.Add(CommercialDocumentCorrections.Part(issued[index], quantity, corrected));
            }
        }

        if (parts.Count == 0)
        {
            return null;
        }

        var document = await issuer.StageAsync(CommercialDocumentCorrections.Of(sale, CommercialDocument.ReturnType, parts), cancellationToken).ConfigureAwait(false);
        return document.Id;
    }
}
