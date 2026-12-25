// <copyright file="IntercompanyListings.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Intercompany;

namespace FatturaFacile.Application.Intercompany;

/// <summary>
/// The grid columns of the module.
/// </summary>
public static class IntercompanyListings
{
    /// <summary>Gets the columns of the transaction list.</summary>
    public static GridColumnMap<IntercompanyTransactionLink> Transactions { get; } = new GridColumnMap<IntercompanyTransactionLink>()
        .Add("id", x => x.Id)
        .Add("document_type", x => x.DocumentType)
        .Add("source_document_number", x => x.SourceDocumentNumber)
        .Add("mirror_document_number", x => x.MirrorDocumentNumber)
        .Add("status", x => x.Status)
        .Add("payment_status", x => x.PaymentStatus)
        .Add("currency", x => x.Currency)
        .Add("gross_amount", x => x.GrossAmount)
        .Add("document_date", x => x.DocumentDate)
        .Add("created_at", x => x.CreatedAt);
}
