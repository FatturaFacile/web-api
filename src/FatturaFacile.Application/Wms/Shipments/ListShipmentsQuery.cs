// <copyright file="ListShipmentsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Wms.Shipments;

/// <summary>
/// Lists shipments.
/// </summary>
/// <param name="Grid">The grid request.</param>
/// <param name="WarehouseId">The warehouse filter.</param>
/// <param name="Status">The state filter.</param>
/// <param name="Search">The number or tracking filter.</param>
public sealed record ListShipmentsQuery(GridRequest Grid, string? WarehouseId, string? Status, string? Search) : IQuery<GridResult<ShipmentDto>>;
