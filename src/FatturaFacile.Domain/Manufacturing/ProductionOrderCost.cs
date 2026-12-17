// <copyright file="ProductionOrderCost.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Manufacturing;

/// <summary>The settlement of one cost element of a closed production order.</summary>
public sealed class ProductionOrderCost : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the order.</summary>
    public Guid ProductionOrderId { get; set; }

    /// <summary>Gets or sets the cost element.</summary>
    public string CostType { get; set; } = string.Empty;

    /// <summary>Gets or sets the standard cost of the output.</summary>
    public decimal StandardCost { get; set; }

    /// <summary>Gets or sets the actual cost.</summary>
    public decimal ActualCost { get; set; }

    /// <summary>Gets or sets the variance.</summary>
    public decimal Variance { get; set; }

    /// <summary>Gets or sets the variance journal entry.</summary>
    public Guid? JournalEntryId { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
