// <copyright file="ScheduleGroupRule.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.HumanResources;

/// <summary>
/// A version of the rules of a schedule group, in force from a day. Versions are never edited: what was in force on a past day
/// stays readable. Nothing here changes a clock event, the recorded real minutes stay the only record.
/// </summary>
public sealed class ScheduleGroupRule : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the group.</summary>
    public Guid ScheduleGroupId { get; set; }

    /// <summary>Gets or sets the first day the version is in force.</summary>
    public DateOnly ValidFrom { get; set; }

    /// <summary>Gets or sets the minutes a punch before the planned start is tolerated.</summary>
    public int ToleranceBeforeMinutes { get; set; }

    /// <summary>Gets or sets the minutes a punch after the planned end is tolerated.</summary>
    public int ToleranceAfterMinutes { get; set; }

    /// <summary>Gets or sets the rounding unit in minutes (0 for none).</summary>
    public int RoundingMinutes { get; set; }

    /// <summary>Gets or sets the rounding mode (see <see cref="PunchRoundingModes"/>).</summary>
    public string RoundingMode { get; set; } = PunchRoundingModes.None;

    /// <summary>Gets or sets the night allowance, in percent.</summary>
    public decimal? NightAllowancePercent { get; set; }

    /// <summary>Gets or sets the Sunday allowance, in percent.</summary>
    public decimal? SundayAllowancePercent { get; set; }

    /// <summary>Gets or sets the public holiday allowance, in percent.</summary>
    public decimal? HolidayAllowancePercent { get; set; }

    /// <summary>Gets or sets the allowance paid for a day.</summary>
    public decimal? DailyAllowanceAmount { get; set; }

    /// <summary>Gets or sets the minutes of a day worth the daily allowance.</summary>
    public int DailyAllowanceMinimumMinutes { get; set; }

    /// <summary>Gets or sets the user who saved the version.</summary>
    public Guid? CreatedByUserId { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
