// <copyright file="PurchaseOrderLookupLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.GoodsReceiving.Common;

namespace FatturaFacile.Application.GoodsReceiving.Lookups;

/// <summary>
/// An open line of a purchase order that can still receive goods.
/// </summary>
/// <param name="PurchaseOrderLineId">The order line.</param>
/// <param name="LineNumber">The line number.</param>
/// <param name="ItemId">The stock item the line delivers.</param>
/// <param name="Sku">The SKU of the item.</param>
/// <param name="Barcode">The barcode of the item.</param>
/// <param name="Description">The description of the line.</param>
/// <param name="Uom">The unit of measure.</param>
/// <param name="OrderedQuantity">The ordered quantity (ordered minus cancelled).</param>
/// <param name="ReceivedQuantity">The quantity received so far.</param>
/// <param name="RemainingQuantity">The quantity still open.</param>
/// <param name="RequiresQualityControl">Whether the goods need an incoming inspection.</param>
/// <param name="TrackingRequirements">What the warehouse needs to know about the goods.</param>
/// <param name="OverDeliveryTolerancePct">The over-delivery tolerance that applies.</param>
/// <param name="UnderDeliveryTolerancePct">The under-delivery tolerance that applies.</param>
/// <param name="EnforcementMode">The enforcement mode that applies.</param>
public sealed record PurchaseOrderLookupLineDto(
    Guid PurchaseOrderLineId,
    int LineNumber,
    Guid? ItemId,
    string? Sku,
    string? Barcode,
    string Description,
    string Uom,
    decimal OrderedQuantity,
    decimal ReceivedQuantity,
    decimal RemainingQuantity,
    bool RequiresQualityControl,
    TrackingRequirements TrackingRequirements,
    decimal OverDeliveryTolerancePct,
    decimal UnderDeliveryTolerancePct,
    string EnforcementMode);
