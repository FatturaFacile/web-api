// <copyright file="PosOrder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.PointOfSale;

/// <summary>An order rung up at a till (table "pos_orders").</summary>
public sealed class PosOrder : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the shift.</summary>
    public Guid PosSessionId { get; set; }

    /// <summary>Gets or sets the till that sold it.</summary>
    public Guid PosTerminalId { get; set; }

    /// <summary>Gets or sets the progressive number of the sale on its till; null while the cart is open.</summary>
    public int? SequenceNumber { get; set; }

    /// <summary>Gets or sets the number.</summary>
    public string? OrderNumber { get; set; }

    /// <summary>Gets or sets the client key.</summary>
    public Guid ClientOfflineUuid { get; set; }

    /// <summary>Gets or sets the customer.</summary>
    public Guid? CustomerId { get; set; }

    /// <summary>Gets or sets the price list.</summary>
    public Guid? PriceListId { get; set; }

    /// <summary>Gets or sets the net total.</summary>
    public decimal SubtotalNet { get; set; }

    /// <summary>Gets or sets the VAT total.</summary>
    public decimal TotalVat { get; set; }

    /// <summary>Gets or sets the gross total.</summary>
    public decimal TotalGross { get; set; }

    /// <summary>Gets or sets the signed Swiss cash rounding.</summary>
    public decimal CashRoundingAdjustment { get; set; }

    /// <summary>Gets or sets the change.</summary>
    public decimal ChangeGiven { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = PosOrderStatuses.Draft;

    /// <summary>Gets or sets the fiscal document type.</summary>
    public string DocumentType { get; set; } = "receipt";

    /// <summary>Gets or sets the invoice.</summary>
    public Guid? LinkedInvoiceId { get; set; }

    /// <summary>Gets or sets the commercial document.</summary>
    public Guid? CommercialDocumentId { get; set; }

    /// <summary>Gets or sets when the order was issued.</summary>
    public DateTime? IssuedAt { get; set; }

    /// <summary>Gets or sets the note.</summary>
    public string? Note { get; set; }

    /// <summary>Gets or sets the table label.</summary>
    public string? TableLabel { get; set; }

    /// <summary>Gets or sets a value indicating whether the offline sync found a conflict.</summary>
    public bool SyncConflict { get; set; }

    /// <summary>Gets or sets the conflict description as JSON.</summary>
    public string? ConflictDetails { get; set; }

    /// <summary>Gets or sets the receipt number the till printed while offline.</summary>
    public string? OfflineReceiptNumber { get; set; }

    /// <summary>Gets or sets when an offline sale was taken in by the server.</summary>
    public DateTime? SyncedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
