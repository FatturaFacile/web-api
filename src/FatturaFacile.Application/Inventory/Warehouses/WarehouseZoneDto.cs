// <copyright file="WarehouseZoneDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Warehouses;

/// <summary>
/// A zone of a warehouse.
/// </summary>
/// <param name="Id">The zone.</param>
/// <param name="WarehouseId">The warehouse.</param>
/// <param name="Code">The code of the zone.</param>
/// <param name="Name">The name of the zone.</param>
/// <param name="ZoneType">The type of the zone.</param>
/// <param name="BinsCount">How many bins the zone holds.</param>
public sealed record WarehouseZoneDto(Guid Id, Guid WarehouseId, string Code, string Name, string ZoneType, int BinsCount);
