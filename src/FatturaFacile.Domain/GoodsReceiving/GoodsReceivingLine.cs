// <copyright file="GoodsReceivingLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.GoodsReceiving;

/// <summary>
/// A line of a goods receipt: the received, accepted, quarantined and rejected quantities of one purchase order line with the
/// delivery tolerance outcome and the quality-control routing (table "goods_receiving_lines").
/// </summary>
/// <param name="goodsReceiptId">The receipt.</param>
/// <param name="purchaseOrderLineId">The purchase order line.</param>
/// <param name="lineNumber">The line number of the order line.</param>
public sealed class GoodsReceivingLine(Guid goodsReceiptId, Guid purchaseOrderLineId, int lineNumber) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The maximum length of the unit of measure.</summary>
    public const int UomMaxLength = 16;

    /// <summary>The maximum length of the notes.</summary>
    public const int NotesMaxLength = 2000;

    /// <summary>The maximum length of the number and the title of a Non-Conformity Report.</summary>
    public const int NcrTextMaxLength = 190;

    /// <summary>The maximum length of the description of a Non-Conformity Report.</summary>
    public const int NcrDescriptionMaxLength = 4000;

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the receipt.</summary>
    public Guid GoodsReceiptId { get; } = goodsReceiptId;

    /// <summary>Gets the purchase order line.</summary>
    public Guid PurchaseOrderLineId { get; } = purchaseOrderLineId;

    /// <summary>Gets the line number of the order line.</summary>
    public int LineNumber { get; } = lineNumber;

    /// <summary>Gets the stock item of the order line, <see langword="null"/> for a service or a non-stock purchase.</summary>
    public Guid? ItemId { get; private set; }

    /// <summary>Gets the ordered quantity (ordered minus cancelled).</summary>
    public decimal OrderedQuantity { get; private set; }

    /// <summary>Gets the quantity received by the earlier receipts.</summary>
    public decimal PreviouslyReceivedQuantity { get; private set; }

    /// <summary>Gets the quantity received now.</summary>
    public decimal ReceivedQuantity { get; private set; }

    /// <summary>Gets the quantity accepted into free stock.</summary>
    public decimal AcceptedQuantity { get; private set; }

    /// <summary>Gets the quantity held in quarantine for the incoming inspection.</summary>
    public decimal QuarantinedQuantity { get; private set; }

    /// <summary>Gets the quantity rejected at the dock.</summary>
    public decimal RejectedQuantity { get; private set; }

    /// <summary>Gets the unit of measure.</summary>
    public string? UnitOfMeasure { get; private set; }

    /// <summary>Gets the tolerance outcome (see <see cref="ToleranceStatuses"/>).</summary>
    public string ToleranceStatus { get; private set; } = ToleranceStatuses.WithinTolerance;

    /// <summary>Gets the variance of the cumulative quantity from the ordered one, in percent.</summary>
    public decimal VariancePct { get; private set; }

    /// <summary>Gets the over-delivery tolerance applied, in percent.</summary>
    public decimal OverDeliveryPctApplied { get; private set; }

    /// <summary>Gets the under-delivery tolerance applied, in percent.</summary>
    public decimal UnderDeliveryPctApplied { get; private set; }

    /// <summary>Gets the enforcement mode applied (see <see cref="EnforcementModes"/>).</summary>
    public string EnforcementMode { get; private set; } = EnforcementModes.Warn;

    /// <summary>Gets a value indicating whether this delivery closes the order line.</summary>
    public bool IsFinalDelivery { get; private set; }

    /// <summary>Gets a value indicating whether the goods need an incoming inspection.</summary>
    public bool RequiresQualityControl { get; private set; }

    /// <summary>Gets the quality state (see <see cref="QualityStatuses"/>).</summary>
    public string QualityStatus { get; private set; } = QualityStatuses.NotRequired;

    /// <summary>Gets the incoming inspection of the line.</summary>
    public Guid? QualityInspectionId { get; }

    /// <summary>Gets the quantity released from quarantine.</summary>
    public decimal QualityReleasedQuantity { get; private set; }

    /// <summary>Gets when the quarantine was resolved.</summary>
    public DateTime? QualityResolvedAt { get; private set; }

    /// <summary>Gets the user who resolved the quarantine.</summary>
    public Guid? QualityResolvedBy { get; private set; }

    /// <summary>Gets the notes of the resolution.</summary>
    public string? QualityResolutionNotes { get; private set; }

    /// <summary>Gets the identifiers of the procurement receipt lines created by the posting, as a JSON array.</summary>
    public string? PurchaseReceiptLineIds { get; private set; }

    /// <summary>Gets the storage location the goods go to.</summary>
    public Guid? DestinationLocationId { get; private set; }

    /// <summary>Gets the quarantine location the goods wait in for the incoming inspection.</summary>
    public Guid? QuarantineLocationId { get; private set; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; private set; }

    /// <summary>Gets the Non-Conformity Report raised from the line.</summary>
    public Guid? NcrId { get; private set; }

    /// <summary>Gets the number of the Non-Conformity Report.</summary>
    public string? NcrNumber { get; private set; }

    /// <summary>Gets the severity of the Non-Conformity Report (see <see cref="NcrSeverities"/>).</summary>
    public string? NcrSeverity { get; private set; }

    /// <summary>Gets the title of the Non-Conformity Report.</summary>
    public string? NcrTitle { get; private set; }

    /// <summary>Gets the description of the Non-Conformity Report.</summary>
    public string? NcrDescription { get; private set; }

    /// <summary>Gets the quantity affected by the defect.</summary>
    public decimal? NcrQuantity { get; private set; }

    /// <summary>Gets when the Non-Conformity Report was raised.</summary>
    public DateTime? NcrRaisedAt { get; private set; }

    /// <summary>Gets the user who raised the Non-Conformity Report.</summary>
    public Guid? NcrRaisedBy { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Marks a blocked line as authorised by a buyer; any other line is left as it is.
    /// </summary>
    public void AuthorizeOverride()
    {
        if (ToleranceStatuses.IsBlocked(ToleranceStatus))
        {
            ToleranceStatus = ToleranceStatuses.ApprovedOverride;
        }
    }

    /// <summary>
    /// Records what the posting booked: the procurement receipt lines and where the goods sit.
    /// </summary>
    /// <param name="purchaseReceiptLineIdsJson">The procurement receipt lines, as a JSON array.</param>
    /// <param name="destinationLocationId">The location of the free stock.</param>
    /// <param name="quarantineLocationId">The quarantine location, for goods that wait for the inspection.</param>
    public void RecordBooking(string purchaseReceiptLineIdsJson, Guid? destinationLocationId, Guid? quarantineLocationId)
    {
        PurchaseReceiptLineIds = purchaseReceiptLineIdsJson;
        DestinationLocationId = destinationLocationId;
        QuarantineLocationId = quarantineLocationId;
    }

    /// <summary>
    /// Records the outcome of the incoming inspection of the quarantined quantity.
    /// </summary>
    /// <param name="status">The quality status the line reaches (see <see cref="QualityStatuses"/>).</param>
    /// <param name="released">The quantity released from quarantine.</param>
    /// <param name="notes">The notes of the resolution.</param>
    /// <param name="userId">The inspector.</param>
    /// <param name="at">The moment of the resolution.</param>
    /// <param name="destinationLocationId">The location the released goods went to.</param>
    /// <exception cref="ArgumentOutOfRangeException">The status is not a final quality status.</exception>
    public void ResolveQuality(string status, decimal released, string? notes, Guid userId, DateTime at, Guid? destinationLocationId)
    {
        if (!QualityStatuses.IsValid(status) || string.Equals(status, QualityStatuses.PendingInspection, StringComparison.Ordinal))
        {
            throw new ArgumentOutOfRangeException(nameof(status), status, "Unknown final quality status.");
        }

        var remainder = QuarantinedQuantity - released;
        AcceptedQuantity += released;
        RejectedQuantity += remainder;
        QuarantinedQuantity = 0m;
        QualityReleasedQuantity = released;
        QualityStatus = status;
        QualityResolvedAt = at;
        QualityResolvedBy = userId;
        QualityResolutionNotes = CatalogText.Optional(notes, NotesMaxLength, nameof(notes));
        DestinationLocationId = destinationLocationId ?? DestinationLocationId;
    }

    /// <summary>
    /// Records the Non-Conformity Report raised from the line.
    /// </summary>
    /// <param name="report">The report.</param>
    /// <param name="userId">The user who raises it.</param>
    /// <param name="at">The moment.</param>
    /// <exception cref="ArgumentOutOfRangeException">The severity is unknown.</exception>
    public void RecordNcr(NcrReport report, Guid userId, DateTime at)
    {
        ArgumentNullException.ThrowIfNull(report);
        NcrId = report.Id;
        NcrNumber = CatalogText.Required(report.Number, NcrTextMaxLength, nameof(report));
        NcrSeverity = NcrSeverities.All.Contains(report.Severity, StringComparer.Ordinal) ? report.Severity : throw new ArgumentOutOfRangeException(nameof(report), report.Severity, "Unknown severity.");
        NcrTitle = CatalogText.Required(report.Title, NcrTextMaxLength, nameof(report));
        NcrDescription = CatalogText.Optional(report.Description, NcrDescriptionMaxLength, nameof(report));
        NcrQuantity = report.Quantity;
        NcrRaisedAt = at;
        NcrRaisedBy = userId;
    }

    /// <summary>
    /// Sets the quantities of the line.
    /// </summary>
    /// <param name="itemId">The stock item, or <see langword="null"/>.</param>
    /// <param name="ordered">The ordered quantity.</param>
    /// <param name="previouslyReceived">The quantity received before.</param>
    /// <param name="received">The quantity received now.</param>
    /// <param name="rejected">The quantity rejected at the dock.</param>
    /// <param name="quarantine">Whether the accepted goods go to quarantine.</param>
    /// <param name="unitOfMeasure">The unit of measure.</param>
    public void SetQuantities(Guid? itemId, decimal ordered, decimal previouslyReceived, decimal received, decimal rejected, bool quarantine, string? unitOfMeasure)
    {
        ItemId = itemId;
        OrderedQuantity = ordered;
        PreviouslyReceivedQuantity = previouslyReceived;
        ReceivedQuantity = received;
        RejectedQuantity = rejected;
        var net = received - rejected;
        AcceptedQuantity = quarantine ? 0m : net;
        QuarantinedQuantity = quarantine ? net : 0m;
        UnitOfMeasure = CatalogText.Optional(unitOfMeasure, UomMaxLength, nameof(unitOfMeasure));
        RequiresQualityControl = quarantine;
        QualityStatus = quarantine ? QualityStatuses.PendingInspection : QualityStatuses.NotRequired;
    }

    /// <summary>
    /// Sets the tolerance outcome of the line.
    /// </summary>
    /// <param name="status">The status.</param>
    /// <param name="variancePct">The variance in percent.</param>
    /// <param name="overPct">The over-delivery tolerance applied.</param>
    /// <param name="underPct">The under-delivery tolerance applied.</param>
    /// <param name="mode">The enforcement mode applied.</param>
    /// <param name="isFinalDelivery">Whether the delivery closes the order line.</param>
    /// <exception cref="ArgumentOutOfRangeException">The status or the mode is unknown.</exception>
    public void SetTolerance(string status, decimal variancePct, decimal overPct, decimal underPct, string mode, bool isFinalDelivery)
    {
        ToleranceStatus = ToleranceStatuses.IsValid(status) ? status : throw new ArgumentOutOfRangeException(nameof(status), status, "Unknown tolerance status.");
        VariancePct = variancePct;
        OverDeliveryPctApplied = overPct;
        UnderDeliveryPctApplied = underPct;
        EnforcementMode = EnforcementModes.IsValid(mode) ? mode : throw new ArgumentOutOfRangeException(nameof(mode), mode, "Unknown enforcement mode.");
        IsFinalDelivery = isFinalDelivery;
    }

    /// <summary>
    /// Sets where the goods go and the notes of the line.
    /// </summary>
    /// <param name="destinationLocationId">The storage location, or <see langword="null"/>.</param>
    /// <param name="notes">The notes.</param>
    public void SetPlacement(Guid? destinationLocationId, string? notes)
    {
        DestinationLocationId = destinationLocationId;
        Notes = CatalogText.Optional(notes, NotesMaxLength, nameof(notes));
    }
}
