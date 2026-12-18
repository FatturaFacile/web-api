// <copyright file="ScheduleGroupRuleDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.TimeRules;

/// <summary>A version of the rules of a schedule group.</summary>
public sealed record ScheduleGroupRuleDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the group.</summary>
    public Guid ScheduleGroupId { get; init; }

    /// <summary>Gets the first day the version is in force.</summary>
    public DateOnly ValidFrom { get; init; }

    /// <summary>Gets the minutes a punch before the planned start is tolerated.</summary>
    public int ToleranceBeforeMinutes { get; init; }

    /// <summary>Gets the minutes a punch after the planned end is tolerated.</summary>
    public int ToleranceAfterMinutes { get; init; }

    /// <summary>Gets the rounding unit in minutes.</summary>
    public int RoundingMinutes { get; init; }

    /// <summary>Gets the rounding mode.</summary>
    public string RoundingMode { get; init; } = string.Empty;

    /// <summary>Gets the night allowance, in percent.</summary>
    public decimal? NightAllowancePercent { get; init; }

    /// <summary>Gets the Sunday allowance, in percent.</summary>
    public decimal? SundayAllowancePercent { get; init; }

    /// <summary>Gets the public holiday allowance, in percent.</summary>
    public decimal? HolidayAllowancePercent { get; init; }

    /// <summary>Gets the allowance paid for a day.</summary>
    public decimal? DailyAllowanceAmount { get; init; }

    /// <summary>Gets the minutes of a day worth the daily allowance.</summary>
    public int DailyAllowanceMinimumMinutes { get; init; }

    /// <summary>Gets the user who saved the version.</summary>
    public Guid? CreatedBy { get; init; }
}
