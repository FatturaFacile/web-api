// <copyright file="CommissionRule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.AgentCommissions;

/// <summary>
/// A commission rule, matched by product category, customer and zone, with a priority and optional progressive tiers
/// (table "agc_commission_rules").
/// </summary>
public sealed class CommissionRule : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Longest name.</summary>
    public const int NameMaxLength = 160;

    /// <summary>The priority of a rule that does not state one.</summary>
    public const int DefaultPriority = 100;

    /// <summary>The largest priority.</summary>
    public const int MaxPriority = 100000;

    /// <summary>The largest number of tiers.</summary>
    public const int MaxTiers = 20;

    /// <summary>
    /// Initializes a new instance of the <see cref="CommissionRule"/> class.
    /// </summary>
    /// <param name="name">The name.</param>
    /// <param name="rateType">The kind of rule, one of <see cref="RateTypes"/>.</param>
    public CommissionRule(string name, string rateType)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(name);
        ArgumentException.ThrowIfNullOrWhiteSpace(rateType);
        Name = name;
        RateType = rateType;
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the agent profile the rule belongs to; without one it applies to every agent.</summary>
    public Guid? AgentProfileId { get; set; }

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; }

    /// <summary>Gets or sets the product category the rule is limited to.</summary>
    public Guid? ProductCategoryId { get; set; }

    /// <summary>Gets or sets the customer the rule is limited to.</summary>
    public Guid? CustomerId { get; set; }

    /// <summary>Gets or sets the zone the rule is limited to.</summary>
    public Guid? ZoneId { get; set; }

    /// <summary>Gets or sets the kind of rule.</summary>
    public string RateType { get; set; }

    /// <summary>Gets or sets the percentage.</summary>
    public decimal Rate { get; set; }

    /// <summary>Gets or sets the fixed amount.</summary>
    public decimal? FixedAmount { get; set; }

    /// <summary>Gets or sets the accrual basis; without one the rule inherits it from the agent profile.</summary>
    public string? AccrualBasis { get; set; }

    /// <summary>Gets or sets the priority: the lowest number wins.</summary>
    public int Priority { get; set; } = DefaultPriority;

    /// <summary>Gets or sets the first day the rule applies.</summary>
    public DateOnly? ValidFrom { get; set; }

    /// <summary>Gets or sets the last day the rule applies.</summary>
    public DateOnly? ValidTo { get; set; }

    /// <summary>Gets or sets a value indicating whether the rule is in force.</summary>
    public bool IsActive { get; set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>Gets how specifically the rule is targeted: customer 4, product category 2, zone 1.</summary>
    /// <returns>The specificity.</returns>
    public int Specificity() => (CustomerId is null ? 0 : 4) + (ProductCategoryId is null ? 0 : 2) + (ZoneId is null ? 0 : 1);
}
