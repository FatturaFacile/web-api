// <copyright file="ConsortiumRunLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.InventoryOptimization;

/// <summary>The consortium run line.</summary>
public sealed class ConsortiumRunLine : OptimizationRecord
{
    /// <summary>Gets or sets the run id.</summary>
    public Guid RunId { get; set; }

    /// <summary>Gets or sets the item sku.</summary>
    public string ItemSku { get; set; } = string.Empty;

    /// <summary>Gets or sets the item name.</summary>
    public string ItemName { get; set; } = string.Empty;

    /// <summary>Gets or sets the total quantity.</summary>
    public decimal TotalQuantity { get; set; }

    /// <summary>Gets or sets the base unit price.</summary>
    public decimal BaseUnitPrice { get; set; }

    /// <summary>Gets or sets the unit price.</summary>
    public decimal UnitPrice { get; set; }

    /// <summary>Gets or sets the price break min quantity.</summary>
    public decimal? PriceBreakMinQuantity { get; set; }

    /// <summary>Gets or sets the base amount.</summary>
    public decimal BaseAmount { get; set; }

    /// <summary>Gets or sets the total amount.</summary>
    public decimal TotalAmount { get; set; }
}
