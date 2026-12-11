// <copyright file="ReservationAllocationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Reservations;

/// <summary>
/// The share of a reservation held on one stock record.
/// </summary>
/// <param name="StockQuantId">The stock record.</param>
/// <param name="WarehouseBinId">The bin of the stock record.</param>
/// <param name="LotId">The lot of the stock record, if any.</param>
/// <param name="Quantity">The quantity held on the stock record.</param>
public sealed record ReservationAllocationDto(Guid StockQuantId, Guid WarehouseBinId, Guid? LotId, decimal Quantity);
