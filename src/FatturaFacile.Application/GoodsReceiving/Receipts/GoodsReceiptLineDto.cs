// <copyright file="GoodsReceiptLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.GoodsReceiving.Common;

namespace FatturaFacile.Application.GoodsReceiving.Receipts;

/// <summary>
/// A line of a goods receipt (Laravel "GoodsReceiptLineResource"). The non-conformity fields are filled by the quality
/// resolution slice.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="PurchaseOrderLineId">The purchase order line.</param>
/// <param name="LineNumber">The line number.</param>
/// <param name="ItemId">The stock item.</param>
/// <param name="ItemSku">The SKU of the stock item.</param>
/// <param name="Description">The description of the order line.</param>
/// <param name="OrderedQuantity">The ordered quantity.</param>
/// <param name="PreviouslyReceivedQuantity">The quantity received before.</param>
/// <param name="ReceivedQuantity">The quantity received now.</param>
/// <param name="AcceptedQuantity">The quantity accepted into free stock.</param>
/// <param name="QuarantinedQuantity">The quantity in quarantine.</param>
/// <param name="RejectedQuantity">The quantity rejected.</param>
/// <param name="UnitOfMeasure">The unit of measure.</param>
/// <param name="RemainingQuantity">The quantity still open on the order line after this receipt.</param>
/// <param name="ToleranceStatus">The tolerance outcome.</param>
/// <param name="VariancePct">The variance in percent.</param>
/// <param name="OverDeliveryPctApplied">The over-delivery tolerance applied.</param>
/// <param name="UnderDeliveryPctApplied">The under-delivery tolerance applied.</param>
/// <param name="EnforcementMode">The enforcement mode applied.</param>
/// <param name="IsFinalDelivery">Whether the delivery closes the order line.</param>
/// <param name="RequiresQualityControl">Whether the goods need an incoming inspection.</param>
/// <param name="QualityStatus">The quality state.</param>
/// <param name="QualityInspectionId">The incoming inspection.</param>
/// <param name="QualityInspectionNumber">The number of the inspection.</param>
/// <param name="QualityInspectionStatus">The status of the inspection.</param>
/// <param name="QualityResolvedAt">When the quarantine was resolved.</param>
/// <param name="QualityResolutionNotes">The notes of the resolution.</param>
/// <param name="NcrId">The non-conformity report.</param>
/// <param name="NcrNumber">The number of the non-conformity report.</param>
/// <param name="NcrSeverity">The severity of the non-conformity report.</param>
/// <param name="NcrRaisedAt">When the non-conformity report was raised.</param>
/// <param name="DestinationLocationId">The storage location the goods go to.</param>
/// <param name="DestinationLocationCode">The code of the storage location.</param>
/// <param name="Notes">The notes.</param>
/// <param name="TrackingRequirements">What the warehouse needs to know about the goods.</param>
/// <param name="Tracking">The lots and serial numbers.</param>
public sealed record GoodsReceiptLineDto(
    Guid Id,
    Guid PurchaseOrderLineId,
    int LineNumber,
    Guid? ItemId,
    string? ItemSku,
    string? Description,
    decimal OrderedQuantity,
    decimal PreviouslyReceivedQuantity,
    decimal ReceivedQuantity,
    decimal AcceptedQuantity,
    decimal QuarantinedQuantity,
    decimal RejectedQuantity,
    string? UnitOfMeasure,
    decimal RemainingQuantity,
    string ToleranceStatus,
    decimal VariancePct,
    decimal OverDeliveryPctApplied,
    decimal UnderDeliveryPctApplied,
    string EnforcementMode,
    bool IsFinalDelivery,
    bool RequiresQualityControl,
    string QualityStatus,
    Guid? QualityInspectionId,
    string? QualityInspectionNumber,
    string? QualityInspectionStatus,
    DateTime? QualityResolvedAt,
    string? QualityResolutionNotes,
    Guid? NcrId,
    string? NcrNumber,
    string? NcrSeverity,
    DateTime? NcrRaisedAt,
    Guid? DestinationLocationId,
    string? DestinationLocationCode,
    string? Notes,
    TrackingRequirements TrackingRequirements,
    IReadOnlyList<GoodsReceiptTrackingDto> Tracking);
