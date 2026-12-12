// <copyright file="GetWarehouseTreeQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Warehouses;

/// <summary>
/// Gets the location hierarchy of a warehouse as nested nodes (the legacy "LocationTopologyController::tree").
/// </summary>
/// <param name="WarehouseId">The warehouse.</param>
public sealed record GetWarehouseTreeQuery(Guid WarehouseId) : IQuery<IReadOnlyList<WarehouseTreeNodeDto>>;
