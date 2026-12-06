// <copyright file="IssueDdtInvoiceCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Sales.BoundedContext.DdtInvoices;

/// <summary>
/// Issues a DDT, a deferred summary invoice, a credit note or a debit note ("POST /api/v1/sales-bounded-context/ddt-invoices").
/// </summary>
public sealed record IssueDdtInvoiceCommand : ICommand<SbcDdtInvoiceDto>, ITransactionalRequest
{
    /// <summary>
    /// Gets the dossier identifier.
    /// </summary>
    public Optional<Guid?> DossierId { get; init; }

    /// <summary>
    /// Gets the sales order identifier.
    /// </summary>
    public Optional<Guid?> SalesOrderId { get; init; }

    /// <summary>
    /// Gets the related document identifier.
    /// </summary>
    public Optional<Guid?> RelatedDocumentId { get; init; }

    /// <summary>
    /// Gets the document kind (required).
    /// </summary>
    public Optional<string?> DocumentKind { get; init; }

    /// <summary>
    /// Gets the document number.
    /// </summary>
    public Optional<string?> DocumentNumber { get; init; }

    /// <summary>
    /// Gets the grouped DDT numbers.
    /// </summary>
    public Optional<IReadOnlyList<string>?> GroupedDdtNumbers { get; init; }

    /// <summary>
    /// Gets the is drop shipping.
    /// </summary>
    public Optional<bool?> IsDropShipping { get; init; }

    /// <summary>
    /// Gets the drop ship supplier name.
    /// </summary>
    public Optional<string?> DropShipSupplierName { get; init; }

    /// <summary>
    /// Gets the currency.
    /// </summary>
    public Optional<string?> Currency { get; init; }

    /// <summary>
    /// Gets the total net.
    /// </summary>
    public Optional<decimal?> TotalNet { get; init; }

    /// <summary>
    /// Gets the total tax.
    /// </summary>
    public Optional<decimal?> TotalTax { get; init; }

    /// <summary>
    /// Gets the tax rate.
    /// </summary>
    public Optional<decimal?> TaxRate { get; init; }

    /// <summary>
    /// Gets the issue date.
    /// </summary>
    public Optional<DateOnly?> IssueDate { get; init; }
}
