// <copyright file="CommercialDocumentCorrections.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Reads the sale document a void or return corrects.</summary>
public static class CommercialDocumentCorrections
{
    /// <summary>Gets the sale with its lines.</summary>
    /// <param name="documents">The documents.</param>
    /// <param name="lines">The lines.</param>
    /// <param name="id">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The sale and its lines.</returns>
    /// <exception cref="EntityNotFoundException">The document does not exist in the tenant.</exception>
    /// <exception cref="BusinessRuleViolationException">The document is not a sale.</exception>
    public static Task<(CommercialDocument Sale, IReadOnlyList<CommercialDocumentLine> Lines)> SaleAsync(
        IRepository<CommercialDocument> documents,
        IRepository<CommercialDocumentLine> lines,
        Guid id,
        CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(documents);
        ArgumentNullException.ThrowIfNull(lines);
        return SaleCoreAsync(documents, lines, id, cancellationToken);
    }

    /// <summary>A correction of a sale, carrying its buyer and payment method.</summary>
    /// <param name="sale">The sale.</param>
    /// <param name="documentType">Void or return.</param>
    /// <param name="corrected">The lines.</param>
    /// <returns>The draft.</returns>
    public static CommercialDocumentDraft Of(CommercialDocument sale, string documentType, IReadOnlyList<CommercialDocumentLineDraft> corrected)
    {
        ArgumentNullException.ThrowIfNull(sale);
        return new CommercialDocumentDraft(documentType, corrected)
        {
            RelatedDocumentId = sale.Id,
            PaymentMethod = sale.PaymentMethod,
            CustomerId = sale.CustomerId,
            CustomerFiscalCode = sale.CustomerFiscalCode,
            CustomerVatNumber = sale.CustomerVatNumber,
        };
    }

    /// <summary>Gets the part of a sold line that a return corrects; the last part takes what is left.</summary>
    /// <param name="sold">The line of the sale document.</param>
    /// <param name="quantity">The quantity returned.</param>
    /// <param name="returned">The earlier returns of the line.</param>
    /// <returns>The line of the return document.</returns>
    public static CommercialDocumentLineDraft Part(CommercialDocumentLine sold, decimal quantity, IReadOnlyList<CommercialDocumentLine> returned)
    {
        ArgumentNullException.ThrowIfNull(sold);
        ArgumentNullException.ThrowIfNull(returned);
        var open = sold.Quantity - returned.Sum(r => r.Quantity);

        // The last part takes what is left, so the returns of a line add up to the cent.
        var net = quantity == open ? sold.NetAmount - returned.Sum(r => r.NetAmount) : Math.Round(sold.NetAmount * quantity / sold.Quantity, 2, MidpointRounding.AwayFromZero);
        var tax = quantity == open ? sold.TaxAmount - returned.Sum(r => r.TaxAmount) : Math.Round(sold.TaxAmount * quantity / sold.Quantity, 2, MidpointRounding.AwayFromZero);
        return new CommercialDocumentLineDraft(sold.Description, quantity, sold.UnitPrice, sold.TaxRate, sold.VatNature, net, tax) { SourceLineId = sold.Id };
    }

    private static async Task<(CommercialDocument Sale, IReadOnlyList<CommercialDocumentLine> Lines)> SaleCoreAsync(
        IRepository<CommercialDocument> documents,
        IRepository<CommercialDocumentLine> lines,
        Guid id,
        CancellationToken cancellationToken)
    {
        var sale = await documents.GetByIdAsync(id, cancellationToken).ConfigureAwait(false)
            ?? throw EntityNotFoundException.For(nameof(CommercialDocument), id);
        if (!string.Equals(sale.DocumentType, CommercialDocument.SaleType, StringComparison.Ordinal))
        {
            throw new BusinessRuleViolationException("commercial_document_not_a_sale", "Only a sale document can be corrected.");
        }

        var rows = await lines.ListAsync(l => l.CommercialDocumentId == id, cancellationToken).ConfigureAwait(false);
        return (sale, [.. rows.OrderBy(l => l.Position)]);
    }
}
