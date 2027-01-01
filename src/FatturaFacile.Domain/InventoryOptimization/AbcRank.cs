// <copyright file="AbcRank.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.InventoryOptimization;

/// <summary>The abc rank.</summary>
/// <param name="AbcClass">The abc class.</param>
/// <param name="CumulativeSharePct">The cumulative share pct.</param>
/// <param name="Metric">The metric.</param>
public sealed record AbcRank(string AbcClass, double CumulativeSharePct, double Metric);
