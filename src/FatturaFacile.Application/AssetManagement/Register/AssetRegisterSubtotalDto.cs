// <copyright file="AssetRegisterSubtotalDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.AssetManagement.Register;

/// <summary>The sums of one asset category.</summary>
public sealed record AssetRegisterSubtotalDto : AssetRegisterTotalsDto
{
    /// <summary>Gets the category code.</summary>
    public string CategoryCode { get; init; } = string.Empty;

    /// <summary>Gets the category name.</summary>
    public string CategoryName { get; init; } = string.Empty;

    /// <summary>Gets the number of assets.</summary>
    public int AssetsCount { get; init; }
}
