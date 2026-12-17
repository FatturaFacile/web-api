// <copyright file="PlantSparePart.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.QualityMaintenance.Assets;

/// <summary>A spare part of an asset.</summary>
public sealed record PlantSparePart
{
    /// <summary>Gets the product.</summary>
    public Guid? ProductId { get; init; }

    /// <summary>Gets the quantity.</summary>
    public decimal? Quantity { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }
}
