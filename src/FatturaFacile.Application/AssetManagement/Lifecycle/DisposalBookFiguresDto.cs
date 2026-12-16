// <copyright file="DisposalBookFiguresDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AssetManagement.Lifecycle;

/// <summary>What a disposal derecognises in one book and the gain or loss it makes there (decimal strings).</summary>
public sealed record DisposalBookFiguresDto
{
    /// <summary>Gets the cost derecognised.</summary>
    public string CostAtDisposal { get; init; } = string.Empty;

    /// <summary>Gets the accumulated depreciation derecognised.</summary>
    public string AccumulatedDepreciation { get; init; } = string.Empty;

    /// <summary>Gets the carrying amount derecognised.</summary>
    public string CarryingAmount { get; init; } = string.Empty;

    /// <summary>Gets the gain (positive) or loss (negative).</summary>
    public string GainLossAmount { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the disposal makes a gain.</summary>
    public bool IsGain { get; init; }

    /// <summary>Gets a value indicating whether the disposal makes a loss.</summary>
    public bool IsLoss { get; init; }

    /// <summary>Gets the difference between the tax and the statutory result, set on the tax book only.</summary>
    public string? TemporaryDifference { get; init; }
}
