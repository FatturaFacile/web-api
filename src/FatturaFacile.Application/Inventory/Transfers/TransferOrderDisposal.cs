// <copyright file="TransferOrderDisposal.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.Application.Inventory.Transfers;

/// <summary>
/// A quantity that leaves the transit bin of a transfer order for good (written off or claimed from the carrier).
/// </summary>
/// <param name="Item">The item.</param>
/// <param name="Source">The bin the stock leaves (the transit bin).</param>
/// <param name="WarehouseId">The warehouse the movement is booked on.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="LotId">The lot, if any.</param>
/// <param name="MovementType">The movement type.</param>
/// <param name="Note">The note of the movement.</param>
public sealed record TransferOrderDisposal(
    StockItem Item,
    WarehouseBin Source,
    Guid WarehouseId,
    decimal Quantity,
    Guid? LotId,
    string MovementType,
    string Note);
