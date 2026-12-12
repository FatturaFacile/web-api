// <copyright file="GetWarehouseQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Inventory.Warehouses;

/// <summary>
/// Gets a warehouse with its zones (the legacy "WarehouseController::show").
/// </summary>
/// <param name="Id">The warehouse.</param>
public sealed record GetWarehouseQuery(Guid Id) : IQuery<WarehouseDetailDto>;
