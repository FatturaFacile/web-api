// <copyright file="CommissionRuleTier.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.AgentCommissions;

/// <summary>
/// A progressive tier of a commission rule over the yearly turnover of the rule (table "agc_commission_rule_tiers").
/// </summary>
/// <param name="ruleId">The rule.</param>
/// <param name="thresholdFrom">The turnover the tier starts at.</param>
/// <param name="thresholdTo">The turnover the tier ends at; open when <see langword="null"/>.</param>
/// <param name="rate">The percentage of the part of the turnover inside the tier.</param>
public sealed class CommissionRuleTier(Guid ruleId, decimal thresholdFrom, decimal? thresholdTo, decimal rate) : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the rule of the tier.</summary>
    public Guid RuleId { get; } = ruleId;

    /// <summary>Gets the start of the tier.</summary>
    public decimal ThresholdFrom { get; } = thresholdFrom;

    /// <summary>Gets the end of the tier, or <see langword="null"/> when it is open.</summary>
    public decimal? ThresholdTo { get; } = thresholdTo;

    /// <summary>Gets the percentage of the tier.</summary>
    public decimal Rate { get; } = rate;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
