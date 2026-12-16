// <copyright file="BudgetSetting.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Budgeting;

/// <summary>The budget control settings of a company: traffic light thresholds and override validity.</summary>
public sealed class BudgetSetting : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the amber threshold, percent of the budget.</summary>
    public decimal AmberThresholdPercent { get; set; } = 5m;

    /// <summary>Gets or sets the red threshold, percent of the budget.</summary>
    public decimal RedThresholdPercent { get; set; } = 10m;

    /// <summary>Gets or sets the days an approved override stays valid.</summary>
    public int OverrideValidityDays { get; set; } = 30;

    /// <summary>Assigns the tenant.</summary>
    /// <param name="tenantId">The tenant.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
