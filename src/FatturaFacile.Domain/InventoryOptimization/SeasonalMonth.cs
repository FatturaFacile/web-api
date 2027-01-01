// <copyright file="SeasonalMonth.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.InventoryOptimization;

/// <summary>The seasonal month.</summary>
/// <param name="Month">The month.</param>
/// <param name="Index">The index.</param>
/// <param name="HistoricalAverage">The historical average.</param>
/// <param name="DeSeasonalized">The de seasonalized.</param>
public sealed record SeasonalMonth(int Month, double Index, double HistoricalAverage, double DeSeasonalized);
