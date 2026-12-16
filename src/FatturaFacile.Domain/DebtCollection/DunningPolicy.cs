// <copyright file="DunningPolicy.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.DebtCollection;

/// <summary>
/// A dunning policy: the levels, thresholds and interest basis of one jurisdiction, optionally for one currency or one customer.
/// The Laravel table "dc_policies".
/// </summary>
public sealed class DunningPolicy : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the jurisdiction, one of <see cref="DebtJurisdictions"/>.</summary>
    public string Jurisdiction { get; set; } = DebtJurisdictions.Italy;

    /// <summary>Gets or sets the currency the policy is limited to, or <see langword="null"/> for any currency.</summary>
    public string? Currency { get; set; }

    /// <summary>Gets or sets the customer the policy is written for, or <see langword="null"/> for every customer.</summary>
    public Guid? CustomerId { get; set; }

    /// <summary>Gets or sets a value indicating whether the policy is the default of its jurisdiction.</summary>
    public bool IsDefault { get; set; }

    /// <summary>Gets or sets a value indicating whether the policy is used.</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>Gets or sets the smallest overdue amount that is dunned.</summary>
    public decimal MinOverdueAmount { get; set; }

    /// <summary>Gets or sets the day-count basis of the interest, one of <see cref="InterestBases"/>.</summary>
    public string InterestBasis { get; set; } = InterestBases.Actual365;

    /// <summary>Gets or sets the contractual annual rate in percent, charged when it is above the statutory one.</summary>
    public decimal? ContractualRatePercent { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
