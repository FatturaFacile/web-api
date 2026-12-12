// <copyright file="InTransitLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Transfers;

/// <summary>
/// A transfer line whose goods are on the way between two warehouses (the legacy "LocationTopologyService::inTransit" row).
/// </summary>
/// <param name="TransferOrderId">The transfer order.</param>
/// <param name="TransferNumber">The number of the transfer order.</param>
/// <param name="Status">The status of the transfer order.</param>
/// <param name="SourceWarehouseId">The warehouse the goods left.</param>
/// <param name="DestinationWarehouseId">The warehouse the goods go to.</param>
/// <param name="TransitBinId">The transit bin that holds the goods.</param>
/// <param name="LineId">The transfer line.</param>
/// <param name="StockItemId">The item.</param>
/// <param name="Sku">The SKU of the item.</param>
/// <param name="LotId">The lot, if the line is lot tracked.</param>
/// <param name="ShippedQty">The quantity shipped.</param>
/// <param name="ReceivedQty">The quantity received so far.</param>
/// <param name="DamagedQty">The quantity reported damaged.</param>
/// <param name="OutstandingQty">The quantity still on the way (never negative).</param>
/// <param name="ShippedAt">When the transfer was shipped (UTC).</param>
public sealed record InTransitLineDto(
    Guid TransferOrderId,
    string TransferNumber,
    string Status,
    Guid SourceWarehouseId,
    Guid DestinationWarehouseId,
    Guid? TransitBinId,
    Guid LineId,
    Guid StockItemId,
    string? Sku,
    Guid? LotId,
    decimal ShippedQty,
    decimal ReceivedQty,
    decimal DamagedQty,
    decimal OutstandingQty,
    DateTime? ShippedAt);
