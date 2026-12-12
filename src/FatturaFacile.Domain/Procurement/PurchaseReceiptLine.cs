// <copyright file="PurchaseReceiptLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Procurement;

/// <summary>
/// One line of a goods receipt (table "purchase_receipt_lines"): the quantities received, accepted and rejected for an
/// order line, with their lot and serial numbers.
/// </summary>
/// <param name="purchaseReceiptId">The receipt.</param>
/// <param name="purchaseOrderLineId">The order line the goods were received for.</param>
/// <param name="quantityReceived">The quantity that arrived.</param>
/// <param name="quantityAccepted">The quantity accepted.</param>
/// <param name="quantityRejected">The quantity rejected.</param>
public sealed class PurchaseReceiptLine(Guid purchaseReceiptId, Guid purchaseOrderLineId, decimal quantityReceived, decimal quantityAccepted, decimal quantityRejected)
    : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The inspection status of a line that needs no inspection.
    /// </summary>
    public const string NotRequiredInspection = "not_required";

    /// <summary>
    /// The inspection status of a line that waits for the inspection.
    /// </summary>
    public const string PendingInspection = "pending";

    /// <summary>
    /// The inspection status of a line whose whole quarantined quantity was released.
    /// </summary>
    public const string PassedInspection = "passed";

    /// <summary>
    /// The inspection status of a line of which only a part of the quarantined quantity was released.
    /// </summary>
    public const string PartialInspection = "partial";

    /// <summary>
    /// The inspection status of a line of which nothing was released.
    /// </summary>
    public const string FailedInspection = "failed";

    /// <summary>
    /// The maximum length of the notes of an inspection.
    /// </summary>
    public const int InspectionNotesMaxLength = 2000;

    /// <summary>
    /// The maximum length of a lot number and of a serial number.
    /// </summary>
    public const int IdentifierMaxLength = 100;

    /// <summary>
    /// The maximum length of the rejection reason.
    /// </summary>
    public const int ReasonMaxLength = 500;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the receipt.
    /// </summary>
    public Guid PurchaseReceiptId { get; } = purchaseReceiptId;

    /// <summary>
    /// Gets the order line the goods were received for.
    /// </summary>
    public Guid PurchaseOrderLineId { get; } = purchaseOrderLineId;

    /// <summary>
    /// Gets the quantity that arrived.
    /// </summary>
    public decimal QuantityReceived { get; } = quantityReceived;

    /// <summary>
    /// Gets the quantity accepted.
    /// </summary>
    public decimal QuantityAccepted { get; } = quantityAccepted;

    /// <summary>
    /// Gets the quantity rejected.
    /// </summary>
    public decimal QuantityRejected { get; } = quantityRejected;

    /// <summary>
    /// Gets the lot number.
    /// </summary>
    public string? LotNumber { get; private set; }

    /// <summary>
    /// Gets the first serial number.
    /// </summary>
    public string? SerialNumber { get; private set; }

    /// <summary>
    /// Gets the JSON list of the serial numbers, or <see langword="null"/> when there are none.
    /// </summary>
    public string? SerialNumbers { get; private set; }

    /// <summary>
    /// Gets the warehouse location the goods went to.
    /// </summary>
    public Guid? WarehouseLocationId { get; private set; }

    /// <summary>
    /// Gets the bin the goods were booked into.
    /// </summary>
    public Guid? WarehouseBinId { get; private set; }

    /// <summary>
    /// Gets the reason the goods were rejected.
    /// </summary>
    public string? RejectionReason { get; private set; }

    /// <summary>
    /// Gets the unit cost in the accounting currency.
    /// </summary>
    public decimal? UnitCost { get; private set; }

    /// <summary>
    /// Gets the inspection status of the line.
    /// </summary>
    public string InspectionStatus { get; private set; } = NotRequiredInspection;

    /// <summary>
    /// Gets the quantity released by the inspection.
    /// </summary>
    public decimal QuantityReleased { get; private set; }

    /// <summary>
    /// Gets the quantity returned to the supplier.
    /// </summary>
    public decimal QuantityReturned { get; private set; }

    /// <summary>
    /// Gets the landed costs allocated to the line.
    /// </summary>
    public decimal LandedCostAmount { get; private set; }

    /// <summary>
    /// Gets the notes of the inspection.
    /// </summary>
    public string? InspectionNotes { get; private set; }

    /// <summary>
    /// Gets the quantity that can still be returned to the supplier.
    /// </summary>
    public decimal Returnable => QuantityAccepted - QuantityReturned;

    /// <summary>
    /// Gets the accepted quantity that still sits in quarantine: the accepted quantity less what went back to the supplier.
    /// </summary>
    public decimal InQuarantine => QuantityAccepted - QuantityReturned;

    /// <summary>
    /// Gets a value indicating whether the line still waits for its inspection.
    /// </summary>
    public bool IsInspectionPending => string.Equals(InspectionStatus, PendingInspection, StringComparison.Ordinal);

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Stores the traceability of the goods.
    /// </summary>
    /// <param name="lotNumber">The lot number, or <see langword="null"/>.</param>
    /// <param name="serialNumber">The first serial number, or <see langword="null"/>.</param>
    /// <param name="serialNumbersJson">The JSON list of the serial numbers, or <see langword="null"/>.</param>
    /// <param name="warehouseLocationId">The location, or <see langword="null"/>.</param>
    /// <param name="rejectionReason">The rejection reason, or <see langword="null"/>.</param>
    public void Trace(string? lotNumber, string? serialNumber, string? serialNumbersJson, Guid? warehouseLocationId, string? rejectionReason)
    {
        LotNumber = CatalogText.Optional(lotNumber, IdentifierMaxLength, nameof(lotNumber));
        SerialNumber = CatalogText.Optional(serialNumber, IdentifierMaxLength, nameof(serialNumber));
        SerialNumbers = serialNumbersJson;
        WarehouseLocationId = warehouseLocationId;
        RejectionReason = CatalogText.Optional(rejectionReason, ReasonMaxLength, nameof(rejectionReason));
    }

    /// <summary>
    /// Stores the valuation and the inspection state of the line.
    /// </summary>
    /// <param name="unitCost">The unit cost in the accounting currency.</param>
    /// <param name="inspectionRequired">Whether the line waits for an inspection.</param>
    public void Value(decimal unitCost, bool inspectionRequired)
    {
        UnitCost = unitCost;
        InspectionStatus = inspectionRequired ? PendingInspection : NotRequiredInspection;
    }

    /// <summary>
    /// Records the bin the goods were booked into.
    /// </summary>
    /// <param name="binId">The bin.</param>
    public void Book(Guid binId) => WarehouseBinId = binId;

    /// <summary>
    /// Records goods of the line sent back to the supplier.
    /// </summary>
    /// <param name="quantity">The quantity returned.</param>
    public void RecordReturned(decimal quantity) => QuantityReturned += quantity;

    /// <summary>
    /// Records the outcome of the inspection: the status follows from the released quantity (all of the quarantined
    /// quantity is passed, a part is partial, nothing is failed).
    /// </summary>
    /// <param name="released">The quantity released from quarantine, between zero and <see cref="InQuarantine"/>.</param>
    /// <param name="notes">The notes of the inspector, or <see langword="null"/>.</param>
    /// <returns>The status of the line.</returns>
    public string Inspect(decimal released, string? notes)
    {
        ArgumentOutOfRangeException.ThrowIfNegative(released);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(released, InQuarantine);
        QuantityReleased = released;
        InspectionNotes = CatalogText.Optional(notes, InspectionNotesMaxLength, nameof(notes));
        InspectionStatus = FailedInspection;
        if (released == InQuarantine)
        {
            InspectionStatus = PassedInspection;
        }
        else if (released > 0m)
        {
            InspectionStatus = PartialInspection;
        }

        return InspectionStatus;
    }

    /// <summary>
    /// Adds a posted landed cost share to the line.
    /// </summary>
    /// <param name="amount">The allocated amount.</param>
    public void AddLandedCost(decimal amount) => LandedCostAmount += amount;
}
