// <copyright file="AssociationCampaign.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>A fundraising campaign with its separate account ("assoc_campaigns").</summary>
public sealed class AssociationCampaign : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the code.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the kind ("regular", "occasional").</summary>
    public string Kind { get; set; } = "regular";

    /// <summary>Gets or sets the purpose.</summary>
    public string? Purpose { get; set; }

    /// <summary>Gets or sets the first day.</summary>
    public DateOnly? StartsOn { get; set; }

    /// <summary>Gets or sets the last day.</summary>
    public DateOnly? EndsOn { get; set; }

    /// <summary>Gets or sets the amount to raise.</summary>
    public decimal? TargetAmount { get; set; }

    /// <summary>Gets or sets the cost center of the postings.</summary>
    public Guid? CostCenterId { get; set; }

    /// <summary>Gets or sets the revenue account of the donations.</summary>
    public Guid? RevenueAccountId { get; set; }

    /// <summary>Gets or sets the default expense account.</summary>
    public Guid? ExpenseAccountId { get; set; }

    /// <summary>Gets or sets the status ("active", "closed").</summary>
    public string Status { get; set; } = "active";

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
