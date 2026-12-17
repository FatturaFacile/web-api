// <copyright file="WipAmounts.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ManufacturingCosting.Reports;

/// <summary>The amounts of a statutory valuation.</summary>
/// <param name="DirectProductionCost">The direct cost.</param>
/// <param name="AbsorbedIndustrialOverhead">The industrial overhead.</param>
/// <param name="ExcludedNonProductionCost">The excluded expenses.</param>
/// <param name="ProductionCost">The production cost.</param>
/// <param name="WriteDown">The write-down.</param>
/// <param name="Valuation">The balance sheet value.</param>
/// <param name="WipBalance">The balance.</param>
public sealed record WipAmounts(
    decimal DirectProductionCost,
    decimal AbsorbedIndustrialOverhead,
    decimal ExcludedNonProductionCost,
    decimal ProductionCost,
    decimal WriteDown,
    decimal Valuation,
    decimal WipBalance);
