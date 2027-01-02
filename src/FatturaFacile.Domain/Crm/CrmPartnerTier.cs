// <copyright file="CrmPartnerTier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Crm;

/// <summary>A tier of the partner programme.</summary>
public sealed class CrmPartnerTier : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the code.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the rank, the higher the better.</summary>
    public int Rank { get; set; }

    /// <summary>Gets or sets the revenue of twelve months needed to reach the tier.</summary>
    public decimal MinAnnualRevenue { get; set; }

    /// <summary>Gets or sets the discount in percent.</summary>
    public decimal DiscountPercent { get; set; }

    /// <summary>Gets or sets the market development funds accrued, in percent of the revenue.</summary>
    public decimal MdfPercent { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
