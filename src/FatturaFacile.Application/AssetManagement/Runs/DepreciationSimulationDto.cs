// <copyright file="DepreciationSimulationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AssetManagement.Runs;

/// <summary>What a depreciation run would charge (Laravel "DepreciationEngineService::simulateRun").</summary>
public sealed record DepreciationSimulationDto
{
    /// <summary>Gets the period code.</summary>
    public string PeriodCode { get; init; } = string.Empty;

    /// <summary>Gets the period type.</summary>
    public string PeriodType { get; init; } = string.Empty;

    /// <summary>Gets the ledger type.</summary>
    public string LedgerType { get; init; } = string.Empty;

    /// <summary>Gets the number of assets that would be charged.</summary>
    public int AssetsCount { get; init; }

    /// <summary>Gets the total of the charges, with two decimals.</summary>
    public string TotalDepreciationAmount { get; init; } = "0.00";

    /// <summary>Gets the charge of each asset.</summary>
    public IReadOnlyList<DepreciationSimulationLineDto> Lines { get; init; } = [];
}
