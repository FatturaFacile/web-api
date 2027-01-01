// <copyright file="OptimizationSnapshot.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.InventoryOptimization;

namespace FatturaFacile.Application.InventoryOptimization;

/// <summary>The optimization snapshot.</summary>
/// <param name="Today">The today.</param>
/// <param name="Warehouses">The warehouses.</param>
/// <param name="Default">The default.</param>
/// <param name="Policies">The policies.</param>
/// <param name="Items">The items.</param>
/// <param name="Demand">The demand.</param>
/// <param name="Stock">The stock.</param>
/// <param name="HistoryStart">The history start.</param>
/// <param name="WindowEnd">The window end.</param>
public sealed record OptimizationSnapshot(
    DateOnly Today,
    IReadOnlyList<Warehouse> Warehouses,
    OptimizationPolicy Default,
    IReadOnlyDictionary<Guid, OptimizationPolicy> Policies,
    IReadOnlyDictionary<Guid, ItemFacts> Items,
    IReadOnlyDictionary<(Guid Item, Guid Warehouse), Dictionary<DateOnly, DemandCell>> Demand,
    IReadOnlyDictionary<(Guid Item, Guid Warehouse), StockLevel> Stock,
    DateOnly HistoryStart,
    DateOnly WindowEnd);
