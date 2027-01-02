// <copyright file="SupplierAsn.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.SupplierPortals;

/// <summary>
/// An advance shipping notice: what a supplier announces before the goods arrive.
/// </summary>
public sealed class SupplierAsn : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc />
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets or sets the supplier.
    /// </summary>
    public Guid SupplierId { get; set; }

    /// <summary>
    /// Gets or sets the order.
    /// </summary>
    public Guid PurchaseOrderId { get; set; }

    /// <summary>
    /// Gets or sets the notice number.
    /// </summary>
    public string AsnNumber { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the delivery note number of the supplier.
    /// </summary>
    public string SupplierDdtNumber { get; set; } = string.Empty;

    /// <summary>
    /// Gets or sets the delivery note date.
    /// </summary>
    public DateOnly? SupplierDdtDate { get; set; }

    /// <summary>
    /// Gets or sets the shipping day.
    /// </summary>
    public DateOnly ShipDate { get; set; }

    /// <summary>
    /// Gets or sets the expected arrival.
    /// </summary>
    public DateOnly? ExpectedArrivalDate { get; set; }

    /// <summary>
    /// Gets or sets the carrier.
    /// </summary>
    public string? CarrierName { get; set; }

    /// <summary>
    /// Gets or sets the tracking number.
    /// </summary>
    public string? TrackingNumber { get; set; }

    /// <summary>
    /// Gets or sets the packages.
    /// </summary>
    public int? PackagesCount { get; set; }

    /// <summary>
    /// Gets or sets the gross weight.
    /// </summary>
    public decimal? GrossWeightKg { get; set; }

    /// <summary>
    /// Gets or sets the status, one of <see cref="SupplierAsnStatuses"/>.
    /// </summary>
    public string Status { get; set; } = SupplierAsnStatuses.Draft;

    /// <summary>
    /// Gets or sets the notes.
    /// </summary>
    public string? Notes { get; set; }

    /// <summary>
    /// Gets or sets the portal user who created it.
    /// </summary>
    public Guid? CreatedByUserId { get; set; }

    /// <summary>
    /// Gets or sets when it was submitted.
    /// </summary>
    public DateTime? SubmittedAt { get; set; }

    /// <summary>
    /// Gets or sets when receiving started.
    /// </summary>
    public DateTime? ReceivingStartedAt { get; set; }

    /// <summary>
    /// Gets or sets when everything was received.
    /// </summary>
    public DateTime? ReceivedAt { get; set; }

    /// <summary>
    /// Gets or sets when it was cancelled.
    /// </summary>
    public DateTime? CancelledAt { get; set; }

    /// <summary>
    /// Gets or sets why it was cancelled.
    /// </summary>
    public string? CancelReason { get; set; }

    /// <summary>
    /// Gets or sets the last goods receipt booked on it.
    /// </summary>
    public Guid? LastPurchaseReceiptId { get; set; }

    /// <inheritdoc />
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
