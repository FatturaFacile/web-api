// <copyright file="CrmSalesQuota.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Crm;

/// <summary>The sales target of a representative in a period.</summary>
public sealed class CrmSalesQuota : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the representative.</summary>
    public Guid UserId { get; set; }

    /// <summary>Gets or sets the territory the target is limited to.</summary>
    public Guid? TerritoryId { get; set; }

    /// <summary>Gets or sets the first day.</summary>
    public DateOnly PeriodStart { get; set; }

    /// <summary>Gets or sets the last day.</summary>
    public DateOnly PeriodEnd { get; set; }

    /// <summary>Gets or sets the target.</summary>
    public decimal TargetAmount { get; set; }

    /// <summary>Gets or sets the currency.</summary>
    public string Currency { get; set; } = "EUR";

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
