// <copyright file="PurchasingConsortium.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.InventoryOptimization;

/// <summary>The purchasing consortium.</summary>
public sealed class PurchasingConsortium : OptimizationRecord
{
    /// <summary>Gets or sets the code.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the supplier id.</summary>
    public Guid? SupplierId { get; set; }

    /// <summary>Gets or sets the currency.</summary>
    public string Currency { get; set; } = "EUR";

    /// <summary>Gets or sets the allocation method.</summary>
    public string AllocationMethod { get; set; } = OptimizationVocabulary.ByQuantity;

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = OptimizationVocabulary.ConsortiumActive;

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }
}
