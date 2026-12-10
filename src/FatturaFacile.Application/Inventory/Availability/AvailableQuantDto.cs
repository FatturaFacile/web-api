// <copyright file="AvailableQuantDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Availability;

/// <summary>
/// A quant that can be allocated, in the order the picking strategy would take it.
/// </summary>
/// <param name="QuantId">The quant.</param>
/// <param name="WarehouseBinId">The bin.</param>
/// <param name="LotId">The lot, if any.</param>
/// <param name="LotNumber">The lot number, if any.</param>
/// <param name="ExpirationDate">The expiration date of the lot, if any.</param>
/// <param name="QuantityAvailable">The quantity that can be allocated, four decimals.</param>
public sealed record AvailableQuantDto(Guid QuantId, Guid WarehouseBinId, Guid? LotId, string? LotNumber, DateOnly? ExpirationDate, string QuantityAvailable);
