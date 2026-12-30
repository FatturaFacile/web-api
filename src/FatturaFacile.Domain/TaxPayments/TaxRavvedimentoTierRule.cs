// <copyright file="TaxRavvedimentoTierRule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.TaxPayments;

/// <summary>A reduced sanction band of the ravvedimento operoso ("tpc_ravvedimento_tier_rules").</summary>
public sealed class TaxRavvedimentoTierRule : BaseEnterpriseEntity, IGlobalRecordEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the sanction regime.</summary>
    public string Regime { get; set; } = string.Empty;

    /// <summary>Gets or sets the code of the band.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the reduction tier.</summary>
    public string Tier { get; set; } = string.Empty;

    /// <summary>Gets or sets the first violation date of the regime.</summary>
    public DateOnly? ViolationFrom { get; set; }

    /// <summary>Gets or sets the last violation date of the regime.</summary>
    public DateOnly? ViolationTo { get; set; }

    /// <summary>Gets or sets the first delay day of the band.</summary>
    public int MinDays { get; set; }

    /// <summary>Gets or sets the last delay day of the band; <see langword="null"/> when open ended.</summary>
    public int? MaxDays { get; set; }

    /// <summary>Gets or sets the percentage per day of delay, used by the sprint band.</summary>
    public decimal? PercentPerDay { get; set; }

    /// <summary>Gets or sets the fixed percentage of the other bands.</summary>
    public decimal? FixedPercent { get; set; }

    /// <summary>Gets or sets the unreduced sanction percentage.</summary>
    public decimal BaseSanctionPercent { get; set; }

    /// <summary>Gets or sets the legal source.</summary>
    public string LegalReference { get; set; } = string.Empty;

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
