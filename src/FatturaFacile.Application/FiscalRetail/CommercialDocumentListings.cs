// <copyright file="CommercialDocumentListings.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>The grid columns of the commercial documents.</summary>
public static class CommercialDocumentListings
{
    /// <summary>Gets the columns of the document list.</summary>
    public static GridColumnMap<CommercialDocument> Documents { get; } = new GridColumnMap<CommercialDocument>()
        .Add("document_number", x => x.DocumentNumber)
        .Add("document_type", x => x.DocumentType)
        .Add("issue_date", x => x.IssueDate)
        .Add("payment_method", x => x.PaymentMethod)
        .Add("total_gross", x => x.TotalGross)
        .Add("gateway_status", x => x.GatewayStatus)
        .Add("created_at", x => x.CreatedAt);
}
