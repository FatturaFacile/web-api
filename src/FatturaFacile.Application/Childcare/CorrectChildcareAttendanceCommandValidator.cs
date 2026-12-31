// <copyright file="CorrectChildcareAttendanceCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Childcare;
using FluentValidation;

namespace FatturaFacile.Application.Childcare;

/// <summary>Validates <see cref="CorrectChildcareAttendanceCommand"/>.</summary>
public sealed class CorrectChildcareAttendanceCommandValidator : AbstractValidator<CorrectChildcareAttendanceCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CorrectChildcareAttendanceCommandValidator"/> class.</summary>
    public CorrectChildcareAttendanceCommandValidator()
    {
        _ = RuleFor(x => x.Reason).NotEmpty().MinimumLength(5).MaximumLength(500);
        _ = RuleFor(x => x.Status)
            .Must(status => !status.HasValue || string.Equals(status.Value, ChildcareAttendanceStatuses.Present, StringComparison.Ordinal) || string.Equals(status.Value, ChildcareAttendanceStatuses.Absent, StringComparison.Ordinal))
            .WithMessage("The selected status is invalid.");
        _ = RuleFor(x => x.AbsenceReason)
            .Must(reason => !reason.HasValue || reason.Value is null || ChildcareVocabulary.AbsenceReasons.Contains(reason.Value, StringComparer.Ordinal))
            .WithMessage("The selected absence reason is invalid.");
        _ = RuleFor(x => x.Temperature)
            .Must(temperature => !temperature.HasValue || ChildcareMomentRules.IsTemperature(temperature.Value))
            .WithMessage("The temperature must be between 34 and 43 with one decimal at most.");
    }
}
