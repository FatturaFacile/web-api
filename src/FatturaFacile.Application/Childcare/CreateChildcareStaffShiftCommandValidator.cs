// <copyright file="CreateChildcareStaffShiftCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Childcare;

/// <summary>Validates <see cref="CreateChildcareStaffShiftCommand"/>.</summary>
public sealed class CreateChildcareStaffShiftCommandValidator : AbstractValidator<CreateChildcareStaffShiftCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateChildcareStaffShiftCommandValidator"/> class.</summary>
    public CreateChildcareStaffShiftCommandValidator()
    {
        _ = RuleFor(x => x.UserId).NotNull();
        _ = RuleFor(x => x.Date).NotNull();
        _ = RuleFor(x => x.StartsAt).Must(value => ChildcareClock.TryParseTime(value, out _)).WithMessage("The time must have the format HH:mm.");
        _ = RuleFor(x => x.EndsAt).Must(value => ChildcareClock.TryParseTime(value, out _)).WithMessage("The time must have the format HH:mm.");
        _ = RuleFor(x => x.EndsAt).Must((x, end) => ChildcareTimeRules.EndsAfter(x.StartsAt, end)).WithMessage("The end time must follow the start time.");
        _ = RuleFor(x => x.BreakMinutes).InclusiveBetween(0, 600);
    }
}
