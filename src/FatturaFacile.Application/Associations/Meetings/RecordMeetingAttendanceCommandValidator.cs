// <copyright file="RecordMeetingAttendanceCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Associations.Meetings;

/// <summary>Validates <see cref="RecordMeetingAttendanceCommand"/>.</summary>
public sealed class RecordMeetingAttendanceCommandValidator : AbstractValidator<RecordMeetingAttendanceCommand>
{
    private const int MaximumEntries = 5000;

    private static readonly string[] States = ["invited", "present", "online", "absent"];

    /// <summary>Initializes a new instance of the <see cref="RecordMeetingAttendanceCommandValidator"/> class.</summary>
    public RecordMeetingAttendanceCommandValidator()
    {
        _ = RuleFor(x => x.Entries)
            .Must(entries => entries is { Count: > 0 and <= MaximumEntries })
            .WithMessage("Between 1 and 5000 entries are required.")
            .OverridePropertyName("entries");
        _ = RuleFor(x => x.Entries)
            .Must(entries => entries!.All(e => States.Contains(e?.Attendance, StringComparer.Ordinal)))
            .WithMessage("The attendance is not valid.")
            .When(x => x.Entries is not null)
            .OverridePropertyName("entries");
    }
}
