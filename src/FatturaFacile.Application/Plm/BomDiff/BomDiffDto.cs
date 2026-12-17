// <copyright file="BomDiffDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Plm.BomDiff;

/// <summary>A multi level comparison with cost rollup.</summary>
public sealed record BomDiffDto
{
    /// <summary>Gets the older bill.</summary>
    public Guid? FromBomId { get; init; }

    /// <summary>Gets the newer bill, null for an engineering list.</summary>
    public Guid? ToBomId { get; init; }

    /// <summary>Gets the name of the older side.</summary>
    public string FromLabel { get; init; } = string.Empty;

    /// <summary>Gets the name of the newer side.</summary>
    public string ToLabel { get; init; } = string.Empty;

    /// <summary>Gets all components.</summary>
    public IReadOnlyList<BomDiffNodeDto> Nodes { get; init; } = [];

    /// <summary>Gets the added components.</summary>
    public IReadOnlyList<BomDiffNodeDto> Added { get; init; } = [];

    /// <summary>Gets the removed components.</summary>
    public IReadOnlyList<BomDiffNodeDto> Removed { get; init; } = [];

    /// <summary>Gets the modified components.</summary>
    public IReadOnlyList<BomDiffNodeDto> Modified { get; init; } = [];

    /// <summary>Gets the counts.</summary>
    public BomDiffSummaryDto Summary { get; init; } = new();

    /// <summary>Gets the cost comparison.</summary>
    public BomCostComparisonDto CostRollup { get; init; } = new();
}
