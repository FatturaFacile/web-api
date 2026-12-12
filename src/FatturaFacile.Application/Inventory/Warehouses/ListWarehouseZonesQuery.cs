// <copyright file="ListWarehouseZonesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Warehouses;

/// <summary>
/// Lists the zones of a warehouse, ordered by code (the legacy "WarehouseStructureController::zones").
/// </summary>
/// <param name="WarehouseId">The warehouse.</param>
public sealed record ListWarehouseZonesQuery(Guid WarehouseId) : IQuery<IReadOnlyList<WarehouseZoneDto>>;
