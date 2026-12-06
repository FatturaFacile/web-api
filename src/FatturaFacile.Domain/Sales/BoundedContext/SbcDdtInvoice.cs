// <copyright file="SbcDdtInvoice.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Sales.BoundedContext;

#pragma warning disable RCS1085 // The backing fields are assigned by the domain methods while the properties stay init-only.

/// <summary>
/// A DDT, invoice or credit note of the sales bounded context (table "sbc_ddt_invoices").
/// </summary>
public sealed class SbcDdtInvoice : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The status of a document that a deferred summary invoice has taken over.
    /// </summary>
    public const string StatusInvoicedDeferred = "invoiced_deferred";

    private string _status = string.Empty;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the dossier identifier.
    /// </summary>
    public Guid? DossierId { get; init; }

    /// <summary>
    /// Gets the sales order identifier.
    /// </summary>
    public Guid? SalesOrderId { get; init; }

    /// <summary>
    /// Gets the related document identifier.
    /// </summary>
    public Guid? RelatedDocumentId { get; init; }

    /// <summary>
    /// Gets the document kind.
    /// </summary>
    public string DocumentKind { get; init; } = string.Empty;

    /// <summary>
    /// Gets the document number.
    /// </summary>
    public string DocumentNumber { get; init; } = string.Empty;

    /// <summary>
    /// Gets the SDI doc type.
    /// </summary>
    public string? SdiDocType { get; init; }

    /// <summary>
    /// Gets the QR bill reference.
    /// </summary>
    public string? QrBillReference { get; init; }

    /// <summary>
    /// Gets the grouped DDT numbers.
    /// </summary>
    public string? GroupedDdtNumbers { get; init; }

    /// <summary>
    /// Gets or initializes a value indicating whether the record is drop shipping.
    /// </summary>
    public bool IsDropShipping { get; init; }

    /// <summary>
    /// Gets the drop ship supplier name.
    /// </summary>
    public string? DropShipSupplierName { get; init; }

    /// <summary>
    /// Gets the currency.
    /// </summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>
    /// Gets the total net.
    /// </summary>
    public decimal TotalNet { get; init; }

    /// <summary>
    /// Gets the total tax.
    /// </summary>
    public decimal TotalTax { get; init; }

    /// <summary>
    /// Gets the total gross.
    /// </summary>
    public decimal TotalGross { get; init; }

    /// <summary>
    /// Gets the issue date.
    /// </summary>
    public DateOnly IssueDate { get; init; }

    /// <summary>
    /// Gets the status.
    /// </summary>
    public string Status
    {
        get => _status;
        init => _status = value;
    }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Marks the document as invoiced by a deferred summary invoice.
    /// </summary>
    public void MarkInvoicedDeferred() => _status = StatusInvoicedDeferred;
}
