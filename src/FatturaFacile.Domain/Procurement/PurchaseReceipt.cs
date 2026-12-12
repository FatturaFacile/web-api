// <copyright file="PurchaseReceipt.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Procurement;

/// <summary>
/// A goods receipt note of the procurement module (table "purchase_receipts"): the goods a supplier delivered against a
/// purchase order. The receipts of the purchasing API live in "goods_receipts".
/// </summary>
/// <param name="purchaseOrderId">The order the goods were delivered for.</param>
/// <param name="receiptNumber">The number of the receipt.</param>
/// <param name="receivedDate">The day the goods arrived.</param>
/// <param name="receivedByUserId">The user who received the goods.</param>
public sealed class PurchaseReceipt(Guid purchaseOrderId, string receiptNumber, DateOnly receivedDate, Guid receivedByUserId)
    : BaseEnterpriseEntity, ITenantEntity, ICompanyEntity
{
    /// <summary>
    /// The inspection status of a receipt that passed (the default).
    /// </summary>
    public const string PassedInspection = "passed";

    /// <summary>
    /// The inspection status of a receipt that waits for the inspection.
    /// </summary>
    public const string PendingInspection = "pending";

    /// <summary>
    /// The inspection status of a receipt whose lines all failed.
    /// </summary>
    public const string FailedInspection = "failed";

    /// <summary>
    /// The inspection status of a receipt whose lines were inspected with mixed outcomes.
    /// </summary>
    public const string ConditionalInspection = "conditional";

    /// <summary>
    /// The maximum length of the supplier delivery note reference.
    /// </summary>
    public const int DeliveryNoteMaxLength = 100;

    /// <summary>
    /// The maximum length of the notes.
    /// </summary>
    public const int NotesMaxLength = 2000;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <inheritdoc/>
    public Guid? CompanyId { get; private set; }

    /// <summary>
    /// Gets the order the goods were delivered for.
    /// </summary>
    public Guid PurchaseOrderId { get; } = purchaseOrderId;

    /// <summary>
    /// Gets the number of the receipt.
    /// </summary>
    public string ReceiptNumber { get; } = CatalogText.Required(receiptNumber, 255, nameof(receiptNumber));

    /// <summary>
    /// Gets the reference of the delivery note of the supplier.
    /// </summary>
    public string? SupplierDeliveryNoteRef { get; private set; }

    /// <summary>
    /// Gets the day the goods arrived.
    /// </summary>
    public DateOnly ReceivedDate { get; } = receivedDate;

    /// <summary>
    /// Gets the user who received the goods.
    /// </summary>
    public Guid ReceivedByUserId { get; } = receivedByUserId;

    /// <summary>
    /// Gets the warehouse the goods went to.
    /// </summary>
    public Guid? WarehouseId { get; private set; }

    /// <summary>
    /// Gets the inspection status.
    /// </summary>
    public string? InspectionStatus { get; private set; } = PassedInspection;

    /// <summary>
    /// Gets the notes.
    /// </summary>
    public string? Notes { get; private set; }

    /// <summary>
    /// Gets a value indicating whether the goods wait for a quality inspection.
    /// </summary>
    public bool InspectionRequired { get; private set; }

    /// <summary>
    /// Gets the moment the goods were inspected.
    /// </summary>
    public DateTime? InspectedAt { get; private set; }

    /// <summary>
    /// Gets the user who inspected the goods.
    /// </summary>
    public Guid? InspectedBy { get; private set; }

    /// <summary>
    /// Gets the landed costs allocated to the receipt.
    /// </summary>
    public decimal LandedCostAmount { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Records the warehouse the goods went to.
    /// </summary>
    /// <param name="warehouseId">The warehouse.</param>
    public void AssignWarehouse(Guid warehouseId) => WarehouseId = warehouseId;

    /// <inheritdoc/>
    public void AssignCompany(Guid? companyId) => CompanyId = companyId;

    /// <summary>
    /// Stores the delivery details of the receipt: a receipt that requires an inspection waits for it, any other one keeps
    /// the status the request gave.
    /// </summary>
    /// <param name="deliveryNoteRef">The delivery note of the supplier, or <see langword="null"/>.</param>
    /// <param name="warehouseId">The warehouse, or <see langword="null"/>.</param>
    /// <param name="inspectionRequired">Whether the goods wait for an inspection.</param>
    /// <param name="inspectionStatus">The inspection status of a receipt that needs none, or <see langword="null"/> for passed.</param>
    /// <param name="notes">The notes, or <see langword="null"/>.</param>
    public void Describe(string? deliveryNoteRef, Guid? warehouseId, bool inspectionRequired, string? inspectionStatus, string? notes)
    {
        SupplierDeliveryNoteRef = CatalogText.Optional(deliveryNoteRef, DeliveryNoteMaxLength, nameof(deliveryNoteRef));
        WarehouseId = warehouseId;
        InspectionRequired = inspectionRequired;
        InspectionStatus = inspectionRequired ? PendingInspection : inspectionStatus ?? PassedInspection;
        Notes = CatalogText.Optional(notes, NotesMaxLength, nameof(notes));
    }

    /// <summary>
    /// Derives the inspection status of the receipt from the statuses of its lines and stamps the inspector: it stays
    /// pending while a line waits, is passed or failed when all lines are, and conditional otherwise.
    /// </summary>
    /// <param name="lineStatuses">The inspection status of every line of the receipt.</param>
    /// <param name="inspectedBy">The inspector.</param>
    /// <param name="at">The moment of the inspection.</param>
    /// <returns>The status of the receipt.</returns>
    public string RecordInspection(IReadOnlyCollection<string> lineStatuses, Guid inspectedBy, DateTime at)
    {
        ArgumentNullException.ThrowIfNull(lineStatuses);
        var distinct = lineStatuses.Distinct(StringComparer.Ordinal).ToList();
        var pending = distinct.Contains(PurchaseReceiptLine.PendingInspection, StringComparer.Ordinal);
        InspectionStatus = ConditionalInspection;
        if (pending)
        {
            InspectionStatus = PendingInspection;
        }
        else if (distinct is [PurchaseReceiptLine.PassedInspection])
        {
            InspectionStatus = PassedInspection;
        }
        else if (distinct is [PurchaseReceiptLine.FailedInspection])
        {
            InspectionStatus = FailedInspection;
        }

        InspectedAt = pending ? null : at;
        InspectedBy = inspectedBy;
        return InspectionStatus;
    }

    /// <summary>
    /// Adds a posted landed cost share to the receipt.
    /// </summary>
    /// <param name="amount">The allocated amount.</param>
    public void AddLandedCost(decimal amount) => LandedCostAmount += amount;
}
