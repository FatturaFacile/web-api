// <copyright file="GoodsReceivingReceipt.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.GoodsReceiving;

/// <summary>
/// A goods receipt (entrata merci) against a purchase order: the supplier delivery note, the carrier, the condition of the
/// packages and the buyer decision on an out-of-tolerance delivery (table "goods_receiving_receipts"). Stock moves only when
/// the receipt is posted.
/// </summary>
/// <param name="receiptNumber">The receipt number, unique in the tenant.</param>
/// <param name="purchaseOrderId">The purchase order.</param>
/// <param name="supplierId">The supplier of the order.</param>
public sealed class GoodsReceivingReceipt(string receiptNumber, Guid purchaseOrderId, Guid supplierId) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The maximum length of the receipt number.</summary>
    public const int NumberMaxLength = 40;

    /// <summary>The maximum length of the supplier delivery note number.</summary>
    public const int DdtNumberMaxLength = 80;

    /// <summary>The maximum length of the carrier name.</summary>
    public const int CarrierMaxLength = 160;

    /// <summary>The maximum length of the carrier tracking number.</summary>
    public const int TrackingMaxLength = 120;

    /// <summary>The maximum length of the free text fields.</summary>
    public const int NotesMaxLength = 2000;

    /// <summary>The most packages a receipt may declare.</summary>
    public const int PackageCountMax = 100_000;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the receipt number.</summary>
    public string ReceiptNumber { get; } = CatalogText.Required(receiptNumber, NumberMaxLength, nameof(receiptNumber));

    /// <summary>Gets the purchase order the goods are received against.</summary>
    public Guid PurchaseOrderId { get; private set; } = purchaseOrderId;

    /// <summary>Gets the supplier of the order.</summary>
    public Guid SupplierId { get; private set; } = supplierId;

    /// <summary>Gets the receiving warehouse.</summary>
    public Guid? WarehouseId { get; private set; }

    /// <summary>Gets the number of the supplier delivery note.</summary>
    public string SupplierDdtNumber { get; private set; } = string.Empty;

    /// <summary>Gets the date of the supplier delivery note.</summary>
    public DateOnly? SupplierDdtDate { get; private set; }

    /// <summary>Gets the day the goods physically arrived.</summary>
    public DateOnly PhysicalArrivalDate { get; private set; }

    /// <summary>Gets the carrier name.</summary>
    public string? CarrierName { get; private set; }

    /// <summary>Gets the carrier tracking number.</summary>
    public string? TrackingNumber { get; private set; }

    /// <summary>Gets the number of packages.</summary>
    public int PackageCount { get; private set; } = 1;

    /// <summary>Gets the condition of the packages (see <see cref="PackageConditions"/>).</summary>
    public string PackageCondition { get; private set; } = PackageConditions.Intact;

    /// <summary>Gets the notes on the condition of the packages.</summary>
    public string? PackageConditionNotes { get; private set; }

    /// <summary>Gets the status (see <see cref="ReceiptStatuses"/>).</summary>
    public string Status { get; private set; } = ReceiptStatuses.Draft;

    /// <summary>Gets the buyer decision on the tolerance, "approved" or "rejected".</summary>
    public string? ToleranceDecision { get; private set; }

    /// <summary>Gets the buyer who authorised the delivery.</summary>
    public Guid? ToleranceApprovedBy { get; private set; }

    /// <summary>Gets when the delivery was authorised.</summary>
    public DateTime? ToleranceApprovedAt { get; private set; }

    /// <summary>Gets the notes of the authorisation.</summary>
    public string? ToleranceApprovalNotes { get; private set; }

    /// <summary>Gets the buyer who refused the delivery.</summary>
    public Guid? ToleranceRejectedBy { get; private set; }

    /// <summary>Gets when the delivery was refused.</summary>
    public DateTime? ToleranceRejectedAt { get; private set; }

    /// <summary>Gets the notes of the refusal.</summary>
    public string? ToleranceRejectionNotes { get; private set; }

    /// <summary>Gets the tolerance warnings as a JSON array.</summary>
    public string? ToleranceWarnings { get; private set; }

    /// <summary>Gets when the internal voucher was generated.</summary>
    public DateTime? InternalVoucherGeneratedAt { get; private set; }

    /// <summary>Gets when the receipt was posted.</summary>
    public DateTime? PostedAt { get; private set; }

    /// <summary>Gets the user who posted the receipt.</summary>
    public Guid? PostedBy { get; private set; }

    /// <summary>Gets the identifiers of the procurement receipts created by the posting, as a JSON array.</summary>
    public string? PurchaseReceiptIds { get; private set; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Writes the header of the receipt and clears the buyer decision, which covered the quantities he saw.
    /// </summary>
    /// <param name="order">The purchase order.</param>
    /// <param name="supplier">The supplier of the order.</param>
    /// <param name="warehouse">The receiving warehouse.</param>
    /// <param name="header">The delivery figures.</param>
    /// <exception cref="ArgumentOutOfRangeException">The package condition is unknown.</exception>
    public void WriteHeader(Guid order, Guid supplier, Guid warehouse, GoodsReceivingHeader header)
    {
        ArgumentNullException.ThrowIfNull(header);
        PurchaseOrderId = order;
        SupplierId = supplier;
        WarehouseId = warehouse;
        SupplierDdtNumber = CatalogText.Required(header.SupplierDdtNumber, DdtNumberMaxLength, nameof(header));
        SupplierDdtDate = header.SupplierDdtDate;
        PhysicalArrivalDate = header.PhysicalArrivalDate;
        CarrierName = CatalogText.Optional(header.CarrierName, CarrierMaxLength, nameof(header));
        TrackingNumber = CatalogText.Optional(header.TrackingNumber, TrackingMaxLength, nameof(header));
        PackageCount = header.PackageCount;
        PackageCondition = PackageConditions.IsValid(header.PackageCondition)
            ? header.PackageCondition
            : throw new ArgumentOutOfRangeException(nameof(header), header.PackageCondition, "Unknown package condition.");
        PackageConditionNotes = CatalogText.Optional(header.PackageConditionNotes, NotesMaxLength, nameof(header));
        Notes = CatalogText.Optional(header.Notes, NotesMaxLength, nameof(header));
        ToleranceDecision = null;
        ToleranceApprovedBy = null;
        ToleranceApprovedAt = null;
        ToleranceApprovalNotes = null;
        ToleranceRejectedBy = null;
        ToleranceRejectedAt = null;
        ToleranceRejectionNotes = null;
    }

    /// <summary>
    /// Stores the tolerance warnings of the lines.
    /// </summary>
    /// <param name="warningsJson">The warnings as a JSON array, or <see langword="null"/> when there are none.</param>
    public void SetWarnings(string? warningsJson) => ToleranceWarnings = string.IsNullOrWhiteSpace(warningsJson) ? null : warningsJson;

    /// <summary>
    /// Records the authorisation of an out-of-tolerance delivery by a buyer: the receipt goes back to the draft so it can be posted.
    /// </summary>
    /// <param name="approver">The buyer.</param>
    /// <param name="notes">The notes of the authorisation.</param>
    /// <param name="at">The moment of the decision.</param>
    public void ApproveTolerance(Guid approver, string notes, DateTime at)
    {
        Status = ReceiptStatuses.Draft;
        ToleranceDecision = ToleranceDecisions.Approved;
        ToleranceApprovedBy = approver;
        ToleranceApprovedAt = at;
        ToleranceApprovalNotes = CatalogText.Required(notes, NotesMaxLength, nameof(notes));
        ToleranceRejectedBy = null;
        ToleranceRejectedAt = null;
        ToleranceRejectionNotes = null;
    }

    /// <summary>
    /// Records the refusal of an out-of-tolerance delivery by a buyer: the receipt goes back to the receiver, who corrects the quantities.
    /// </summary>
    /// <param name="approver">The buyer.</param>
    /// <param name="notes">The notes of the refusal.</param>
    /// <param name="at">The moment of the decision.</param>
    public void RejectTolerance(Guid approver, string notes, DateTime at)
    {
        Status = ReceiptStatuses.Draft;
        ToleranceDecision = ToleranceDecisions.Rejected;
        ToleranceRejectedBy = approver;
        ToleranceRejectedAt = at;
        ToleranceRejectionNotes = CatalogText.Required(notes, NotesMaxLength, nameof(notes));
        ToleranceApprovedBy = null;
        ToleranceApprovedAt = null;
        ToleranceApprovalNotes = null;
    }

    /// <summary>
    /// Holds the receipt until a buyer decides on the out-of-tolerance lines.
    /// </summary>
    public void HoldForToleranceApproval() => Status = ReceiptStatuses.PendingToleranceApproval;

    /// <summary>
    /// Cancels the receipt.
    /// </summary>
    public void Cancel() => Status = ReceiptStatuses.Cancelled;

    /// <summary>
    /// Records the posting of the receipt to stock.
    /// </summary>
    /// <param name="inspectionPending">Whether goods wait in quarantine for the incoming inspection.</param>
    /// <param name="postedBy">The user who posts.</param>
    /// <param name="at">The moment of the posting.</param>
    /// <param name="purchaseReceiptIdsJson">The procurement receipts created, as a JSON array.</param>
    public void MarkPosted(bool inspectionPending, Guid postedBy, DateTime at, string purchaseReceiptIdsJson)
    {
        Status = inspectionPending ? ReceiptStatuses.InQualityInspection : ReceiptStatuses.Posted;
        PostedAt = at;
        PostedBy = postedBy;
        PurchaseReceiptIds = purchaseReceiptIdsJson;
        InternalVoucherGeneratedAt = at;
    }

    /// <summary>
    /// Closes the quality inspection of the receipt once no line waits for it.
    /// </summary>
    public void CompleteInspection()
    {
        if (string.Equals(Status, ReceiptStatuses.InQualityInspection, StringComparison.Ordinal))
        {
            Status = ReceiptStatuses.Posted;
        }
    }
}
