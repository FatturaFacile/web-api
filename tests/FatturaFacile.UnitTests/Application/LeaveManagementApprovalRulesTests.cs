// <copyright file="LeaveManagementApprovalRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Application.LeaveManagement;
using FatturaFacile.Application.Mapping;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.LeaveManagement;
using Microsoft.Extensions.Logging.Abstractions;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The rules of the approval chains, delegations, calendars and the comporto and curtailment arithmetic of leave management.</summary>
public sealed class LeaveManagementApprovalRulesTests
{
    private static readonly DateOnly Today = new(2027, 6, 15);

    /// <summary>The mapping profile is valid and the delegation view leaves the active flag to the handler.</summary>
    [Fact]
    public void MappingProfile_IsValid_AndMapsTheRecords()
    {
        var configuration = new MapperConfiguration(cfg => cfg.AddProfile<LeaveManagementMappingProfile>(), NullLoggerFactory.Instance);
        configuration.AssertConfigurationIsValid();
        var mapper = configuration.CreateMapper();

        var calendar = mapper.Map<LmHolidayCalendarDto>(new LmHolidayCalendar
        {
            Code = "TI-2027",
            HolidaysJson = /*lang=json,strict*/ """[{"date":"2027-01-01","name":"New Year","scope":"federal","is_sunday":false}]""",
        });
        var step = mapper.Map<LmApprovalStepDto>(new LmRequestApprovalStep { StepOrder = 2, ApproverKind = LmApproverKinds.Role, ApproverRole = "hr" });
        var delegation = mapper.Map<LmDelegationDto>(new LmApprovalDelegation { ValidFrom = Today, ValidTo = Today });

        Assert.Equal("New Year", Assert.Single(calendar.Holidays).Name);
        Assert.Equal(LmHolidayJson.DefaultWorkingDays, calendar.WorkingDays);
        Assert.Equal(2, step.StepOrder);
        Assert.Equal("pending", step.Decision);
        Assert.False(delegation.IsActive);
    }

    /// <summary>A delegation applies from the first to the last day, both included, until it is revoked.</summary>
    [Fact]
    public void IsActiveAt_CoversTheWholePeriod_UntilRevoked()
    {
        var delegation = new LmApprovalDelegation { ValidFrom = Today, ValidTo = Today.AddDays(2) };

        Assert.False(LmViews.IsActiveAt(delegation, Today.AddDays(-1)));
        Assert.True(LmViews.IsActiveAt(delegation, Today));
        Assert.True(LmViews.IsActiveAt(delegation, Today.AddDays(2)));
        Assert.False(LmViews.IsActiveAt(delegation, Today.AddDays(3)));
        delegation.RevokedAt = DateTime.UtcNow;
        Assert.False(LmViews.IsActiveAt(delegation, Today));
    }

    /// <summary>The chain view orders the steps.</summary>
    [Fact]
    public void Chain_OrdersTheSteps()
    {
        var chain = new LmApprovalChain { Name = "Vacation", LeaveType = LmLeaveTypeCodes.AnnualVacation, Country = "CH" };
        var view = LmViews.Chain(
            chain,
            [new LmApprovalChainStep { StepOrder = 2, Label = "HR" }, new LmApprovalChainStep { StepOrder = 1, Label = "Manager" }]);

        Assert.Equal(["Manager", "HR"], view.Steps.Select(x => x.Label));
        Assert.Equal("CH", view.Country);
    }

    /// <summary>The chain validator follows the Laravel rules.</summary>
    /// <returns>A task that completes when the checks are done.</returns>
    [Fact]
    public async Task ChainValidator_FollowsTheLaravelRules()
    {
        var validator = new SaveApprovalChainCommandValidator();

        var empty = await validator.ValidateAsync(new SaveApprovalChainCommand());
        var tooMany = await validator.ValidateAsync(Chain(Enumerable.Repeat(new LmChainStepInput { ApproverKind = LmApproverKinds.LineManager }, 4).ToList()));
        var none = await validator.ValidateAsync(Chain([]));
        var broken = await validator.ValidateAsync(new SaveApprovalChainCommand
        {
            Name = new string('n', 161),
            LeaveType = "Nope",
            Country = "FR",
            Steps =
            [
                new LmChainStepInput { ApproverKind = "boss", ApproverRole = "ceo", Label = new string('l', 121) },
                new LmChainStepInput { ApproverKind = LmApproverKinds.Role },
                new LmChainStepInput { ApproverKind = LmApproverKinds.User },
                new LmChainStepInput(),
            ],
        });
        var valid = await validator.ValidateAsync(Chain([new LmChainStepInput { ApproverKind = LmApproverKinds.Role, ApproverRole = LmApproverRoles.Hr }]));

        Assert.Contains(empty.Errors, e => string.Equals(e.PropertyName, "name", StringComparison.Ordinal));
        Assert.Contains(empty.Errors, e => string.Equals(e.PropertyName, "leave_type", StringComparison.Ordinal));
        Assert.Contains(empty.Errors, e => string.Equals(e.PropertyName, "steps", StringComparison.Ordinal));
        Assert.Contains(tooMany.Errors, e => e.ErrorMessage.Contains("more than 3", StringComparison.Ordinal));
        Assert.Contains(none.Errors, e => e.ErrorMessage.Contains("at least 1", StringComparison.Ordinal));
        Assert.Contains(broken.Errors, e => string.Equals(e.PropertyName, "name", StringComparison.Ordinal));
        Assert.Contains(broken.Errors, e => string.Equals(e.PropertyName, "leave_type", StringComparison.Ordinal));
        Assert.Contains(broken.Errors, e => string.Equals(e.PropertyName, "country", StringComparison.Ordinal));
        Assert.Contains(broken.Errors, e => string.Equals(e.PropertyName, "steps.0.approver_kind", StringComparison.Ordinal));
        Assert.Contains(broken.Errors, e => string.Equals(e.PropertyName, "steps.0.approver_role", StringComparison.Ordinal));
        Assert.Contains(broken.Errors, e => string.Equals(e.PropertyName, "steps.0.label", StringComparison.Ordinal));
        Assert.Contains(broken.Errors, e => string.Equals(e.PropertyName, "steps.1.approver_role", StringComparison.Ordinal));
        Assert.Contains(broken.Errors, e => string.Equals(e.PropertyName, "steps.2.approver_user_id", StringComparison.Ordinal));
        Assert.Contains(broken.Errors, e => string.Equals(e.PropertyName, "steps.3.approver_kind", StringComparison.Ordinal));
        Assert.True(valid.IsValid);
    }

    /// <summary>The delegation validator needs the delegate, both days, an ordered period and a short reason.</summary>
    /// <returns>A task that completes when the checks are done.</returns>
    [Fact]
    public async Task DelegationValidator_FollowsTheLaravelRules()
    {
        var validator = new CreateDelegationCommandValidator();

        var empty = await validator.ValidateAsync(new CreateDelegationCommand());
        var reversed = await validator.ValidateAsync(new CreateDelegationCommand
        {
            DelegateUserId = Guid.NewGuid(),
            ValidFrom = Today,
            ValidTo = Today.AddDays(-1),
            Reason = new string('r', 256),
        });
        var valid = await validator.ValidateAsync(new CreateDelegationCommand { DelegateUserId = Guid.NewGuid(), ValidFrom = Today, ValidTo = Today });

        Assert.Contains(empty.Errors, e => string.Equals(e.PropertyName, "delegate_user_id", StringComparison.Ordinal));
        Assert.Contains(empty.Errors, e => string.Equals(e.PropertyName, "valid_from", StringComparison.Ordinal));
        Assert.Contains(empty.Errors, e => string.Equals(e.PropertyName, "valid_to", StringComparison.Ordinal));
        Assert.Contains(reversed.Errors, e => string.Equals(e.PropertyName, "valid_to", StringComparison.Ordinal));
        Assert.Contains(reversed.Errors, e => string.Equals(e.PropertyName, "reason", StringComparison.Ordinal));
        Assert.True(valid.IsValid);
    }

    /// <summary>The department calendar validator checks the days, the period and the country.</summary>
    /// <returns>A task that completes when the checks are done.</returns>
    [Fact]
    public async Task DepartmentCalendarValidator_ChecksDaysPeriodAndCountry()
    {
        var validator = new GetDepartmentCalendarQueryValidator();

        var empty = await validator.ValidateAsync(new GetDepartmentCalendarQuery(null, null, null, null, null));
        var garbage = await validator.ValidateAsync(new GetDepartmentCalendarQuery("2027/06/01", "later", null, "FR", null));
        var reversed = await validator.ValidateAsync(new GetDepartmentCalendarQuery("2027-06-10", "2027-06-01", null, "ch", null));
        var tooLong = await validator.ValidateAsync(new GetDepartmentCalendarQuery("2027-01-01", "2028-06-01", null, "IT", null));

        Assert.True(empty.IsValid);
        Assert.Contains(garbage.Errors, e => string.Equals(e.PropertyName, "from", StringComparison.Ordinal));
        Assert.Contains(garbage.Errors, e => string.Equals(e.PropertyName, "to", StringComparison.Ordinal));
        Assert.Contains(garbage.Errors, e => string.Equals(e.PropertyName, "country", StringComparison.Ordinal));
        Assert.Single(reversed.Errors);
        Assert.Single(tooLong.Errors);
    }

    /// <summary>The comporto validator needs the employee and a sane year and country.</summary>
    /// <returns>A task that completes when the checks are done.</returns>
    [Fact]
    public async Task ComportoValidator_ChecksEmployeeYearAndCountry()
    {
        var validator = new EvaluateComportoQueryValidator();

        var empty = await validator.ValidateAsync(new EvaluateComportoQuery(null, null, null, ApplyCurtailment: false));
        var broken = await validator.ValidateAsync(new EvaluateComportoQuery("x", 1999, "FR", ApplyCurtailment: false));
        var valid = await validator.ValidateAsync(new EvaluateComportoQuery("x", 2027, "ch", ApplyCurtailment: true));

        Assert.Equal("employee_id", Assert.Single(empty.Errors).PropertyName);
        Assert.Contains(broken.Errors, e => string.Equals(e.PropertyName, "fiscal_year", StringComparison.Ordinal));
        Assert.Contains(broken.Errors, e => string.Equals(e.PropertyName, "country", StringComparison.Ordinal));
        Assert.True(valid.IsValid);
    }

    /// <summary>The comporto grows with the sick days of the window and turns critical, then exceeded.</summary>
    /// <param name="days">The days of the case.</param>
    /// <param name="status">The status of the case.</param>
    /// <param name="percent">The percent of the case.</param>
    [Theory]
    [InlineData(0, "ok", 0.0)]
    [InlineData(134, "ok", 74.44)]
    [InlineData(135, "warning_75", 75.0)]
    [InlineData(162, "critical_90", 90.0)]
    [InlineData(180, "exceeded", 100.0)]
    [InlineData(200, "exceeded", 111.11)]
    public void Comporto_ReportsTheStatus(int days, string status, double percent)
    {
        var comporto = LmAbsenceRules.Comporto([(Today, Today, days)], Today.AddMonths(-12), 12, 180, applicable: true);

        Assert.Equal(status, comporto.Status);
        Assert.Equal(Math.Round((decimal)percent, 8, MidpointRounding.ToEven), comporto.UtilizationPercent);
        Assert.Equal(Math.Max(0, 180 - days), comporto.RemainingDays);
        Assert.True(comporto.Applicable);
    }

    /// <summary>An absence that began before the window counts only from the first day of the window; a ceiling of zero never fills.</summary>
    [Fact]
    public void Comporto_CutsTheAbsenceAtTheWindow_AndToleratesAZeroCeiling()
    {
        var windowStart = Today.AddMonths(-12);

        var cut = LmAbsenceRules.Comporto([(windowStart.AddDays(-10), windowStart.AddDays(4), 15m)], windowStart, 12, 180, applicable: false);
        var zero = LmAbsenceRules.Comporto([], windowStart, 12, maxDays: 0, applicable: false);

        Assert.Equal(5m, cut.SickDaysInWindow);
        Assert.False(cut.Applicable);
        Assert.Equal(0m, zero.UtilizationPercent);
        Assert.Equal("exceeded", zero.Status);
    }

    /// <summary>The first month of absence is free; every further full month takes a twelfth of the vacation off.</summary>
    [Fact]
    public void Curtailment_TakesATwelfthPerFullMonthAfterTheGrace()
    {
        var year = new DateOnly(2027, 1, 1);

        var none = LmAbsenceRules.Curtailment([], 2027, 20m, 1, applicable: true);
        var grace = LmAbsenceRules.Curtailment([(year, year.AddDays(29))], 2027, 20m, 1, applicable: true);
        var reduced = LmAbsenceRules.Curtailment([(year.AddDays(-20), year.AddDays(89)), (new DateOnly(2027, 12, 1), new DateOnly(2028, 1, 31))], 2027, 24m, 1, applicable: true);
        var capped = LmAbsenceRules.Curtailment([(year, new DateOnly(2027, 12, 31))], 2027, 24m, 0, applicable: false);

        Assert.Equal(0m, none.ReductionDays);
        Assert.Equal(0, grace.ReducibleMonths);
        Assert.Equal(20m, grace.NetEntitlementDays);
        Assert.Equal(3, reduced.ReducibleMonths);
        Assert.Equal("3/12", reduced.ReductionFraction);
        Assert.Equal(6m, reduced.ReductionDays);
        Assert.Equal(18m, reduced.NetEntitlementDays);
        Assert.Equal(12, capped.ReducibleMonths);
        Assert.Equal(0m, capped.NetEntitlementDays);
        Assert.False(capped.Applicable);
        Assert.False(reduced.AppliedToLedger);
    }

    /// <summary>The country of an employee comes from the metadata, then the currency, then the nationality.</summary>
    [Fact]
    public void CountryOf_FollowsTheLaravelPrecedence()
    {
        Assert.Equal("IT", LmAbsenceRules.CountryOf(new Employee { Currency = "CHF", Metadata = /*lang=json,strict*/ """{"country":"it"}""" }));
        Assert.Equal("CH", LmAbsenceRules.CountryOf(new Employee { Currency = "CHF" }));
        Assert.Equal("CH", LmAbsenceRules.CountryOf(new Employee { Currency = "EUR", Nationality = "ch" }));
        Assert.Equal("IT", LmAbsenceRules.CountryOf(new Employee { Currency = "EUR", Nationality = "IT" }));
        Assert.Equal("CH", LmAbsenceRules.CountryOf(new Employee { Currency = "CHF", Metadata = /*lang=json,strict*/ """{"country":"FR"}""" }));
        Assert.Equal("CH", LmAbsenceRules.CountryOf(new Employee { Currency = "CHF", Metadata = "{broken" }));
        Assert.Equal("CH", LmAbsenceRules.CountryOf(new Employee { Currency = "CHF", Metadata = "[1]" }));
    }

    /// <summary>The stored holidays and working days are read leniently.</summary>
    [Fact]
    public void HolidayJson_ReadsLeniently()
    {
        Assert.Empty(LmHolidayJson.Holidays(null));
        Assert.Empty(LmHolidayJson.Holidays("{}"));
        Assert.Empty(LmHolidayJson.Holidays("[broken"));
        var entries = LmHolidayJson.Holidays(/*lang=json,strict*/ """[{"date":"2027-08-01","name":"Swiss National Day","is_half_day":true,"paid_compensation_applicable":true},{"name":"no date"},5]""");
        var entry = Assert.Single(entries);
        Assert.Equal("custom", entry.Scope);
        Assert.True(entry.IsHalfDay);
        Assert.True(entry.PaidCompensationApplicable);
        Assert.False(entry.IsSunday);

        Assert.Equal(LmHolidayJson.DefaultWorkingDays, LmHolidayJson.WorkingDays(null));
        Assert.Equal(LmHolidayJson.DefaultWorkingDays, LmHolidayJson.WorkingDays("{broken"));
        Assert.Equal(["MON", "TUE"], LmHolidayJson.WorkingDays("""["MON","TUE"]"""));
    }

    /// <summary>The days are written and read as yyyy-MM-dd only.</summary>
    [Fact]
    public void Dates_UseTheIsoDayOnly()
    {
        Assert.True(LmDates.TryParse("2027-02-28", out var day));
        Assert.Equal("2027-02-28", LmDates.Text(day));
        Assert.False(LmDates.TryParse("28/02/2027", out _));
        Assert.False(LmDates.TryParse(null, out _));
    }

    /// <summary>The outcomes of the approval authority tell who decides on whose behalf.</summary>
    [Fact]
    public void StepAuthority_TellsWhoDecides()
    {
        var delegator = Guid.NewGuid();

        Assert.False(LmStepAuthority.None.Allowed);
        Assert.True(LmStepAuthority.Direct.Allowed);
        Assert.Null(LmStepAuthority.Direct.OnBehalfOfUserId);
        Assert.Equal(delegator, LmStepAuthority.OnBehalfOf(delegator).OnBehalfOfUserId);
    }

    /// <summary>The errors carry their stable codes.</summary>
    [Fact]
    public void Errors_CarryStableCodes()
    {
        Assert.Equal("lm_chain_not_found", Assert.IsType<EntityNotFoundException>(LmErrors.ChainNotFound()).Code);
        Assert.Equal("lm_delegation_not_found", LmErrors.DelegationNotFound().Code);
        Assert.Equal("lm_employee_not_found", LmErrors.EmployeeNotFound().Code);
        Assert.Equal("lm_forbidden", LmErrors.Forbidden().Code);
        Assert.Equal("lm_approval_chain_exists", LmErrors.ChainExists().Code);
        Assert.Equal("steps", LmErrors.ChainInvalid().Field);
        Assert.Equal("delegate_user_id", LmErrors.DelegationInvalid().Field);
        Assert.Equal("employee_id", LmErrors.EmployeeIdRequired().Field);
        Assert.Equal("to", LmErrors.PeriodInvalid().Field);
    }

    private static SaveApprovalChainCommand Chain(IReadOnlyList<LmChainStepInput> steps) =>
        new() { Name = "Chain", LeaveType = LmLeaveTypeCodes.AnnualVacation, Steps = steps };
}
