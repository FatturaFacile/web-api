// <copyright file="ValuationCost.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Inventory.Valuation;

/// <summary>
/// The unit cost of an item at a moment and where it comes from.
/// </summary>
/// <param name="UnitCost">The unit cost.</param>
/// <param name="Source">The source: "movements", "current_moving_average", "standard_cost", "fifo_layers" or "fifo_layers_and_moving_average".</param>
public sealed record ValuationCost(decimal UnitCost, string Source);
