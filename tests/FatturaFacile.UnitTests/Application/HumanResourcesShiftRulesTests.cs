// <copyright file="HumanResourcesShiftRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.Shifts;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.HumanResources;
using FluentValidation.Results;
using HrEmployeeRecord = FatturaFacile.Domain.HumanResources.Employee;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The rules of the shift planning: patterns, times, periods, field rules, steps and the stored findings.</summary>
public sealed class HumanResourcesShiftRulesTests
{
    /// <summary>A rotation runs through its steps, a weekly pattern takes one step per weekday and leaves its excluded days free.</summary>
    [Fact]
    public void Patterns_TurnSteps_IntoDays()
    {
        var monday = new DateOnly(2027, 3, 1);
        var saturday = new DateOnly(2027, 3, 6);
        var sunday = new DateOnly(2027, 3, 7);

        Assert.Equal(1, ShiftPatternRules.StepIndex(ShiftSequencePatterns.Rotation, monday, 3, 4));
        Assert.Equal(0, ShiftPatternRules.StepIndex(ShiftSequencePatterns.Rotation, monday, 3, 0));
        Assert.Equal(0, ShiftPatternRules.StepIndex(ShiftSequencePatterns.WeeklyWithoutSunday, monday, 7, 100));
        Assert.Equal(5, ShiftPatternRules.StepIndex(ShiftSequencePatterns.WeeklyWithoutSunday, saturday, 7, 0));
        Assert.Null(ShiftPatternRules.StepIndex(ShiftSequencePatterns.WeeklyWithoutSunday, sunday, 7, 0));
        Assert.Equal(1, ShiftPatternRules.StepIndex(ShiftSequencePatterns.WeeklyWithoutSunday, new DateOnly(2027, 3, 2), 2, 0));
        Assert.Equal(4, ShiftPatternRules.StepIndex(ShiftSequencePatterns.WeeklyWithoutWeekend, new DateOnly(2027, 3, 5), 5, 0));
        Assert.Null(ShiftPatternRules.StepIndex(ShiftSequencePatterns.WeeklyWithoutWeekend, saturday, 5, 0));
        Assert.Null(ShiftPatternRules.StepIndex(ShiftSequencePatterns.Manual, monday, 3, 0));
        Assert.Null(ShiftPatternRules.StepIndex(ShiftSequencePatterns.Rotation, monday, 0, 0));
    }

    /// <summary>The instants of a shift follow the local clock; absences have none and a night shift ends the next day.</summary>
    [Fact]
    public void Times_FollowTheLocalClock()
    {
        var early = new ShiftType { Category = ShiftCategories.Working, StartTime = new TimeOnly(6, 0), EndTime = new TimeOnly(14, 0), BreakMinutes = 30 };
        var night = new ShiftType { Category = ShiftCategories.Working, StartTime = new TimeOnly(22, 0), EndTime = new TimeOnly(6, 0), BreakMinutes = 30 };
        var absence = new ShiftType { Category = ShiftCategories.Absence, StartTime = new TimeOnly(8, 0), EndTime = new TimeOnly(17, 0) };
        var onCall = new ShiftType { Category = ShiftCategories.OnCall, StartTime = new TimeOnly(18, 0), EndTime = new TimeOnly(22, 0) };
        var untimed = new ShiftType { Category = ShiftCategories.Working };
        var winter = new DateOnly(2027, 3, 1);

        var day = ShiftTimes.InstantsOn(early, winter);
        Assert.Equal(new DateTime(2027, 3, 1, 5, 0, 0, DateTimeKind.Utc), day?.Start);
        Assert.Equal(450, ShiftTimes.PlannedMinutes(early, day));
        var overnight = ShiftTimes.InstantsOn(night, winter);
        Assert.Equal(new DateTime(2027, 3, 1, 21, 0, 0, DateTimeKind.Utc), overnight?.Start);
        Assert.Equal(new DateTime(2027, 3, 2, 5, 0, 0, DateTimeKind.Utc), overnight?.End);
        Assert.Null(ShiftTimes.InstantsOn(absence, winter));
        Assert.Null(ShiftTimes.InstantsOn(untimed, winter));
        Assert.Equal(0, ShiftTimes.PlannedMinutes(absence, null));
        Assert.Equal(0, ShiftTimes.PlannedMinutes(untimed, null));
        Assert.Equal(0, ShiftTimes.PlannedMinutes(onCall, ShiftTimes.InstantsOn(onCall, winter)));
        Assert.NotNull(ShiftTimes.InstantsOn(onCall, winter));
    }

    /// <summary>A night shift across the spring clock change counts the hours really worked.</summary>
    [Fact]
    public void NightShift_AcrossTheClockChange_CountsRealHours()
    {
        var night = new ShiftType { Category = ShiftCategories.Working, StartTime = new TimeOnly(22, 0), EndTime = new TimeOnly(6, 0), BreakMinutes = 30 };

        var instants = ShiftTimes.InstantsOn(night, new DateOnly(2027, 3, 27));

        Assert.Equal(390, ShiftTimes.PlannedMinutes(night, instants));
        Assert.Equal(0, ShiftTimes.PlannedMinutes(new ShiftType { Category = ShiftCategories.Working, StartTime = new TimeOnly(9, 0), EndTime = new TimeOnly(9, 10), BreakMinutes = 60 }, (new DateTime(2027, 1, 1, 8, 0, 0, DateTimeKind.Utc), new DateTime(2027, 1, 1, 8, 10, 0, DateTimeKind.Utc))));
    }

    /// <summary>A shift takes the values of its type and the department of the employee, and a moved shift goes back to draft.</summary>
    [Fact]
    public void Placer_FillsAShift_FromItsType()
    {
        var department = Guid.NewGuid();
        var employee = new HrEmployeeRecord { DepartmentId = department };
        var type = new ShiftType { Category = ShiftCategories.Working, StartTime = new TimeOnly(6, 0), EndTime = new TimeOnly(14, 0), BreakMinutes = 30 };
        var shift = new Shift { Status = ShiftStatuses.Published, ShiftPublicationId = Guid.NewGuid() };

        var placed = ShiftPlacer.Fill(shift, employee, type, new DateOnly(2027, 3, 1), ShiftSources.Manual, "Cover");

        Assert.Same(shift, placed);
        Assert.Equal(department, placed.DepartmentId);
        Assert.Equal(ShiftStatuses.Draft, placed.Status);
        Assert.Null(placed.ShiftPublicationId);
        Assert.Equal(450, placed.PlannedMinutes);
        Assert.Equal("Cover", placed.Note);
        Assert.Equal(30, placed.BreakMinutes);
        var free = ShiftPlacer.Fill(new Shift(), employee, new ShiftType { Category = ShiftCategories.Absence }, new DateOnly(2027, 3, 1), ShiftSources.Sequence, note: null);
        Assert.Null(free.StartsAt);
        Assert.Null(free.EndsAt);
        Assert.Equal(0, free.PlannedMinutes);
        Assert.Throws<ArgumentNullException>(() => ShiftPlacer.Fill(null!, employee, type, new DateOnly(2027, 3, 1), ShiftSources.Manual, note: null));
    }

    /// <summary>A period needs both days, in order, and at most a year.</summary>
    [Fact]
    public void Period_NeedsBothDays_InOrder_AndAtMostAYear()
    {
        DateOnly? none = null;
        var missing = Run(failures => ShiftPeriodRules.Check(failures, none, none));
        var onlyFrom = Run(failures => ShiftPeriodRules.Check(failures, new DateOnly(2027, 3, 1), null));
        var reversed = Run(failures => ShiftPeriodRules.Check(failures, new DateOnly(2027, 3, 2), new DateOnly(2027, 3, 1)));
        var tooLong = Run(failures => ShiftPeriodRules.Check(failures, new DateOnly(2027, 1, 1), new DateOnly(2028, 6, 1)));
        var year = Run(failures => ShiftPeriodRules.Check(failures, new DateOnly(2027, 1, 1), new DateOnly(2028, 1, 2)));
        Optional<DateOnly?> unsent = default;
        var sentMissing = Run(failures => ShiftPeriodRules.Check(failures, unsent, unsent));
        var sentReversed = Run(failures => ShiftPeriodRules.Check(failures, new Optional<DateOnly?>(new DateOnly(2027, 3, 2)), new Optional<DateOnly?>(new DateOnly(2027, 3, 1))));
        var sentValid = Run(failures => ShiftPeriodRules.Check(failures, new Optional<DateOnly?>(new DateOnly(2027, 3, 1)), new Optional<DateOnly?>(new DateOnly(2027, 3, 2))));

        Assert.Equal(["from", "to"], Fields(missing));
        Assert.Equal(["to"], Fields(onlyFrom));
        Assert.Equal(["to"], Fields(reversed));
        Assert.Equal(["to"], Fields(tooLong));
        Assert.Empty(year);
        Assert.Equal(["from", "to"], Fields(sentMissing));
        Assert.Equal(["to"], Fields(sentReversed));
        Assert.Empty(sentValid);
    }

    /// <summary>Times are written HH:mm, a whole number is bounded and a last day may not precede the first one.</summary>
    [Fact]
    public void FieldRules_FollowTheForms()
    {
        Assert.Equal(new TimeOnly(6, 5), ShiftValidation.ParseClock("06:05"));
        Assert.Null(ShiftValidation.ParseClock("6:05"));
        Assert.Null(ShiftValidation.ParseClock("24:00"));
        Assert.Null(ShiftValidation.ParseClock(null));
        Assert.Empty(Run(failures => ShiftValidation.Clock(failures, "start_time", new Optional<string?>("06:00"), required: true)));
        Assert.Equal(["start_time"], Fields(Run(failures => ShiftValidation.Clock(failures, "start_time", default, required: true))));
        Assert.Equal(["start_time"], Fields(Run(failures => ShiftValidation.Clock(failures, "start_time", new Optional<string?>(null), required: true))));
        Assert.Empty(Run(failures => ShiftValidation.Clock(failures, "start_time", default, required: false)));
        Assert.Equal(["start_time"], Fields(Run(failures => ShiftValidation.Clock(failures, "start_time", new Optional<string?>("late"), required: false))));

        Assert.Empty(Run(failures => ShiftValidation.Whole(failures, "break_minutes", default, 0, 480)));
        Assert.Empty(Run(failures => ShiftValidation.Whole(failures, "break_minutes", new Optional<int?>(480), 0, 480)));
        Assert.Equal(["break_minutes"], Fields(Run(failures => ShiftValidation.Whole(failures, "break_minutes", new Optional<int?>(481), 0, 480))));
        Assert.Equal(["break_minutes"], Fields(Run(failures => ShiftValidation.Whole(failures, "break_minutes", new Optional<int?>(null), 0, 480))));

        var first = new Optional<DateOnly?>(new DateOnly(2027, 3, 2));
        Assert.Empty(Run(failures => ShiftValidation.Span(failures, "end_date", first, "start_date", default)));
        Assert.Empty(Run(failures => ShiftValidation.Span(failures, "end_date", first, "start_date", first)));
        Assert.Equal(["end_date"], Fields(Run(failures => ShiftValidation.Span(failures, "end_date", first, "start_date", new Optional<DateOnly?>(new DateOnly(2027, 3, 1))))));
    }

    /// <summary>The steps of a sequence are stored as JSON and a damaged value reads as no steps.</summary>
    [Fact]
    public void Steps_RoundTrip_AndToleratedDamage()
    {
        var first = Guid.NewGuid();
        var steps = ShiftSteps.Read(ShiftSteps.Write([first, null, first]));

        Assert.Equal([first, null, first], steps);
        Assert.Empty(ShiftSteps.Read(null));
        Assert.Empty(ShiftSteps.Read("  "));
        Assert.Empty(ShiftSteps.Read("{not json"));
        Assert.Empty(ShiftSteps.Read("null"));
    }

    /// <summary>The findings kept on a publication are written in snake case and a damaged value reads as no findings.</summary>
    [Fact]
    public void Violations_RoundTrip_AsSnakeCase()
    {
        var violation = new ShiftViolationDto { EmployeeId = Guid.NewGuid(), EmployeeName = "Ada Rossi", Date = new DateOnly(2027, 3, 3), Message = "Rest too short", IsBlocking = true };

        var json = ShiftViolationJson.Write([violation]);
        var back = Assert.Single(ShiftViolationJson.Read(json));

        Assert.Contains("\"employee_name\":\"Ada Rossi\"", json, StringComparison.Ordinal);
        Assert.Contains("\"is_blocking\":true", json, StringComparison.Ordinal);
        Assert.Equal(violation, back);
        Assert.Empty(ShiftViolationJson.Read(null));
        Assert.Empty(ShiftViolationJson.Read("[broken"));
        Assert.Empty(ShiftViolationJson.Read("null"));
    }

    /// <summary>The views show a type as shared when it has no tenant, with its times as HH:mm.</summary>
    [Fact]
    public void Views_ShowTypes_AndSequences()
    {
        var type = new ShiftType { Code = "EARLY", Name = "Early", Category = ShiftCategories.Working, StartTime = new TimeOnly(6, 0), EndTime = new TimeOnly(14, 30), BreakMinutes = 30 };
        var sequence = new ShiftSequence { Name = "Rotation", Pattern = ShiftSequencePatterns.Rotation, Steps = ShiftSteps.Write([type.Id, null]) };
        var later = new ShiftSequenceAssignment { ShiftSequenceId = sequence.Id, StartDate = new DateOnly(2027, 4, 1) };
        var sooner = new ShiftSequenceAssignment { ShiftSequenceId = sequence.Id, StartDate = new DateOnly(2027, 3, 1), OffsetDays = 1 };

        var shown = ShiftViews.TypeOf(type);
        var view = ShiftViews.SequenceOf(sequence, [later, sooner]);

        Assert.Equal("06:00", shown.StartTime);
        Assert.Equal("14:30", shown.EndTime);
        Assert.True(shown.IsShared);
        Assert.Equal(2, view.Steps.Count);
        Assert.Equal([sooner.StartDate, later.StartDate], [.. view.Assignments.Select(x => x.StartDate)]);
        Assert.Null(ShiftViews.TypeOf(new ShiftType { Category = ShiftCategories.Absence }).StartTime);
        var cell = ShiftViews.Cell(new Shift { StartsAt = new DateTime(2027, 3, 1, 5, 0, 0, DateTimeKind.Utc), EndsAt = new DateTime(2027, 3, 1, 13, 0, 0, DateTimeKind.Utc) }, type);
        Assert.StartsWith("2027-03-01T06:00:00", cell.StartsAt, StringComparison.Ordinal);
        Assert.Equal("EARLY", cell.Code);
        Assert.Null(ShiftViews.Cell(new Shift(), type: null).StartsAt);
    }

    private static List<ValidationFailure> Run(Action<ICollection<ValidationFailure>> check)
    {
        List<ValidationFailure> failures = [];
        check(failures);
        return failures;
    }

    private static string[] Fields(IEnumerable<ValidationFailure> failures) => [.. failures.Select(x => x.PropertyName).Distinct(StringComparer.Ordinal).Order(StringComparer.Ordinal)];
}
