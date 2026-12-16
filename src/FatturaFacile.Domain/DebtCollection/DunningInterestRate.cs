// <copyright file="DunningInterestRate.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.DebtCollection;

/// <summary>
/// A late-payment interest rate valid over a period, the Laravel table "dc_interest_rates". Rows without a tenant are the read-only
/// statutory defaults; a company adds rows of its own that replace them.
/// </summary>
public sealed class DunningInterestRate : BaseEnterpriseEntity, IGlobalRecordEntity
{
    /// <summary>Gets the owning tenant, or <see langword="null"/> for a statutory default.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the jurisdiction, one of <see cref="DebtJurisdictions"/>.</summary>
    public string Jurisdiction { get; set; } = DebtJurisdictions.Italy;

    /// <summary>Gets or sets the kind of rate, one of <see cref="InterestKinds"/>.</summary>
    public string Kind { get; set; } = InterestKinds.EcbIt;

    /// <summary>Gets or sets the base rate in percent per year.</summary>
    public decimal BaseRatePercent { get; set; }

    /// <summary>Gets or sets the markup in percent over the base rate.</summary>
    public decimal MarkupPercent { get; set; }

    /// <summary>Gets or sets the first day of the period.</summary>
    public DateOnly EffectiveFrom { get; set; }

    /// <summary>Gets or sets the last day of the period, or <see langword="null"/> while open.</summary>
    public DateOnly? EffectiveTo { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
