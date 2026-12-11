// <copyright file="InventoryPeriodWarehouseDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Periods;

/// <summary>
/// The warehouse of an inventory closing, as the legacy resource lists it.
/// </summary>
/// <param name="Id">The warehouse.</param>
/// <param name="Code">The code.</param>
/// <param name="Name">The name.</param>
public sealed record InventoryPeriodWarehouseDto(Guid Id, string Code, string Name);
