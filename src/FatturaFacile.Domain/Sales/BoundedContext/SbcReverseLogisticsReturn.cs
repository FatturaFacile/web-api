// <copyright file="SbcReverseLogisticsReturn.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Sales.BoundedContext;

/// <summary>
/// A reverse logistics return of the sales bounded context (table "sbc_reverse_logistics_returns").
/// </summary>
public sealed class SbcReverseLogisticsReturn : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the dossier identifier.
    /// </summary>
    public Guid? DossierId { get; init; }

    /// <summary>
    /// Gets the original invoice identifier.
    /// </summary>
    public Guid? OriginalInvoiceId { get; init; }

    /// <summary>
    /// Gets the credit note document identifier.
    /// </summary>
    public Guid? CreditNoteDocumentId { get; init; }

    /// <summary>
    /// Gets the RMA number.
    /// </summary>
    public string RmaNumber { get; init; } = string.Empty;

    /// <summary>
    /// Gets the return reason.
    /// </summary>
    public string ReturnReason { get; init; } = string.Empty;

    /// <summary>
    /// Gets or initializes a value indicating whether the record is advance cross shipping.
    /// </summary>
    public bool IsAdvanceCrossShipping { get; init; }

    /// <summary>
    /// Gets the replacement shipment ref.
    /// </summary>
    public string? ReplacementShipmentRef { get; init; }

    /// <summary>
    /// Gets the b stock grade.
    /// </summary>
    public string BStockGrade { get; init; } = string.Empty;

    /// <summary>
    /// Gets the inventory disposition.
    /// </summary>
    public string InventoryDisposition { get; init; } = string.Empty;

    /// <summary>
    /// Gets the original invoice date.
    /// </summary>
    public DateOnly? OriginalInvoiceDate { get; init; }

    /// <summary>
    /// Gets the days since invoice.
    /// </summary>
    public int DaysSinceInvoice { get; init; }

    /// <summary>
    /// Gets or initializes a value indicating whether the Art. 26 DPR 633 72 VAT recoverable applies.
    /// </summary>
    public bool Art26Dpr63372VatRecoverable { get; init; }

    /// <summary>
    /// Gets the Art. 26 compliance note.
    /// </summary>
    public string? Art26ComplianceNote { get; init; }

    /// <summary>
    /// Gets the return net amount.
    /// </summary>
    public decimal ReturnNetAmount { get; init; }

    /// <summary>
    /// Gets the return VAT amount.
    /// </summary>
    public decimal ReturnVatAmount { get; init; }

    /// <summary>
    /// Gets the credit note gross amount.
    /// </summary>
    public decimal CreditNoteGrossAmount { get; init; }

    /// <summary>
    /// Gets the currency.
    /// </summary>
    public string Currency { get; init; } = string.Empty;

    /// <summary>
    /// Gets the status.
    /// </summary>
    public string Status { get; init; } = string.Empty;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
