// <copyright file="ChildcareDailyRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Childcare;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.Childcare;

namespace FatturaFacile.UnitTests.Childcare;

/// <summary>Days, times and validation of the childcare daily records.</summary>
public sealed class ChildcareDailyRulesTests
{
    /// <summary>Enrolment includes both ends of the period.</summary>
    [Fact]
    public void IsEnrolledOn_IncludesBothEnds()
    {
        var child = new ChildcareChild { EnrolledOn = new DateOnly(2026, 1, 1), LeftOn = new DateOnly(2026, 6, 30) };

        Assert.True(ChildcareDayReader.IsEnrolledOn(child, new DateOnly(2026, 1, 1)));
        Assert.True(ChildcareDayReader.IsEnrolledOn(child, new DateOnly(2026, 6, 30)));
        Assert.False(ChildcareDayReader.IsEnrolledOn(child, new DateOnly(2025, 12, 31)));
        Assert.False(ChildcareDayReader.IsEnrolledOn(child, new DateOnly(2026, 7, 1)));
    }

    /// <summary>The latest plan covering the day gives the meals of its weekday.</summary>
    [Fact]
    public void PlannedMeals_UsesTheLatestPlanOfTheWeekday()
    {
        ChildcareWeeklyPlan[] plans =
        [
            new() { ValidFrom = new DateOnly(2026, 1, 1), DaysJson = """{"mon":{"from":"08:00","to":"12:00","meals":["breakfast"]}}""" },
            new() { ValidFrom = new DateOnly(2026, 3, 1), DaysJson = """{"mon":{"from":"08:00","to":"17:00","meals":["lunch"]},"sun":{"from":"08:00","to":"09:00"}}""" },
        ];

        Assert.Equal(["breakfast"], ChildcareDayReader.PlannedMeals(plans, new DateOnly(2026, 2, 2)));
        Assert.Equal(["lunch"], ChildcareDayReader.PlannedMeals(plans, new DateOnly(2026, 3, 2)));
        Assert.Empty(ChildcareDayReader.PlannedMeals(plans, new DateOnly(2026, 3, 3)));
        Assert.Empty(ChildcareDayReader.PlannedMeals(plans, new DateOnly(2026, 3, 8)));
        Assert.Empty(ChildcareDayReader.PlannedMeals(plans, new DateOnly(2025, 3, 3)));
    }

    /// <summary>Temperatures are limited to one decimal between 34 and 43.</summary>
    /// <param name="value">The temperature.</param>
    /// <param name="valid">Whether it is accepted.</param>
    [Theory]
    [InlineData("34", true)]
    [InlineData("43", true)]
    [InlineData("36.6", true)]
    [InlineData("33.9", false)]
    [InlineData("43.1", false)]
    [InlineData("36.65", false)]
    public void IsTemperature_ChecksRangeAndScale(string value, bool valid) =>
        Assert.Equal(valid, ChildcareMomentRules.IsTemperature(decimal.Parse(value, System.Globalization.CultureInfo.InvariantCulture)));

    /// <summary>A moment without offset is UTC.</summary>
    [Fact]
    public void TryParseMoment_AssumesUtc()
    {
        Assert.True(ChildcareClock.TryParseMoment("2026-03-02T08:00:00", out var moment));
        Assert.Equal(TimeSpan.Zero, moment.Offset);
        Assert.False(ChildcareClock.TryParseMoment("today", out _));
    }

    /// <summary>The requests of a day refuse missing and malformed values.</summary>
    [Fact]
    public void Validators_RefuseInvalidRequests()
    {
        var checkIn = new CheckInChildcareChildCommandValidator().Validate(new CheckInChildcareChildCommand(null, "soon", 50m));
        var absence = new MarkChildcareAbsenceCommandValidator().Validate(new MarkChildcareAbsenceCommand(Guid.NewGuid(), new DateOnly(2026, 3, 2), "bored"));
        var shift = new CreateChildcareStaffShiftCommandValidator().Validate(new CreateChildcareStaffShiftCommand(Guid.NewGuid(), null, new DateOnly(2026, 3, 2), "10:00", "09:00", 700));
        var activity = new CreateChildcareActivityCommandValidator().Validate(new CreateChildcareActivityCommand(string.Empty, 8, "x", "y", -1, -1m, 101m));
        var correction = new CorrectChildcareAttendanceCommandValidator().Validate(new CorrectChildcareAttendanceCommand(
            Guid.NewGuid(), "no", new Optional<string?>("late"), default, default, default, default));
        var register = new GetChildcareRegisterQueryValidator().Validate(new GetChildcareRegisterQuery("2026-3", null));

        Assert.Equal(3, checkIn.Errors.Count);
        _ = Assert.Single(absence.Errors);
        Assert.Equal(2, shift.Errors.Count);
        Assert.False(activity.IsValid);
        Assert.Equal(2, correction.Errors.Count);
        _ = Assert.Single(register.Errors);
    }
}
