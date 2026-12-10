// <copyright file="CreateShiftCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Mobile;
using FluentValidation;

namespace FatturaFacile.Application.Mobile.Workforce;

/// <summary>
/// Validates <see cref="CreateShiftCommand"/>.
/// </summary>
public sealed class CreateShiftCommandValidator : AbstractValidator<CreateShiftCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateShiftCommandValidator"/> class.</summary>
    public CreateShiftCommandValidator()
    {
        _ = RuleFor(c => c.UserId)
            .NotNull()
            .WithMessage("The user id field is required.")
            .OverridePropertyName("user_id");
        _ = RuleFor(c => c.StartsAt)
            .NotNull()
            .WithMessage("The starts at field is required.")
            .OverridePropertyName("starts_at");
        _ = RuleFor(c => c.EndsAt)
            .NotNull()
            .WithMessage("The ends at field is required.")
            .OverridePropertyName("ends_at");
        _ = RuleFor(c => c.EndsAt)
            .GreaterThan(c => c.StartsAt)
            .WithMessage("The ends at field must be a date after starts at.")
            .When(c => c.StartsAt is not null && c.EndsAt is not null)
            .OverridePropertyName("ends_at");
        _ = RuleFor(c => c.ShiftType)
            .Must(value => ShiftTypes.All.Contains(value, StringComparer.Ordinal))
            .WithMessage("The selected shift type is invalid.")
            .When(c => c.ShiftType is not null)
            .OverridePropertyName("shift_type");
        _ = RuleFor(c => c.Notes)
            .MaximumLength(EmployeeShift.NotesMaxLength)
            .WithMessage("The notes field must not be greater than 500 characters.");
    }
}
