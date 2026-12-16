// <copyright file="AssetRegisterTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AssetManagement.Register;

/// <summary>The sums of the money columns, as decimal strings.</summary>
public record AssetRegisterTotalsDto
{
    /// <summary>Gets the cost at the start of the year.</summary>
    public string CostStart { get; init; } = "0.00";

    /// <summary>Gets the additions.</summary>
    public string Additions { get; init; } = "0.00";

    /// <summary>Gets the improvements of the year.</summary>
    public string ImprovementsYear { get; init; } = "0.00";

    /// <summary>Gets the disposed cost.</summary>
    public string DisposalsCost { get; init; } = "0.00";

    /// <summary>Gets the cost at the end of the year.</summary>
    public string CostEnd { get; init; } = "0.00";

    /// <summary>Gets the accumulated depreciation at the start.</summary>
    public string AccumulatedStart { get; init; } = "0.00";

    /// <summary>Gets the depreciation of the year.</summary>
    public string DepreciationYear { get; init; } = "0.00";

    /// <summary>Gets the depreciation released by disposals.</summary>
    public string DisposalsAccumulated { get; init; } = "0.00";

    /// <summary>Gets the accumulated depreciation at the end.</summary>
    public string AccumulatedEnd { get; init; } = "0.00";

    /// <summary>Gets the value adjustments.</summary>
    public string ValueAdjustments { get; init; } = "0.00";

    /// <summary>Gets the net book value at the end of the year.</summary>
    public string NetBookValueEnd { get; init; } = "0.00";
}
