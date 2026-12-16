// <copyright file="VarianceTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.IndustrialCosting.Reports;

/// <summary>The variances summed over the production centers.</summary>
/// <param name="Price">The spending variance.</param>
/// <param name="Efficiency">The efficiency variance.</param>
/// <param name="Volume">The idle capacity variance.</param>
/// <param name="Total">The total.</param>
public sealed record VarianceTotalsDto(decimal Price, decimal Efficiency, decimal Volume, decimal Total);
