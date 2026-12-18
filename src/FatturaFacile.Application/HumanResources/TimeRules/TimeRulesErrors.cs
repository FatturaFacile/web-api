// <copyright file="TimeRulesErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.HumanResources.TimeRules;

/// <summary>The errors of the overtime rules, monthly closings, badges and schedule groups.</summary>
public static class TimeRulesErrors
{
    /// <summary>The overtime rule does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException OvertimeRuleNotFound() => new("hr_overtime_rule_not_found", "Overtime rule not found.", parameters: null);

    /// <summary>The overtime rule code is taken.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException OvertimeRuleCodeExists() =>
        new("hr_overtime_rule_code_exists", "code", "Another overtime rule already uses this code.");

    /// <summary>The validity of an overtime rule ends before it starts.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException OvertimeRulePeriod() =>
        new("hr_overtime_rule_period", "valid_to", "The validity cannot end before it starts.");

    /// <summary>The closing does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException ClosingNotFound() => new("hr_time_closing_not_found", "Closing not found.", parameters: null);

    /// <summary>The month is already closed.</summary>
    /// <param name="year">The year.</param>
    /// <param name="month">The month.</param>
    /// <returns>The exception to throw.</returns>
    public static ConflictException ClosingAlreadyClosed(int year, int month) => new(
        "hr_time_closing_already_closed",
        string.Create(CultureInfo.InvariantCulture, $"The month {month:00}/{year} is already closed."),
        new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["year"] = year.ToString(CultureInfo.InvariantCulture),
            ["month"] = month.ToString("00", CultureInfo.InvariantCulture),
        });

    /// <summary>The month is not closed, so it cannot be reopened.</summary>
    /// <returns>The exception to throw.</returns>
    public static ConflictException ClosingNotClosed() => new("hr_time_closing_not_closed", "The month is not closed.");

    /// <summary>The badge code is taken.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException BadgeCodeExists() =>
        new("hr_time_badge_code_exists", "badge_code", "Another badge already uses this code.");

    /// <summary>The schedule group does not exist.</summary>
    /// <returns>The exception to throw.</returns>
    public static EntityNotFoundException ScheduleGroupNotFound() => new("hr_schedule_group_not_found", "Schedule group not found.", parameters: null);

    /// <summary>The schedule group name is taken.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException ScheduleGroupNameExists() =>
        new("hr_schedule_group_name_exists", "name", "Another schedule group already uses this name.");

    /// <summary>The group has a version of its rules from that day already, and versions are never edited.</summary>
    /// <returns>The exception to throw.</returns>
    public static FieldRuleViolationException ScheduleRuleVersionExists() =>
        new("hr_schedule_rule_version_exists", "valid_from", "A version of the rules already starts on this day: versions are never edited.");
}
