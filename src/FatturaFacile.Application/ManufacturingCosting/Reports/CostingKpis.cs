// <copyright file="CostingKpis.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingCosting.Reports;

/// <summary>The key figures of the analysis.</summary>
/// <param name="OrdersCount">The settled orders.</param>
/// <param name="StandardCost">The standard cost.</param>
/// <param name="ActualCost">The actual cost.</param>
/// <param name="TotalVariance">The total variance.</param>
/// <param name="UnfavorableVariance">The unfavorable part.</param>
/// <param name="FavorableVariance">The favorable part.</param>
/// <param name="MaterialVariance">The material variances.</param>
/// <param name="ConversionVariance">The other variances.</param>
/// <param name="WipBalance">The open work in progress.</param>
public sealed record CostingKpis(
    int OrdersCount,
    decimal StandardCost,
    decimal ActualCost,
    decimal TotalVariance,
    decimal UnfavorableVariance,
    decimal FavorableVariance,
    decimal MaterialVariance,
    decimal ConversionVariance,
    decimal WipBalance);
