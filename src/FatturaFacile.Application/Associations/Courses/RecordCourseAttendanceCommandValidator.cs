// <copyright file="RecordCourseAttendanceCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FluentValidation;

namespace FatturaFacile.Application.Associations.Courses;

/// <summary>Validates <see cref="RecordCourseAttendanceCommand"/>.</summary>
public sealed class RecordCourseAttendanceCommandValidator : AbstractValidator<RecordCourseAttendanceCommand>
{
    /// <summary>Initializes a new instance of the <see cref="RecordCourseAttendanceCommandValidator"/> class.</summary>
    public RecordCourseAttendanceCommandValidator()
    {
        _ = RuleFor(x => x.Date).NotNull().OverridePropertyName("date");
        _ = RuleFor(x => x.Entries)
            .NotEmpty()
            .Must(entries => entries is null || entries.Count <= 500)
            .WithMessage("At most 500 attendance entries can be recorded at once.")
            .Must(entries => entries is null || entries.Select(e => e.MemberId).ToHashSet().Count == entries.Count)
            .WithMessage("Duplicate member_id entries are not allowed.")
            .OverridePropertyName("entries");
        _ = RuleForEach(x => x.Entries).ChildRules(entry =>
        {
            _ = entry.RuleFor(e => e.MemberId).NotEmpty().OverridePropertyName("member_id");
            _ = entry.RuleFor(e => e.Status)
                .Must(s => string.Equals(s, AssociationAttendance.PresentStatus, StringComparison.Ordinal)
                    || string.Equals(s, AssociationAttendance.AbsentStatus, StringComparison.Ordinal))
                .WithMessage("Status must be 'present' or 'absent'.")
                .OverridePropertyName("status");
        }).OverridePropertyName("entries");
    }
}
