// <copyright file="OvertimeRule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.HumanResources;

/// <summary>
/// An overtime rule of the company. The threshold and the premium come from the law or the collective agreement the company
/// applies: none is shipped. Rules of the same basis form tiers by threshold.
/// </summary>
public sealed class OvertimeRule : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the code, unique within the company.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the name.</summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>Gets or sets the period the threshold is measured over (see <see cref="OvertimeBases"/>).</summary>
    public string Basis { get; set; } = OvertimeBases.Daily;

    /// <summary>Gets or sets the minutes of the period after which the tier starts.</summary>
    public int ThresholdMinutes { get; set; }

    /// <summary>Gets or sets the premium paid on top of the hourly wage, in percent.</summary>
    public decimal PremiumPercent { get; set; }

    /// <summary>Gets or sets the wage type the overtime is paid with.</summary>
    public string? WageTypeCode { get; set; }

    /// <summary>Gets or sets the priority.</summary>
    public int Priority { get; set; }

    /// <summary>Gets or sets the first day of validity.</summary>
    public DateOnly? ValidFrom { get; set; }

    /// <summary>Gets or sets the last day of validity.</summary>
    public DateOnly? ValidTo { get; set; }

    /// <summary>Gets or sets a value indicating whether the rule is in use.</summary>
    public bool IsActive { get; set; } = true;

    /// <summary>Gets or sets the law or agreement the rule comes from.</summary>
    public string? SourceReference { get; set; }

    /// <summary>Gets or sets a value indicating whether the overtime can be credited to the time bank.</summary>
    public bool TimeBankEligible { get; set; }

    /// <summary>Gets or sets the share of the overtime credited to the time bank, in percent.</summary>
    public decimal TimeBankCreditPercent { get; set; } = 100m;

    /// <summary>Tells whether the rule is in force on a day.</summary>
    /// <param name="day">The day.</param>
    /// <returns>True when the rule is active and the day is inside its validity.</returns>
    public bool IsEffectiveOn(DateOnly day) => IsActive && (ValidFrom ?? DateOnly.MinValue) <= day && (ValidTo ?? DateOnly.MaxValue) >= day;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
