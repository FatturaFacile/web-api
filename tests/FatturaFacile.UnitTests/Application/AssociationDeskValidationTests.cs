// <copyright file="AssociationDeskValidationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Courses;
using FatturaFacile.Application.Associations.Donations;

namespace FatturaFacile.UnitTests.Application;

/// <summary>Unit tests of the course setup and donation commands.</summary>
public sealed class AssociationDeskValidationTests
{
    /// <summary>A weekly time needs its weekday, a dated one its date, and both valid hours.</summary>
    [Fact]
    public void Schedule_NeedsTheDataOfItsPattern()
    {
        var validator = new AddCourseScheduleCommandValidator();

        var weekly = validator.Validate(new AddCourseScheduleCommand(Guid.NewGuid(), "weekday", Weekday: null, OnDate: null, "9:00", "10:00", ResourceId: null));
        var dated = validator.Validate(new AddCourseScheduleCommand(Guid.NewGuid(), "date", Weekday: null, OnDate: null, "09:00", "10:00", ResourceId: null));

        Assert.Equal(["starts_at", "weekday"], weekly.Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
        Assert.Equal(["on_date"], dated.Errors.Select(e => e.PropertyName));
    }

    /// <summary>Cash is not deductible in Italy and gifts in kind are not deductible in Switzerland.</summary>
    /// <param name="jurisdiction">The jurisdiction.</param>
    /// <param name="channel">The channel.</param>
    /// <param name="kind">The kind.</param>
    /// <param name="deductible">The expected outcome.</param>
    [Theory]
    [InlineData("IT", "cash", "money", false)]
    [InlineData("CH", "cash", "money", true)]
    [InlineData("IT", null, "in_kind", true)]
    [InlineData("CH", null, "in_kind", false)]
    public void TaxRule_FollowsTheJurisdiction(string jurisdiction, string? channel, string kind, bool deductible) =>
        Assert.Equal(deductible, DonationTaxRule.Evaluate(jurisdiction, channel, kind).Deductible);
}
