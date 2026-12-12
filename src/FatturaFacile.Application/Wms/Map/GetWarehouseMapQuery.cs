// <copyright file="GetWarehouseMapQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.Map;

/// <summary>
/// Reads the map of a warehouse ("GET /api/v1/wms/warehouses/{id}/map").
/// </summary>
/// <param name="WarehouseId">The warehouse.</param>
/// <param name="Metric">The metric ("occupancy", "abc", "temperature" or "blocked"), as sent; "occupancy" when empty.</param>
public sealed record GetWarehouseMapQuery(Guid WarehouseId, string? Metric) : IQuery<WarehouseMapDto>;
