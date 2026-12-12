// <copyright file="GetWarehouseCapacitySummaryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Warehouses;

/// <summary>
/// Gets the utilisation of every zone of a warehouse (the legacy "LocationTopologyController::capacitySummary").
/// </summary>
/// <param name="WarehouseId">The warehouse.</param>
public sealed record GetWarehouseCapacitySummaryQuery(Guid WarehouseId) : IQuery<IReadOnlyList<ZoneCapacityDto>>;
