// <copyright file="CostAllocationRule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Controlling;

/// <summary>A driver rule that splits the direct cost of a source cost center over recipients (Laravel "cost_allocation_rules").</summary>
public sealed class CostAllocationRule : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the cost center whose cost is allocated.</summary>
    public Guid SourceCostCenterId { get; set; }

    /// <summary>Gets or sets the driver.</summary>
    public string DriverType { get; set; } = "fixed_percentage";

    /// <summary>Gets or sets the step: the rules run in ascending order and a later step sees what an earlier one passed on.</summary>
    public int StepOrder { get; set; } = 1;

    /// <summary>Gets or sets the recipients.</summary>
    public IReadOnlyList<CostAllocationRecipient> Recipients { get; set; } = [];

    /// <summary>Gets or sets a value indicating whether the rule takes part in the runs.</summary>
    public bool IsActive { get; set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
