// <copyright file="TransferOrderMove.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Transfers;

/// <summary>
/// One movement of the stock of a transfer order between two bins.
/// </summary>
/// <param name="Item">The item.</param>
/// <param name="Source">The bin the stock leaves.</param>
/// <param name="Destination">The bin the stock goes to.</param>
/// <param name="WarehouseId">The warehouse the movement is booked in.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="LotId">The lot; any lot of the bin when <see langword="null"/>, lot-less stock first.</param>
/// <param name="MovementType">The movement type.</param>
/// <param name="Note">What the movement is for.</param>
public sealed record TransferOrderMove(
    StockItem Item,
    WarehouseBin Source,
    WarehouseBin Destination,
    Guid WarehouseId,
    decimal Quantity,
    Guid? LotId,
    string MovementType,
    string Note);
