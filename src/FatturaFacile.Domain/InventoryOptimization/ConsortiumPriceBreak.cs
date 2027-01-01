// <copyright file="ConsortiumPriceBreak.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.InventoryOptimization;

/// <summary>The consortium price break.</summary>
public sealed class ConsortiumPriceBreak : OptimizationRecord
{
    /// <summary>Gets or sets the consortium id.</summary>
    public Guid ConsortiumId { get; set; }

    /// <summary>Gets or sets the item sku.</summary>
    public string? ItemSku { get; set; }

    /// <summary>Gets or sets the min quantity.</summary>
    public decimal MinQuantity { get; set; }

    /// <summary>Gets or sets the unit price.</summary>
    public decimal UnitPrice { get; set; }
}
