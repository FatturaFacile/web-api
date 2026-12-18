// <copyright file="HumanResourcesTimeRulesRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.TimeRules;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.HumanResources;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The field rules, the errors and the domain rules of the overtime rules, closings, badges and schedule groups.</summary>
public sealed class HumanResourcesTimeRulesRulesTests
{
    private static readonly Guid Ada = new(0x11111111, 0x2222, 0x3333, 0x44, 0x44, 0x55, 0x55, 0x55, 0x55, 0x55, 0x55);

    /// <summary>A new overtime rule needs its code, name, basis, threshold and premium.</summary>
    [Fact]
    public void OvertimeRule_RequiresItsValues_WhenCreated()
    {
        var empty = new CreateOvertimeRuleCommandValidator().Validate(new CreateOvertimeRuleCommand());
        var valid = new CreateOvertimeRuleCommandValidator().Validate(Create());

        Assert.Equal(["basis", "code", "name", "premium_percent", "threshold_minutes"], Fields(empty));
        Assert.True(valid.IsValid);
    }

    /// <summary>An overtime rule is bounded in every value, the premium has two decimals and the validity cannot end before it starts.</summary>
    [Fact]
    public void OvertimeRule_BoundsItsValues()
    {
        var command = Create() with
        {
            Code = new Optional<string?>(new string('c', 41)),
            Name = new Optional<string?>(new string('n', 151)),
            Basis = new Optional<string?>("monthly"),
            ThresholdMinutes = new Optional<int?>(10081),
            PremiumPercent = new Optional<decimal?>(500.5m),
            WageTypeCode = new Optional<string?>(new string('w', 21)),
            Priority = new Optional<int?>(1001),
            SourceReference = new Optional<string?>(new string('s', 501)),
            TimeBankCreditPercent = new Optional<decimal?>(1.234m),
            ValidFrom = new Optional<DateOnly?>(new DateOnly(2027, 2, 1)),
            ValidTo = new Optional<DateOnly?>(new DateOnly(2027, 1, 1)),
        };
        var negative = Create() with { ThresholdMinutes = new Optional<int?>(-1), PremiumPercent = new Optional<decimal?>(-1m) };
        var fractional = Create() with { PremiumPercent = new Optional<decimal?>(12.345m) };

        var failed = new CreateOvertimeRuleCommandValidator().Validate(command);

        Assert.Equal(["basis", "code", "name", "premium_percent", "priority", "source_reference", "threshold_minutes", "time_bank_credit_percent", "valid_to", "wage_type_code"], Fields(failed));
        Assert.Equal(["premium_percent", "threshold_minutes"], Fields(new CreateOvertimeRuleCommandValidator().Validate(negative)));
        Assert.Equal(["premium_percent"], Fields(new CreateOvertimeRuleCommandValidator().Validate(fractional)));
    }

    /// <summary>A change needs nothing, but what is sent must be filled and valid.</summary>
    [Fact]
    public void OvertimeRule_ChecksOnlyWhatIsSent_WhenChanged()
    {
        var nothing = new UpdateOvertimeRuleCommandValidator().Validate(new UpdateOvertimeRuleCommand());
        var blank = new UpdateOvertimeRuleCommandValidator().Validate(new UpdateOvertimeRuleCommand { Name = new Optional<string?>(null), Priority = new Optional<int?>(null) });
        var good = new UpdateOvertimeRuleCommandValidator().Validate(new UpdateOvertimeRuleCommand { Name = new Optional<string?>("Overtime"), Priority = new Optional<int?>(3) });

        Assert.True(nothing.IsValid);
        Assert.Equal(["name", "priority"], Fields(blank));
        Assert.True(good.IsValid);
    }

    /// <summary>The rule is in force only while it is active and inside its validity.</summary>
    [Fact]
    public void OvertimeRule_IsEffective_InsideItsValidity()
    {
        var open = new OvertimeRule();
        var bounded = new OvertimeRule { ValidFrom = new DateOnly(2027, 1, 10), ValidTo = new DateOnly(2027, 1, 20) };
        var inactive = new OvertimeRule { IsActive = false };

        Assert.True(open.IsEffectiveOn(new DateOnly(2000, 1, 1)));
        Assert.False(bounded.IsEffectiveOn(new DateOnly(2027, 1, 9)));
        Assert.True(bounded.IsEffectiveOn(new DateOnly(2027, 1, 10)));
        Assert.True(bounded.IsEffectiveOn(new DateOnly(2027, 1, 20)));
        Assert.False(bounded.IsEffectiveOn(new DateOnly(2027, 1, 21)));
        Assert.False(inactive.IsEffectiveOn(new DateOnly(2027, 1, 15)));
        Assert.Equal(["daily", "weekly"], OvertimeBases.All);
    }

    /// <summary>The overtime of a period is bounded like the other reports.</summary>
    [Fact]
    public void Overtime_RequiresAPeriod()
    {
        var day = new DateOnly(2027, 3, 9);

        Assert.Equal(["from", "to"], Fields(new GetOvertimeQueryValidator().Validate(new GetOvertimeQuery(null, null, null))));
        Assert.True(new GetOvertimeQueryValidator().Validate(new GetOvertimeQuery(null, day, day)).IsValid);
    }

    /// <summary>The year of a night work balance is bounded.</summary>
    [Fact]
    public void NightWorkBalances_BoundTheYear()
    {
        var validator = new ListNightWorkBalancesQueryValidator();

        Assert.True(validator.Validate(new ListNightWorkBalancesQuery(null, null)).IsValid);
        Assert.True(validator.Validate(new ListNightWorkBalancesQuery(2027, Ada)).IsValid);
        Assert.Equal(["year"], Fields(validator.Validate(new ListNightWorkBalancesQuery(1999, null))));
        Assert.Equal(["year"], Fields(validator.Validate(new ListNightWorkBalancesQuery(2101, null))));
    }

    /// <summary>A closing needs a year and a month, and the transfer flag must be a boolean when sent.</summary>
    [Fact]
    public void Closing_RequiresTheMonth()
    {
        var validator = new CloseTimePeriodCommandValidator();
        var empty = validator.Validate(new CloseTimePeriodCommand());
        var outside = validator.Validate(new CloseTimePeriodCommand { Year = new Optional<int?>(1999), Month = new Optional<int?>(13) });
        var lower = validator.Validate(new CloseTimePeriodCommand { Year = new Optional<int?>(2100), Month = new Optional<int?>(0) });
        var nullFlag = validator.Validate(new CloseTimePeriodCommand { Year = new Optional<int?>(2027), Month = new Optional<int?>(3), TransferToPayroll = new Optional<bool?>(null) });
        var good = validator.Validate(new CloseTimePeriodCommand { Year = new Optional<int?>(2027), Month = new Optional<int?>(3), TransferToPayroll = new Optional<bool?>(true) });

        Assert.Equal(["month", "year"], Fields(empty));
        Assert.Equal(["month", "year"], Fields(outside));
        Assert.Equal(["month"], Fields(lower));
        Assert.Equal(["transfer_to_payroll"], Fields(nullFlag));
        Assert.True(good.IsValid);
    }

    /// <summary>Reopening needs a reason of at least three characters.</summary>
    [Fact]
    public void Reopening_RequiresAReason()
    {
        var validator = new ReopenTimeClosingCommandValidator();

        Assert.Equal(["reason"], Fields(validator.Validate(new ReopenTimeClosingCommand())));
        Assert.Equal(["reason"], Fields(validator.Validate(new ReopenTimeClosingCommand { Reason = new Optional<string?>("ab") })));
        Assert.True(validator.Validate(new ReopenTimeClosingCommand { Reason = new Optional<string?>("Corrections") }).IsValid);
    }

    /// <summary>The transfer to the payroll inputs needs a real month.</summary>
    [Fact]
    public void Transfer_RequiresARealMonth()
    {
        var validator = new TransferTimeToPayrollCommandValidator();

        Assert.True(validator.Validate(new TransferTimeToPayrollCommand(2027, 3)).IsValid);
        Assert.Equal(["month"], Fields(validator.Validate(new TransferTimeToPayrollCommand(2027, 13))));
        Assert.Equal(["year"], Fields(validator.Validate(new TransferTimeToPayrollCommand(1999, 3))));
    }

    /// <summary>A badge needs a user and a code.</summary>
    [Fact]
    public void Badge_RequiresAUserAndACode()
    {
        var validator = new CreateTimeBadgeCommandValidator();
        var empty = validator.Validate(new CreateTimeBadgeCommand());
        var tooLong = validator.Validate(new CreateTimeBadgeCommand { EmployeeId = new Optional<Guid?>(Ada), BadgeCode = new Optional<string?>(new string('b', 121)), IsActive = new Optional<bool?>(null) });

        Assert.Equal(["badge_code", "employee_id"], Fields(empty));
        Assert.Equal(["badge_code", "is_active"], Fields(tooLong));
        Assert.True(validator.Validate(new CreateTimeBadgeCommand { EmployeeId = new Optional<Guid?>(Ada), BadgeCode = new Optional<string?>("B-1") }).IsValid);
    }

    /// <summary>A schedule group needs a name.</summary>
    [Fact]
    public void ScheduleGroup_RequiresAName()
    {
        var validator = new CreateScheduleGroupCommandValidator();

        Assert.Equal(["name"], Fields(validator.Validate(new CreateScheduleGroupCommand())));
        Assert.Equal(["is_active", "name"], Fields(validator.Validate(new CreateScheduleGroupCommand { Name = new Optional<string?>(new string('g', 121)), IsActive = new Optional<bool?>(null) })));
        Assert.True(validator.Validate(new CreateScheduleGroupCommand { Name = new Optional<string?>("Shop") }).IsValid);
    }

    /// <summary>A version of the rules of a group is bounded in every value.</summary>
    [Fact]
    public void ScheduleRule_BoundsItsValues()
    {
        var validator = new AddScheduleGroupRuleCommandValidator();
        var empty = validator.Validate(new AddScheduleGroupRuleCommand());
        var outside = validator.Validate(new AddScheduleGroupRuleCommand
        {
            ValidFrom = new Optional<DateOnly?>(new DateOnly(2027, 1, 1)),
            ToleranceBeforeMinutes = new Optional<int?>(121),
            ToleranceAfterMinutes = new Optional<int?>(-1),
            RoundingMinutes = new Optional<int?>(61),
            RoundingMode = new Optional<string?>("up"),
            NightAllowancePercent = new Optional<decimal?>(300.5m),
            SundayAllowancePercent = new Optional<decimal?>(-1m),
            HolidayAllowancePercent = new Optional<decimal?>(301m),
            DailyAllowanceAmount = new Optional<decimal?>(-0.5m),
            DailyAllowanceMinimumMinutes = new Optional<int?>(1441),
        });
        var good = validator.Validate(new AddScheduleGroupRuleCommand
        {
            ValidFrom = new Optional<DateOnly?>(new DateOnly(2027, 1, 1)),
            ToleranceBeforeMinutes = new Optional<int?>(5),
            RoundingMinutes = new Optional<int?>(15),
            RoundingMode = new Optional<string?>(PunchRoundingModes.EmployeeFavour),
            NightAllowancePercent = new Optional<decimal?>(25m),
            DailyAllowanceAmount = new Optional<decimal?>(12.5m),
        });

        Assert.Equal(["valid_from"], Fields(empty));
        Assert.Equal(["daily_allowance_amount", "daily_allowance_minimum_minutes", "holiday_allowance_percent", "night_allowance_percent", "rounding_minutes", "rounding_mode", "sunday_allowance_percent", "tolerance_after_minutes", "tolerance_before_minutes"], Fields(outside));
        Assert.True(good.IsValid);
        Assert.Equal(["none", "nearest", "employee_favour", "employer_favour"], PunchRoundingModes.All);
    }

    /// <summary>A member needs a user and a period that does not end before it starts.</summary>
    [Fact]
    public void ScheduleMember_RequiresAUserAndAPeriod()
    {
        var validator = new AddScheduleGroupMemberCommandValidator();
        var empty = validator.Validate(new AddScheduleGroupMemberCommand());
        var reversed = validator.Validate(new AddScheduleGroupMemberCommand { EmployeeId = new Optional<Guid?>(Ada), ValidFrom = new Optional<DateOnly?>(new DateOnly(2027, 2, 1)), ValidTo = new Optional<DateOnly?>(new DateOnly(2027, 1, 1)) });
        var open = validator.Validate(new AddScheduleGroupMemberCommand { EmployeeId = new Optional<Guid?>(Ada), ValidFrom = new Optional<DateOnly?>(new DateOnly(2027, 2, 1)) });

        Assert.Equal(["employee_id", "valid_from"], Fields(empty));
        Assert.Equal(["valid_to"], Fields(reversed));
        Assert.True(open.IsValid);
    }

    /// <summary>The errors carry their codes and fields.</summary>
    [Fact]
    public void Errors_CarryTheirCodes()
    {
        Assert.Equal("hr_overtime_rule_not_found", TimeRulesErrors.OvertimeRuleNotFound().Code);
        Assert.Equal("code", TimeRulesErrors.OvertimeRuleCodeExists().Field);
        Assert.Equal("valid_to", TimeRulesErrors.OvertimeRulePeriod().Field);
        Assert.Equal("hr_time_closing_not_found", TimeRulesErrors.ClosingNotFound().Code);
        var closed = TimeRulesErrors.ClosingAlreadyClosed(2027, 3);
        Assert.Equal("hr_time_closing_already_closed", closed.Code);
        Assert.Contains("03/2027", closed.Message, StringComparison.Ordinal);
        Assert.IsType<ConflictException>(TimeRulesErrors.ClosingNotClosed());
        Assert.Equal("badge_code", TimeRulesErrors.BadgeCodeExists().Field);
        Assert.Equal("hr_schedule_group_not_found", TimeRulesErrors.ScheduleGroupNotFound().Code);
        Assert.Equal("name", TimeRulesErrors.ScheduleGroupNameExists().Field);
        Assert.Equal("valid_from", TimeRulesErrors.ScheduleRuleVersionExists().Field);
    }

    /// <summary>The night work compensation constants are the ones of ArG Art. 17b.</summary>
    [Fact]
    public void NightCompensation_UsesTheStatutoryValues()
    {
        Assert.Equal(25, NightWorkCompensation.RegularNightShiftsThreshold);
        Assert.Equal(10, NightWorkCompensation.TimeCompensationPercent);
        Assert.Equal(25, NightWorkCompensation.CashSupplementPercent);
        Assert.Equal("cash_25_percent", new NightCompensationBalance().CompensationMode);
        Assert.Equal("time_10_percent", NightCompensationModes.Time10Percent);
        Assert.Equal(["1001", "1010", "1020", "1030"], [PayrollWageTypes.Hourly, PayrollWageTypes.Overtime125, PayrollWageTypes.Night125, PayrollWageTypes.Sunday150]);
    }

    private static CreateOvertimeRuleCommand Create() => new()
    {
        Code = new Optional<string?>("OT25"),
        Name = new Optional<string?>("Overtime 25"),
        Basis = new Optional<string?>("daily"),
        ThresholdMinutes = new Optional<int?>(480),
        PremiumPercent = new Optional<decimal?>(25m),
    };

    private static string[] Fields(ValidationResult result) => [.. result.Errors.Select(x => x.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];
}
