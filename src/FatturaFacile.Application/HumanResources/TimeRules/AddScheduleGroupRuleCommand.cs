// <copyright file="AddScheduleGroupRuleCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.HumanResources.TimeRules;

/// <summary>Adds a version of the rules of a schedule group, in force from a day. Versions are never edited.</summary>
public sealed record AddScheduleGroupRuleCommand : ICommand<ScheduleGroupRuleDto>, ITransactionalRequest
{
    /// <summary>Gets the group.</summary>
    public Guid GroupId { get; init; }

    /// <summary>Gets the first day the version is in force.</summary>
    public Optional<DateOnly?> ValidFrom { get; init; }

    /// <summary>Gets the minutes a punch before the planned start is tolerated.</summary>
    public Optional<int?> ToleranceBeforeMinutes { get; init; }

    /// <summary>Gets the minutes a punch after the planned end is tolerated.</summary>
    public Optional<int?> ToleranceAfterMinutes { get; init; }

    /// <summary>Gets the rounding unit in minutes.</summary>
    public Optional<int?> RoundingMinutes { get; init; }

    /// <summary>Gets the rounding mode.</summary>
    public Optional<string?> RoundingMode { get; init; }

    /// <summary>Gets the night allowance, in percent.</summary>
    public Optional<decimal?> NightAllowancePercent { get; init; }

    /// <summary>Gets the Sunday allowance, in percent.</summary>
    public Optional<decimal?> SundayAllowancePercent { get; init; }

    /// <summary>Gets the public holiday allowance, in percent.</summary>
    public Optional<decimal?> HolidayAllowancePercent { get; init; }

    /// <summary>Gets the allowance paid for a day.</summary>
    public Optional<decimal?> DailyAllowanceAmount { get; init; }

    /// <summary>Gets the minutes of a day worth the daily allowance.</summary>
    public Optional<int?> DailyAllowanceMinimumMinutes { get; init; }
}
