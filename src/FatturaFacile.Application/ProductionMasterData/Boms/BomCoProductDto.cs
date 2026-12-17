// <copyright file="BomCoProductDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ProductionMasterData.Boms;

/// <summary>A co-product or by-product of a revision.</summary>
public sealed record BomCoProductDto
{
    /// <summary>Gets the line.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the output item.</summary>
    public Guid ProductItemId { get; init; }

    /// <summary>Gets the output type.</summary>
    public string ProductType { get; init; } = string.Empty;

    /// <summary>Gets the quantity produced per base quantity.</summary>
    public decimal OutputRatioQty { get; init; }

    /// <summary>Gets the cost share in percent.</summary>
    public decimal CostAllocationPercentage { get; init; }
}
