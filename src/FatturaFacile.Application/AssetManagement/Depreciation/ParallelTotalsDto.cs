// <copyright file="ParallelTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AssetManagement.Depreciation;

/// <summary>The totals of the parallel comparison (decimal strings).</summary>
public sealed record ParallelTotalsDto
{
    /// <summary>Gets the statutory depreciation.</summary>
    public string CivilDepreciation { get; init; } = string.Empty;

    /// <summary>Gets the tax depreciation.</summary>
    public string FiscalDepreciation { get; init; } = string.Empty;

    /// <summary>Gets the tax depreciation less the statutory one.</summary>
    public string TemporaryDifference { get; init; } = string.Empty;

    /// <summary>Gets the tax credit of the incentive.</summary>
    public string IncentiveTaxCredit { get; init; } = string.Empty;

    /// <summary>Gets the extra deduction of the incentive.</summary>
    public string IncentiveExtraDeduction { get; init; } = string.Empty;
}
