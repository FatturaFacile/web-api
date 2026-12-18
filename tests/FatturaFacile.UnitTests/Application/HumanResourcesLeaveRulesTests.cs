// <copyright file="HumanResourcesLeaveRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Leave;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.HumanResources;
using FluentValidation.Results;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The accrual arithmetic, the field rules and the state rules of leave.</summary>
public sealed class HumanResourcesLeaveRulesTests
{
    private static readonly DateOnly March = new(2027, 3, 1);

    /// <summary>A policy of the employment type wins over a generic one, then the latest wins; invalid ones are skipped.</summary>
    [Fact]
    public void PolicyFor_PrefersTheEmploymentType_ThenTheLatest()
    {
        var generic = new LeaveAccrualPolicy { Code = "G", ValidFrom = new DateOnly(2027, 1, 1) };
        var newerGeneric = new LeaveAccrualPolicy { Code = "G2", ValidFrom = new DateOnly(2027, 2, 1) };
        var partTime = new LeaveAccrualPolicy { Code = "P", EmploymentType = "part_time", ValidFrom = new DateOnly(2026, 1, 1) };
        var inactive = new LeaveAccrualPolicy { Code = "I", EmploymentType = "full_time", ValidFrom = new DateOnly(2027, 1, 1), IsActive = false };
        var expired = new LeaveAccrualPolicy { Code = "E", EmploymentType = "full_time", ValidFrom = new DateOnly(2026, 1, 1), ValidTo = new DateOnly(2027, 2, 28) };
        var future = new LeaveAccrualPolicy { Code = "F", EmploymentType = "full_time", ValidFrom = new DateOnly(2027, 4, 1) };
        LeaveAccrualPolicy[] all = [generic, newerGeneric, partTime, inactive, expired, future];

        Assert.Same(partTime, LeaveAccrualCalculator.PolicyFor(all, "part_time", March));
        Assert.Same(newerGeneric, LeaveAccrualCalculator.PolicyFor(all, "full_time", March));
        Assert.Null(LeaveAccrualCalculator.PolicyFor([], "full_time", March));
    }

    /// <summary>The journal period is the month, or the year for a yearly grant.</summary>
    [Fact]
    public void Period_FollowsTheFrequency()
    {
        Assert.Equal("2027-03", LeaveAccrualCalculator.Period(policy: null, 2027, 3));
        Assert.Equal("2027-03", LeaveAccrualCalculator.Period(new LeaveAccrualPolicy(), 2027, 3));
        Assert.Equal("2027-YR", LeaveAccrualCalculator.Period(new LeaveAccrualPolicy { AccrualFrequency = LeaveAccrualFrequencies.Yearly }, 2027, 3));
    }

    /// <summary>Without a policy only a monthly type accrues, by a twelfth, and never beyond its yearly entitlement.</summary>
    [Fact]
    public void Accrue_WithoutPolicy_UsesTheType()
    {
        var monthly = new LeaveType { AnnualEntitlementHours = 120m };
        var yearly = new LeaveType { AnnualEntitlementHours = 120m, AccrualFrequency = LeaveAccrualFrequencies.Yearly };
        var opened = new LeaveBalance { AccruedHours = 120m, AvailableHours = 120m };
        var empty = new LeaveBalance();

        Assert.Null(LeaveAccrualCalculator.Accrue(empty, yearly, policy: null, 1m));
        Assert.Equal(0m, LeaveAccrualCalculator.Accrue(opened, monthly, policy: null, 1m));
        Assert.Equal(120m, opened.AccruedHours);
        Assert.Equal(10m, LeaveAccrualCalculator.Accrue(empty, monthly, policy: null, 1m));
        Assert.Equal(10m, empty.AccruedHours);
        Assert.Equal(10m, empty.AvailableHours);
    }

    /// <summary>A policy prorates by the FTE ratio, grants a yearly entitlement at once and honours its balance cap.</summary>
    [Fact]
    public void Accrue_WithPolicy_ProratesGrantsAndCaps()
    {
        var type = new LeaveType { AnnualEntitlementHours = 0m, AccrualFrequency = LeaveAccrualFrequencies.None };
        var prorated = new LeaveAccrualPolicy { AnnualEntitlementHours = 240m };
        var flat = new LeaveAccrualPolicy { AnnualEntitlementHours = 240m, ProrateByFte = false };
        var yearly = new LeaveAccrualPolicy { AnnualEntitlementHours = 48m, AccrualFrequency = LeaveAccrualFrequencies.Yearly };
        var capped = new LeaveAccrualPolicy { AnnualEntitlementHours = 240m, MaxBalanceHours = 25m };

        Assert.Equal(10m, LeaveAccrualCalculator.Accrue(new LeaveBalance(), type, prorated, 0.5m));
        Assert.Equal(20m, LeaveAccrualCalculator.Accrue(new LeaveBalance(), type, flat, 0.5m));
        Assert.Equal(48m, LeaveAccrualCalculator.Accrue(new LeaveBalance(), type, yearly, 1m));

        var balance = new LeaveBalance { AccruedHours = 20m, AvailableHours = 20m };
        Assert.Equal(5m, LeaveAccrualCalculator.Accrue(balance, type, capped, 1m));
        Assert.Equal(25m, balance.AvailableHours);
        Assert.Equal(25m, balance.AccruedHours);

        var full = new LeaveBalance { AccruedHours = 30m, AvailableHours = 30m };
        Assert.Equal(0m, LeaveAccrualCalculator.Accrue(full, type, capped, 1m));
        Assert.Equal(25m, full.AvailableHours);
    }

    /// <summary>A leave type needs its identity, a known category and hours with at most two decimals.</summary>
    [Fact]
    public void LeaveType_Rules_ReportEveryField()
    {
        var failures = new List<ValidationFailure>();
        LeaveValidation.Check(failures, new CreateLeaveTypeCommand(), creating: true);
        var fields = failures.Select(x => x.PropertyName).ToArray();
        Assert.Contains("code", fields);
        Assert.Contains("name", fields);
        Assert.Contains("category", fields);
        Assert.Contains("annual_entitlement_hours", fields);

        failures.Clear();
        LeaveValidation.Check(
            failures,
            new UpdateLeaveTypeCommand
            {
                Category = new Optional<string?>("holiday"),
                AnnualEntitlementHours = new Optional<decimal?>(10.123m),
                MaxCarryoverHours = new Optional<decimal?>(10000m),
                AccrualFrequency = new Optional<string?>("weekly"),
            },
            creating: false);
        fields = [.. failures.Select(x => x.PropertyName)];
        Assert.Contains("category", fields);
        Assert.Contains("annual_entitlement_hours", fields);
        Assert.Contains("max_carryover_hours", fields);
        Assert.Contains("accrual_frequency", fields);
        Assert.DoesNotContain("code", fields);

        failures.Clear();
        LeaveValidation.Check(failures, new UpdateLeaveTypeCommand { Category = new Optional<string?>("sick"), AccrualFrequency = new Optional<string?>("none"), AnnualEntitlementHours = new Optional<decimal?>(0m) }, creating: false);
        Assert.Empty(failures);
    }

    /// <summary>A policy needs its type, code, entitlement and start; the end cannot precede the start.</summary>
    [Fact]
    public void Policy_Rules_ReportEveryField()
    {
        var failures = new List<ValidationFailure>();
        LeaveValidation.Check(failures, new CreateLeaveAccrualPolicyCommand(), creating: true);
        var fields = failures.Select(x => x.PropertyName).ToArray();
        foreach (var field in new[] { "leave_type_id", "code", "name", "annual_entitlement_hours", "valid_from" })
        {
            Assert.Contains(field, fields);
        }

        failures.Clear();
        LeaveValidation.Check(
            failures,
            new UpdateLeaveAccrualPolicyCommand
            {
                EmploymentType = new Optional<string?>("volunteer"),
                AccrualFrequency = new Optional<string?>("none"),
                MaxBalanceHours = new Optional<decimal?>(-1m),
                SourceReference = new Optional<string?>(new string('x', 501)),
                ValidFrom = new Optional<DateOnly?>(new DateOnly(2027, 5, 1)),
                ValidTo = new Optional<DateOnly?>(new DateOnly(2027, 4, 1)),
            },
            creating: false);
        fields = [.. failures.Select(x => x.PropertyName)];
        foreach (var field in new[] { "employment_type", "accrual_frequency", "max_balance_hours", "source_reference", "valid_to" })
        {
            Assert.Contains(field, fields);
        }
    }

    /// <summary>Only a pending request that no workflow holds can be decided.</summary>
    [Fact]
    public void EnsureDecidable_RefusesDecidedAndLockedRequests()
    {
        LeaveBook.EnsureDecidable(new LeaveRequest());

        var approved = Assert.Throws<ConflictException>(() => LeaveBook.EnsureDecidable(new LeaveRequest { Status = LeaveRequestStatuses.Approved }));
        Assert.Equal("hr_leave_not_decidable", approved.Code);
        var locked = Assert.Throws<ConflictException>(() => LeaveBook.EnsureDecidable(new LeaveRequest { IsLocked = true }));
        Assert.Equal("hr_leave_in_workflow", locked.Code);
        Assert.Throws<ArgumentNullException>(() => LeaveBook.EnsureDecidable(null!));
    }
}
