// <copyright file="CommercialDocumentDraft.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>A commercial document still to be numbered.</summary>
/// <param name="DocumentType">The kind: sale, void or return.</param>
/// <param name="Lines">The lines.</param>
public sealed record CommercialDocumentDraft(string DocumentType, IReadOnlyList<CommercialDocumentLineDraft> Lines)
{
    /// <summary>Gets the payment method.</summary>
    public string? PaymentMethod { get; init; }

    /// <summary>Gets the till sale.</summary>
    public Guid? PosSaleId { get; init; }

    /// <summary>Gets the corrected document.</summary>
    public Guid? RelatedDocumentId { get; init; }

    /// <summary>Gets the buyer.</summary>
    public Guid? CustomerId { get; init; }

    /// <summary>Gets the tax code of the buyer.</summary>
    public string? CustomerFiscalCode { get; init; }

    /// <summary>Gets the VAT number of the buyer.</summary>
    public string? CustomerVatNumber { get; init; }
}
