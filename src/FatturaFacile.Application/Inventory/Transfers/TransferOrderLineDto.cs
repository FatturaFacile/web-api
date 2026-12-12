// <copyright file="TransferOrderLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Transfers;

/// <summary>
/// A line of a transfer order.
/// </summary>
/// <param name="Id">The line.</param>
/// <param name="StockItemId">The item.</param>
/// <param name="LotId">The lot the line asks for, if any.</param>
/// <param name="Quantity">The requested quantity (four decimals).</param>
/// <param name="QuantityShipped">The quantity that left the source warehouse (four decimals).</param>
/// <param name="QuantityReceived">The quantity received in good condition (four decimals).</param>
/// <param name="QuantityDamaged">The quantity that arrived damaged (four decimals).</param>
/// <param name="QuantityInTransit">The quantity still on its way (four decimals).</param>
/// <param name="ShippedLots">The lots that were shipped.</param>
public sealed record TransferOrderLineDto(
    Guid Id,
    Guid StockItemId,
    Guid? LotId,
    string Quantity,
    string QuantityShipped,
    string QuantityReceived,
    string QuantityDamaged,
    string QuantityInTransit,
    IReadOnlyList<TransferOrderLotDto> ShippedLots);
