// <copyright file="TimeRulesValidation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.HumanResources.Leave;
using FatturaFacile.Application.HumanResources.WorkingTime;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.HumanResources;
using FluentValidation.Results;

namespace FatturaFacile.Application.HumanResources.TimeRules;

/// <summary>The rules shared by the validators of the overtime rules, closings, badges and schedule groups.</summary>
public static class TimeRulesValidation
{
    /// <summary>The minutes of a week, the highest overtime threshold.</summary>
    public const int MinutesPerWeek = 10080;

    /// <summary>The highest premium or allowance of an overtime rule, in percent.</summary>
    public const decimal MaximumPremiumPercent = 500m;

    /// <summary>The highest allowance of a schedule group rule, in percent.</summary>
    public const decimal MaximumAllowancePercent = 300m;

    /// <summary>The lowest year of a closing.</summary>
    public const int MinimumYear = 2000;

    /// <summary>The highest year of a closing.</summary>
    public const int MaximumYear = 2100;

    /// <summary>Checks a whole number against a range.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="field">The field.</param>
    /// <param name="value">The value.</param>
    /// <param name="presence">Whether the value has to be sent.</param>
    /// <param name="min">The lowest value.</param>
    /// <param name="max">The highest value.</param>
    public static void Whole(ICollection<ValidationFailure> failures, string field, Optional<int?> value, Presence presence, int min, int max)
    {
        ArgumentNullException.ThrowIfNull(failures);
        if (!ContractRules.Filled(failures, field, value, presence))
        {
            return;
        }

        var number = value.Value!.Value;
        if (number < min || number > max)
        {
            ContractRules.Add(failures, field, string.Create(CultureInfo.InvariantCulture, $"The {ContractRules.Label(field)} field must be between {min} and {max}."));
        }
    }

    /// <summary>Checks the year and the month of a closing.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="year">The year.</param>
    /// <param name="monthNumber">The month.</param>
    public static void Period(ICollection<ValidationFailure> failures, int year, int monthNumber)
    {
        ArgumentNullException.ThrowIfNull(failures);
        if (year is < MinimumYear or > MaximumYear)
        {
            ContractRules.Add(failures, "year", $"The year field must be between {MinimumYear} and {MaximumYear}.");
        }

        if (monthNumber is < 1 or > 12)
        {
            ContractRules.Add(failures, "month", "The month field must be between 1 and 12.");
        }
    }

    /// <summary>Checks the values of an overtime rule.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="fields">The sent values.</param>
    /// <param name="creating">Whether the rule is new.</param>
    public static void Check(ICollection<ValidationFailure> failures, OvertimeRuleFields fields, bool creating)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(fields);
        var presence = creating ? Presence.Required : Presence.RequiredWhenSent;
        ContractRules.Text(failures, "code", fields.Code, presence, 40);
        ContractRules.Text(failures, "name", fields.Name, presence, 150);
        ContractRules.OneOf(failures, "basis", fields.Basis, presence, OvertimeBases.All);
        Whole(failures, "threshold_minutes", fields.ThresholdMinutes, presence, 0, MinutesPerWeek);
        LeaveValidation.Hours(failures, "premium_percent", fields.PremiumPercent, presence, 0m, MaximumPremiumPercent);
        ContractRules.Text(failures, "wage_type_code", fields.WageTypeCode, Presence.Optional, 20);
        Whole(failures, "priority", fields.Priority, Presence.RequiredWhenSent, 0, 1000);
        ContractRules.Text(failures, "source_reference", fields.SourceReference, Presence.Optional, 500);
        LeaveValidation.Hours(failures, "time_bank_credit_percent", fields.TimeBankCreditPercent, Presence.RequiredWhenSent, 0m, MaximumPremiumPercent);
        if (fields.ValidFrom.Or(fallback: null) is { } from && fields.ValidTo.Or(fallback: null) is { } to && to < from)
        {
            ContractRules.Add(failures, "valid_to", "The valid to field must be a date after or equal to valid from.");
        }
    }

    /// <summary>Checks the values of a schedule group rule.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="command">The command.</param>
    public static void Check(ICollection<ValidationFailure> failures, AddScheduleGroupRuleCommand command)
    {
        ArgumentNullException.ThrowIfNull(failures);
        ArgumentNullException.ThrowIfNull(command);
        _ = ContractRules.Filled(failures, "valid_from", command.ValidFrom, Presence.Required);
        Whole(failures, "tolerance_before_minutes", command.ToleranceBeforeMinutes, Presence.RequiredWhenSent, 0, 120);
        Whole(failures, "tolerance_after_minutes", command.ToleranceAfterMinutes, Presence.RequiredWhenSent, 0, 120);
        Whole(failures, "rounding_minutes", command.RoundingMinutes, Presence.RequiredWhenSent, 0, 60);
        ContractRules.OneOf(failures, "rounding_mode", command.RoundingMode, Presence.RequiredWhenSent, PunchRoundingModes.All);
        ContractRules.Amount(failures, "night_allowance_percent", command.NightAllowancePercent, Presence.Optional, 0m, MaximumAllowancePercent);
        ContractRules.Amount(failures, "sunday_allowance_percent", command.SundayAllowancePercent, Presence.Optional, 0m, MaximumAllowancePercent);
        ContractRules.Amount(failures, "holiday_allowance_percent", command.HolidayAllowancePercent, Presence.Optional, 0m, MaximumAllowancePercent);
        ContractRules.Amount(failures, "daily_allowance_amount", command.DailyAllowanceAmount, Presence.Optional, 0m, max: null);
        Whole(failures, "daily_allowance_minimum_minutes", command.DailyAllowanceMinimumMinutes, Presence.RequiredWhenSent, 0, 1440);
    }

    /// <summary>Checks a reason.</summary>
    /// <param name="failures">The failures.</param>
    /// <param name="text">The reason.</param>
    public static void Reason(ICollection<ValidationFailure> failures, Optional<string?> text) =>
        TimeValidation.CheckReason(failures, text, Presence.Required);
}
