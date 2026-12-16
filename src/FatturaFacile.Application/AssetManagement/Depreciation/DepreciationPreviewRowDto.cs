// <copyright file="DepreciationPreviewRowDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AssetManagement.Depreciation;

/// <summary>One projected period of a depreciation preview (decimal strings).</summary>
public sealed record DepreciationPreviewRowDto
{
    /// <summary>Gets the period code.</summary>
    public string PeriodCode { get; init; } = string.Empty;

    /// <summary>Gets the book value at the start of the period.</summary>
    public string OpeningBookValue { get; init; } = string.Empty;

    /// <summary>Gets the charge of the period.</summary>
    public string DepreciationAmount { get; init; } = string.Empty;

    /// <summary>Gets the book value at the end of the period.</summary>
    public string ClosingBookValue { get; init; } = string.Empty;

    /// <summary>Gets the accumulated depreciation at the end of the period.</summary>
    public string AccumulatedDepreciation { get; init; } = string.Empty;
}
