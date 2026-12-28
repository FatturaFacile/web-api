// <copyright file="TaxProfile.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Beekeeping;

/// <summary>
/// The agricultural tax profile of a tenant for one country ("bee_tax_profiles").
/// </summary>
public sealed class TaxProfile : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the country.</summary>
    public string Country { get; set; } = string.Empty;

    /// <summary>Gets or sets the VAT regime.</summary>
    public string Regime { get; set; } = string.Empty;

    /// <summary>Gets or sets the JSON object of compensation percentages by product kind.</summary>
    public string? CompensationOverridesJson { get; set; }

    /// <summary>Gets or sets the annual turnover.</summary>
    public decimal AnnualTurnover { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
