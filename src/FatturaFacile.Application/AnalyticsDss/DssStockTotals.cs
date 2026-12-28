// <copyright file="DssStockTotals.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AnalyticsDss;

/// <summary>The goods issued in a period.</summary>
/// <param name="ValueOut">The value issued in the reporting currency.</param>
/// <param name="UnitCostVarianceValue">The difference from the standard cost of the issued quantities.</param>
public sealed record DssStockTotals(decimal ValueOut, decimal UnitCostVarianceValue);
