// <copyright file="PurchaseReceiptLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// A line of a goods receipt note. Quantities and costs are four-decimal strings, the landed cost a two-decimal string.
/// </summary>
/// <param name="Id">The line.</param>
/// <param name="PurchaseOrderLineId">The order line.</param>
/// <param name="QuantityReceived">The quantity that arrived.</param>
/// <param name="QuantityAccepted">The quantity accepted.</param>
/// <param name="QuantityRejected">The quantity rejected.</param>
/// <param name="QuantityReleased">The quantity released by the inspection.</param>
/// <param name="QuantityReturned">The quantity returned to the supplier.</param>
/// <param name="UnitCost">The unit cost in the accounting currency.</param>
/// <param name="InspectionStatus">The inspection status.</param>
/// <param name="LotNumber">The lot number.</param>
/// <param name="SerialNumbers">The serial numbers.</param>
/// <param name="WarehouseBinId">The bin the goods were booked into.</param>
/// <param name="LandedCostAmount">The landed cost allocated to the line.</param>
/// <param name="RejectionReason">The reason the goods were rejected.</param>
public sealed record PurchaseReceiptLineDto(
    Guid Id,
    Guid PurchaseOrderLineId,
    string QuantityReceived,
    string QuantityAccepted,
    string QuantityRejected,
    string QuantityReleased,
    string QuantityReturned,
    string? UnitCost,
    string InspectionStatus,
    string? LotNumber,
    IReadOnlyList<string> SerialNumbers,
    Guid? WarehouseBinId,
    string LandedCostAmount,
    string? RejectionReason);
