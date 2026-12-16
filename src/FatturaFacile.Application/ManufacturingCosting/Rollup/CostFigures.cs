// <copyright file="CostFigures.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingCosting.Rollup;

/// <summary>The cost components of an item or an operation.</summary>
/// <param name="Material">The material cost.</param>
/// <param name="Labor">The labor cost.</param>
/// <param name="Machine">The machine cost.</param>
/// <param name="Subcontracting">The subcontracting cost.</param>
/// <param name="Overhead">The overhead.</param>
/// <param name="Credit">The secondary output credit.</param>
/// <param name="Total">The total.</param>
public sealed record CostFigures(
    decimal Material,
    decimal Labor,
    decimal Machine,
    decimal Subcontracting,
    decimal Overhead,
    decimal Credit,
    decimal Total);
