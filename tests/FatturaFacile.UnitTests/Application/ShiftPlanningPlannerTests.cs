// <copyright file="ShiftPlanningPlannerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.ShiftPlanning;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.ShiftPlanning;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The rotation planner, the period rules, the views and the validators of the planner side of shift planning.</summary>
public sealed class ShiftPlanningPlannerTests
{
    private static readonly DateOnly Monday = new(2098, 3, 3);

    /// <summary>A 5x2 pattern works Monday to Friday and changes the template every week, one step ahead for every employee.</summary>
    [Fact]
    public void Planner_FiveByTwo_WorksTheWeekdays_AndRotatesTheTemplatePerWeek()
    {
        var plan = RosterRotationPlanner.Plan(RosterRotationPatterns.FiveByTwo, Monday, Monday.AddDays(13), employeeCount: 2, templateCount: 3);

        Assert.Equal(20, plan.Count);
        Assert.All(plan, slot => Assert.True(slot.Date.DayOfWeek is not (DayOfWeek.Saturday or DayOfWeek.Sunday)));
        Assert.Equal(0, plan.First(s => s.EmployeeIndex == 0 && s.Date == Monday).TemplateIndex);
        Assert.Equal(1, plan.First(s => s.EmployeeIndex == 0 && s.Date == Monday.AddDays(7)).TemplateIndex);
        Assert.Equal(1, plan.First(s => s.EmployeeIndex == 1 && s.Date == Monday).TemplateIndex);
        Assert.Equal(2, plan.First(s => s.EmployeeIndex == 1 && s.Date == Monday.AddDays(7)).TemplateIndex);
    }

    /// <summary>A 5x2 pattern that starts mid-week counts its blocks from the Monday of the first week.</summary>
    [Fact]
    public void Planner_FiveByTwo_StartingMidWeek_CountsWeeksFromTheMonday()
    {
        var wednesday = Monday.AddDays(2);
        var plan = RosterRotationPlanner.Plan(RosterRotationPatterns.FiveByTwo, wednesday, wednesday.AddDays(7), employeeCount: 1, templateCount: 2);

        Assert.Equal(0, plan.First(s => s.Date == wednesday).TemplateIndex);
        Assert.Equal(1, plan.First(s => s.Date == Monday.AddDays(7)).TemplateIndex);
        Assert.DoesNotContain(plan, s => s.Date == Monday.AddDays(5));
    }

    /// <summary>A 6x6 pattern works six days and rests six, and the two halves of the team are offset by half a cycle.</summary>
    [Fact]
    public void Planner_SixBySix_OffsetsTheHalvesOfTheTeam()
    {
        var plan = RosterRotationPlanner.Plan(RosterRotationPatterns.SixBySix, Monday, Monday.AddDays(11), employeeCount: 2, templateCount: 2);

        Assert.Equal(12, plan.Count);
        Assert.Equal(Enumerable.Range(0, 6).Select(Monday.AddDays), plan.Where(s => s.EmployeeIndex == 0).Select(s => s.Date));
        Assert.Equal(Enumerable.Range(6, 6).Select(Monday.AddDays), plan.Where(s => s.EmployeeIndex == 1).Select(s => s.Date));
        Assert.All(plan.Where(s => s.EmployeeIndex == 0), s => Assert.Equal(0, s.TemplateIndex));
        Assert.All(plan.Where(s => s.EmployeeIndex == 1), s => Assert.Equal(0, s.TemplateIndex));
    }

    /// <summary>Nobody to rotate or nothing to rotate through gives an empty plan.</summary>
    [Fact]
    public void Planner_WithoutTeamOrTemplates_IsEmpty()
    {
        Assert.Empty(RosterRotationPlanner.Plan(RosterRotationPatterns.FiveByTwo, Monday, Monday.AddDays(6), employeeCount: 0, templateCount: 1));
        Assert.Empty(RosterRotationPlanner.Plan(RosterRotationPatterns.SixBySix, Monday, Monday.AddDays(6), employeeCount: 1, templateCount: 0));
    }

    /// <summary>The patterns know their cycle and their working days.</summary>
    [Fact]
    public void Patterns_KnowTheirCycle()
    {
        Assert.Equal([RosterRotationPatterns.FiveByTwo, RosterRotationPatterns.SixBySix], RosterRotationPatterns.All);
        Assert.Equal(7, RosterRotationPatterns.CycleDays(RosterRotationPatterns.FiveByTwo));
        Assert.Equal(5, RosterRotationPatterns.WorkDays(RosterRotationPatterns.FiveByTwo));
        Assert.Equal(12, RosterRotationPatterns.CycleDays(RosterRotationPatterns.SixBySix));
        Assert.Equal(6, RosterRotationPatterns.WorkDays(RosterRotationPatterns.SixBySix));
    }

    /// <summary>A week ends six days after its start, a month on its last day; badly shaped periods are refused.</summary>
    [Fact]
    public void PeriodRules_ComputeTheEnd_AndRefuseMalformedPeriods()
    {
        Assert.Equal(Monday.AddDays(6), RosterPeriodRules.EndOf(RosterPeriodTypes.Weekly, Monday));
        Assert.Equal(new DateOnly(2098, 2, 28), RosterPeriodRules.EndOf(RosterPeriodTypes.Monthly, new DateOnly(2098, 2, 1)));
        Assert.Equal(new DateOnly(2096, 2, 29), RosterPeriodRules.EndOf(RosterPeriodTypes.Monthly, new DateOnly(2096, 2, 1)));

        RosterPeriodRules.AssertWellFormed(new RosterSchedulePeriod { PeriodType = RosterPeriodTypes.Weekly, StartDate = Monday, EndDate = Monday.AddDays(6) });
        RosterPeriodRules.AssertWellFormed(new RosterSchedulePeriod { PeriodType = RosterPeriodTypes.Monthly, StartDate = new DateOnly(2098, 3, 1), EndDate = new DateOnly(2098, 3, 31) });
        foreach (var bad in new[]
        {
            new RosterSchedulePeriod { PeriodType = RosterPeriodTypes.Weekly, StartDate = Monday, EndDate = Monday.AddDays(5) },
            new RosterSchedulePeriod { PeriodType = RosterPeriodTypes.Monthly, StartDate = new DateOnly(2098, 3, 2), EndDate = new DateOnly(2098, 3, 31) },
            new RosterSchedulePeriod { PeriodType = RosterPeriodTypes.Monthly, StartDate = new DateOnly(2098, 3, 1), EndDate = new DateOnly(2098, 3, 30) },
        })
        {
            Assert.Equal("roster_period_malformed", Assert.Throws<BusinessRuleViolationException>(() => RosterPeriodRules.AssertWellFormed(bad)).Code);
        }

        Assert.Throws<ArgumentNullException>(() => RosterPeriodRules.AssertWellFormed(null!));
    }

    /// <summary>The views of a period and of a template carry what the screens need.</summary>
    [Fact]
    public void Views_ShowPeriodsAndTemplates()
    {
        var published = new DateTime(2098, 3, 1, 8, 0, 0, DateTimeKind.Unspecified);
        var period = new RosterSchedulePeriod { PeriodType = RosterPeriodTypes.Weekly, Jurisdiction = RosterJurisdictions.Italy, StartDate = Monday, EndDate = Monday.AddDays(6), Status = RosterStatuses.Published, PublishedAt = published };
        var view = RosterViews.PeriodOf(period);
        Assert.Equal(RosterJurisdictions.Italy, view.Jurisdiction);
        Assert.Equal(DateTimeKind.Utc, view.PublishedAt!.Value.Kind);
        Assert.Null(view.LockedAt);
        Assert.Equal(DateTimeKind.Utc, RosterViews.PeriodOf(new RosterSchedulePeriod { LockedAt = published }).LockedAt!.Value.Kind);

        var template = new RosterShiftTemplate { Code = "EARLY", NameJson = /*lang=json,strict*/ "{\"en\":\"Early\"}", StartTime = new TimeOnly(6, 0), EndTime = new TimeOnly(14, 30), BreakMinutes = 30, ColorHex = "#112233" };
        var shown = RosterViews.TemplateOf(template);
        Assert.Equal("06:00", shown.StartTime);
        Assert.Equal("14:30", shown.EndTime);
        Assert.Equal("Early", shown.Name["en"]);
        Assert.Throws<ArgumentNullException>(() => RosterViews.PeriodOf(null!));
        Assert.Throws<ArgumentNullException>(() => RosterViews.TemplateOf(null!));
    }

    /// <summary>A stored shift is planned in the hands of an employee with the flags of its template.</summary>
    [Fact]
    public void PlannedShifts_UseTheTemplate_OrItsDefaults()
    {
        var shift = new RosterShiftAssignment { StartAt = new DateTime(2098, 3, 3, 5, 0, 0, DateTimeKind.Utc), EndAt = new DateTime(2098, 3, 3, 13, 0, 0, DateTimeKind.Utc) };
        var employee = Guid.NewGuid();
        var withTemplate = RosterPlannedShifts.Of(shift, employee, new RosterShiftTemplate { BreakMinutes = 30, IsOnCall = true, NightSurchargeApplicable = false });
        var without = RosterPlannedShifts.Of(shift, employee, template: null);

        Assert.Equal(450, withTemplate.WorkedMinutes);
        Assert.True(withTemplate.IsOnCall);
        Assert.False(withTemplate.NightSurchargeApplicable);
        Assert.Equal(480, without.WorkedMinutes);
        Assert.True(without.NightSurchargeApplicable);
        Assert.Equal(employee, without.EmployeeId);
        Assert.Throws<ArgumentNullException>(() => RosterPlannedShifts.Of(null!, employee, null));
    }

    /// <summary>A generation needs a period type, a start and a pattern or a period to copy; every value is checked.</summary>
    [Fact]
    public void GenerateValidator_ChecksEveryField()
    {
        var validator = new GenerateRosterCommandValidator();
        Assert.Equal(["period_type", "start_date", "pattern"], [.. validator.Validate(new GenerateRosterCommand()).Errors.Select(e => e.PropertyName)]);

        var copy = validator.Validate(new GenerateRosterCommand { PeriodType = "weekly", StartDate = Monday, SourcePeriodId = Guid.NewGuid() });
        Assert.True(copy.IsValid);

        var withPattern = validator.Validate(new GenerateRosterCommand { PeriodType = "weekly", StartDate = Monday, Pattern = "5x2" });
        Assert.Equal(["employee_ids", "shift_template_ids"], [.. withPattern.Errors.Select(e => e.PropertyName)]);
        Assert.Contains("required when pattern", withPattern.Errors[0].ErrorMessage, StringComparison.Ordinal);

        var empty = validator.Validate(new GenerateRosterCommand { PeriodType = "weekly", StartDate = Monday, Pattern = "5x2", EmployeeIds = [], ShiftTemplateIds = [null] });
        Assert.Equal(["employee_ids", "shift_template_ids.0"], [.. empty.Errors.Select(e => e.PropertyName)]);

        var invalid = validator.Validate(new GenerateRosterCommand
        {
            PeriodType = "yearly",
            StartDate = Monday,
            Jurisdiction = "FR",
            Pattern = "7x7",
            EmployeeIds = [Guid.NewGuid()],
            ShiftTemplateIds = [Guid.NewGuid()],
            OpenSlots = new Dictionary<string, decimal>(StringComparer.Ordinal)
            {
                ["nope"] = 1m,
                [Guid.NewGuid().ToString()] = 1.5m,
                [Guid.NewGuid().ToString("N")] = 0m,
                [Guid.NewGuid().ToString("D")] = 51m,
            },
        });
        var names = invalid.Errors.ConvertAll(e => e.PropertyName);
        Assert.Contains("period_type", names);
        Assert.Contains("jurisdiction", names);
        Assert.Contains("pattern", names);
        Assert.Equal(4, names.Count(n => n.StartsWith("open_slots.", StringComparison.Ordinal)));

        var valid = validator.Validate(new GenerateRosterCommand
        {
            PeriodType = "monthly",
            StartDate = new DateOnly(2098, 4, 1),
            Jurisdiction = "IT",
            Pattern = "6x6",
            EmployeeIds = [Guid.NewGuid()],
            ShiftTemplateIds = [Guid.NewGuid()],
            OpenSlots = new Dictionary<string, decimal>(StringComparer.Ordinal) { [Guid.NewGuid().ToString()] = 50m },
        });
        Assert.True(valid.IsValid);
    }

    /// <summary>A manager decision is approve or reject, and a rejection needs a reason of at most 1000 characters.</summary>
    [Fact]
    public void DecisionValidator_RequiresAReasonToReject()
    {
        var validator = new DecideSwapCommandValidator();
        Assert.Equal("decision", Assert.Single(validator.Validate(new DecideSwapCommand()).Errors).PropertyName);
        Assert.Equal("decision", Assert.Single(validator.Validate(new DecideSwapCommand { Decision = "maybe" }).Errors).PropertyName);
        Assert.Equal("rejection_reason", Assert.Single(validator.Validate(new DecideSwapCommand { Decision = "reject", RejectionReason = " " }).Errors).PropertyName);
        Assert.Equal("rejection_reason", Assert.Single(validator.Validate(new DecideSwapCommand { Decision = "approve", RejectionReason = new string('x', 1001) }).Errors).PropertyName);
        Assert.True(validator.Validate(new DecideSwapCommand { Decision = "approve" }).IsValid);
        Assert.True(validator.Validate(new DecideSwapCommand { Decision = "reject", RejectionReason = "No cover" }).IsValid);
    }

    /// <summary>A template needs a code, a name in four languages, two different times and valid optional fields.</summary>
    [Fact]
    public void TemplateValidator_ChecksEveryField()
    {
        var validator = new SaveShiftTemplateCommandValidator();
        var empty = validator.Validate(new SaveShiftTemplateCommand());
        Assert.Equal(["code", "name", "start_time", "end_time"], [.. empty.Errors.Select(e => e.PropertyName)]);

        var invalid = validator.Validate(new SaveShiftTemplateCommand
        {
            Code = new string('c', 33),
            Name = new Dictionary<string, string?>(StringComparer.Ordinal) { ["it"] = new string('n', 121), ["de"] = " ", ["fr"] = "Matin" },
            StartTime = "6:00",
            EndTime = "25:00",
            BreakMinutes = -1,
            ColorHex = "blue",
        });
        var names = invalid.Errors.ConvertAll(e => e.PropertyName);
        Assert.Equal(["code", "name.it", "name.de", "name.en", "start_time", "end_time", "break_minutes", "color_hex"], names);

        var same = validator.Validate(Valid() with { StartTime = "06:00", EndTime = "06:00" });
        Assert.Equal("end_time", Assert.Single(same.Errors).PropertyName);
        Assert.Equal("break_minutes", Assert.Single(validator.Validate(Valid() with { BreakMinutes = 241 }).Errors).PropertyName);
        Assert.Equal("color_hex", Assert.Single(validator.Validate(Valid() with { ColorHex = "#12345G" }).Errors).PropertyName);
        Assert.True(validator.Validate(Valid()).IsValid);
        Assert.True(validator.Validate(Valid() with { BreakMinutes = 240, ColorHex = "#aBc123", StartTime = "22:00", EndTime = "06:00" }).IsValid);
        Assert.True(SaveShiftTemplateCommandValidator.TryParseTime("06:30", out var time));
        Assert.Equal(new TimeOnly(6, 30), time);
        Assert.False(SaveShiftTemplateCommandValidator.TryParseTime(null, out _));
        Assert.Equal(["it", "de", "fr", "en"], SaveShiftTemplateCommandValidator.Languages);
    }

    /// <summary>The names of a template are written as a JSON object by language.</summary>
    [Fact]
    public void Json_WritesTheNamesOfATemplate()
    {
        var json = RosterJson.WriteNames(new Dictionary<string, string>(StringComparer.Ordinal) { ["it"] = "Mattina", ["en"] = "Early" });
        Assert.Equal("Mattina", RosterJson.ReadNames(json)["it"]);
        Assert.Equal("Early", RosterJson.ReadNames(json)["en"]);
    }

    /// <summary>The swap checker is registered with the other services of shift planning.</summary>
    [Fact]
    public void Registration_AddsTheSwapChecker()
    {
        var services = new ServiceCollection();
        _ = services.AddShiftPlanning();
        Assert.Contains(services, d => d.ServiceType == typeof(RosterSwapChecker) && d.Lifetime == ServiceLifetime.Scoped);
    }

    private static SaveShiftTemplateCommand Valid() => new()
    {
        Code = "EARLY",
        Name = new Dictionary<string, string?>(StringComparer.Ordinal) { ["it"] = "Mattina", ["de"] = "Frueh", ["fr"] = "Matin", ["en"] = "Early" },
        StartTime = "06:00",
        EndTime = "14:00",
    };
}
