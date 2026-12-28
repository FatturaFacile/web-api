// <copyright file="AssociationCourseValidationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Associations.Courses;

namespace FatturaFacile.UnitTests.Application;

/// <summary>Unit tests of the course commands.</summary>
public sealed class AssociationCourseValidationTests
{
    private static readonly DateOnly Start = new(2031, 1, 1);

    /// <summary>A field knows whether it was sent, also when it was sent as null.</summary>
    [Fact]
    public void Fields_RememberWhatWasSent()
    {
        var fields = new CourseFields { Description = null };

        Assert.True(fields.Has(nameof(CourseFields.Description)));
        Assert.False(fields.Has(nameof(CourseFields.Code)));
    }

    /// <summary>A complete course is accepted.</summary>
    [Fact]
    public void Course_WithTitleAndStart_IsValid()
    {
        var result = new SaveCourseCommandValidator().Validate(new SaveCourseCommand(Id: null, new CourseFields { Title = "Judo", StartsOn = Start }));

        Assert.True(result.IsValid);
    }

    /// <summary>Unknown values and a null switch are refused.</summary>
    [Fact]
    public void Course_WithBadValues_IsRefused()
    {
        var fields = new CourseFields { Title = "Judo", StartsOn = Start, Kind = "party", Status = null, Capacity = 0, RequiredCertificate = "none" };

        var result = new SaveCourseCommandValidator().Validate(new SaveCourseCommand(Id: null, fields));

        Assert.Equal(["capacity", "kind", "required_certificate", "status"], result.Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
    }

    /// <summary>A booking period is at most one year and never backwards.</summary>
    /// <param name="days">The length of the period.</param>
    /// <param name="valid">Whether it is accepted.</param>
    [Theory]
    [InlineData(0, true)]
    [InlineData(-1, false)]
    [InlineData(400, false)]
    public void BookingPeriod_IsBounded(int days, bool valid)
    {
        var result = new BookCourseLessonsCommandValidator().Validate(new BookCourseLessonsCommand(Guid.NewGuid(), Start, Start.AddDays(days)));

        Assert.Equal(valid, result.IsValid);
    }
}
