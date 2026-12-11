// <copyright file="LotRecallLotDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Traceability;

/// <summary>
/// A lot affected by a recall.
/// </summary>
/// <param name="LotId">The lot.</param>
/// <param name="LotNumber">The lot number.</param>
/// <param name="StockItemId">The stock item.</param>
/// <param name="Sku">The SKU of the item.</param>
/// <param name="ItemName">The name of the item.</param>
/// <param name="ExpirationDate">The expiration date.</param>
/// <param name="IsQuarantined">Whether the lot is quarantined.</param>
/// <param name="ComplianceStatus">The effective compliance status.</param>
/// <param name="BlockReason">The reason the lot is blocked.</param>
/// <param name="OnHand">The quantity on hand.</param>
/// <param name="Stock">The stock per bin.</param>
/// <param name="Deliveries">The deliveries that shipped the lot (always empty: delivery note lines carry no batch number yet).</param>
/// <param name="Issues">The movements that took stock of the lot out of the warehouse.</param>
public sealed record LotRecallLotDto(
    Guid LotId,
    string LotNumber,
    Guid StockItemId,
    string? Sku,
    string? ItemName,
    DateOnly? ExpirationDate,
    bool IsQuarantined,
    string ComplianceStatus,
    string? BlockReason,
    decimal OnHand,
    IReadOnlyList<LotRecallStockRowDto> Stock,
    IReadOnlyList<LotTraceDeliveryDto> Deliveries,
    IReadOnlyList<LotRecallIssueDto> Issues);
