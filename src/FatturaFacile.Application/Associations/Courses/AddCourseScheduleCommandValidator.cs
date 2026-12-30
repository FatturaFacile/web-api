// <copyright file="AddCourseScheduleCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.Associations;
using FluentValidation;

namespace FatturaFacile.Application.Associations.Courses;

/// <summary>Validates <see cref="AddCourseScheduleCommand"/>.</summary>
public sealed class AddCourseScheduleCommandValidator : AbstractValidator<AddCourseScheduleCommand>
{
    private static readonly string[] Patterns = [AssociationCourseSchedule.DailyPattern, AssociationCourseSchedule.WeekdayPattern, AssociationCourseSchedule.DatePattern];

    /// <summary>Initializes a new instance of the <see cref="AddCourseScheduleCommandValidator"/> class.</summary>
    public AddCourseScheduleCommandValidator()
    {
        _ = RuleFor(x => x.Pattern).NotNull().Must(v => v is null || Patterns.Contains(v, StringComparer.Ordinal)).WithMessage("The selected pattern is not valid.").OverridePropertyName("pattern");
        _ = RuleFor(x => x.Weekday).NotNull().When(x => string.Equals(x.Pattern, AssociationCourseSchedule.WeekdayPattern, StringComparison.Ordinal)).OverridePropertyName("weekday");
        _ = RuleFor(x => x.Weekday).InclusiveBetween(1, 7).OverridePropertyName("weekday");
        _ = RuleFor(x => x.OnDate).NotNull().When(x => string.Equals(x.Pattern, AssociationCourseSchedule.DatePattern, StringComparison.Ordinal)).OverridePropertyName("on_date");
        _ = RuleFor(x => x.StartsAt).NotNull().Must(v => v is null || Parse(v) is not null).WithMessage("The start time must be in the format HH:mm.").OverridePropertyName("starts_at");
        _ = RuleFor(x => x.EndsAt).NotNull().Must(v => v is null || Parse(v) is not null).WithMessage("The end time must be in the format HH:mm.").OverridePropertyName("ends_at");
        _ = RuleFor(x => x.EndsAt)
            .Must((x, v) => Parse(v) > Parse(x.StartsAt))
            .When(x => Parse(x.StartsAt) is not null && Parse(x.EndsAt) is not null)
            .WithMessage("The end time must be after the start time.")
            .OverridePropertyName("ends_at");
    }

    /// <summary>Reads a time written as HH:mm.</summary>
    /// <param name="value">The text.</param>
    /// <returns>The time, or null when the text is not one.</returns>
    public static TimeOnly? Parse(string? value) =>
        TimeOnly.TryParseExact(value, "HH:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var time) ? time : null;
}
