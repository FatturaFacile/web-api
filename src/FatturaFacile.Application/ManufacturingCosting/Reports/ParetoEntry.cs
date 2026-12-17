// <copyright file="ParetoEntry.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingCosting.Reports;

/// <summary>A ranked variance.</summary>
/// <param name="Key">The key.</param>
/// <param name="Label">The label.</param>
/// <param name="Value">The variance.</param>
/// <param name="CumulativePercentage">The cumulative share of the absolute total.</param>
public sealed record ParetoEntry(
    string Key,
    string Label,
    decimal Value,
    decimal CumulativePercentage);
