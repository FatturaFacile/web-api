// <copyright file="BomCoProductInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ProductionMasterData.BomEngineering;

/// <summary>A requested co-product or by-product.</summary>
public sealed record BomCoProductInput
{
    /// <summary>Gets the output item.</summary>
    public Optional<Guid?> ProductItemId { get; init; }

    /// <summary>Gets the output type.</summary>
    public Optional<string?> ProductType { get; init; }

    /// <summary>Gets the quantity produced per base quantity.</summary>
    public Optional<decimal?> OutputRatioQty { get; init; }

    /// <summary>Gets the cost share in percent.</summary>
    public Optional<decimal?> CostAllocationPercentage { get; init; }
}
