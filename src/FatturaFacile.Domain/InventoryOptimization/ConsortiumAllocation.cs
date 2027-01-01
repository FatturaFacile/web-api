// <copyright file="ConsortiumAllocation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.InventoryOptimization;

/// <summary>The consortium allocation.</summary>
public sealed class ConsortiumAllocation : OptimizationRecord
{
    /// <summary>Gets or sets the run id.</summary>
    public Guid RunId { get; set; }

    /// <summary>Gets or sets the run line id.</summary>
    public Guid RunLineId { get; set; }

    /// <summary>Gets or sets the member tenant id.</summary>
    public Guid MemberTenantId { get; set; }

    /// <summary>Gets or sets the demand quantity.</summary>
    public decimal DemandQuantity { get; set; }

    /// <summary>Gets or sets the base amount.</summary>
    public decimal BaseAmount { get; set; }

    /// <summary>Gets or sets the amount.</summary>
    public decimal Amount { get; set; }
}
