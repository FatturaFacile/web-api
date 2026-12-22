// <copyright file="RecordInstructorAttendanceCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Associations;
using FluentValidation;

namespace FatturaFacile.Application.Associations.MemberArea;

/// <summary>
/// Validates <see cref="RecordInstructorAttendanceCommand"/>.
/// </summary>
public sealed class RecordInstructorAttendanceCommandValidator : AbstractValidator<RecordInstructorAttendanceCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RecordInstructorAttendanceCommandValidator"/> class.
    /// </summary>
    public RecordInstructorAttendanceCommandValidator()
    {
        _ = RuleFor(x => x.Entries)
            .NotEmpty()
            .Must(entries => entries.Count <= 500)
            .WithMessage("At most 500 attendance entries can be recorded at once.")
            .Must(entries => entries.Select(e => e.MemberId).ToHashSet().Count == entries.Count)
            .WithMessage("Duplicate member_id entries are not allowed.");

        _ = RuleForEach(x => x.Entries).ChildRules(entry =>
        {
            _ = entry.RuleFor(e => e.MemberId).NotEmpty();
            _ = entry.RuleFor(e => e.Status)
                .Must(s => string.Equals(s, AssociationAttendance.PresentStatus, StringComparison.Ordinal)
                    || string.Equals(s, AssociationAttendance.AbsentStatus, StringComparison.Ordinal))
                .WithMessage("Status must be 'present' or 'absent'.");
        });
    }
}
