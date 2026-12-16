// <copyright file="DepreciationSimulationLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AssetManagement.Runs;

/// <summary>The charge a simulated run would make to one asset.</summary>
public sealed record DepreciationSimulationLineDto
{
    /// <summary>Gets the asset.</summary>
    public Guid AssetId { get; init; }

    /// <summary>Gets the asset number.</summary>
    public string AssetNumber { get; init; } = string.Empty;

    /// <summary>Gets the name of the asset.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the depreciation method of the book.</summary>
    public string DepreciationMethod { get; init; } = string.Empty;

    /// <summary>Gets the book value before the charge, with two decimals.</summary>
    public string OpeningBookValue { get; init; } = string.Empty;

    /// <summary>Gets the charge, with two decimals.</summary>
    public string DepreciationAmount { get; init; } = string.Empty;

    /// <summary>Gets the book value after the charge, with two decimals.</summary>
    public string ClosingBookValue { get; init; } = string.Empty;
}
