// <copyright file="CheckInChildcareChildCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Childcare;

/// <summary>Validates <see cref="CheckInChildcareChildCommand"/>.</summary>
public sealed class CheckInChildcareChildCommandValidator : AbstractValidator<CheckInChildcareChildCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CheckInChildcareChildCommandValidator"/> class.</summary>
    public CheckInChildcareChildCommandValidator()
    {
        _ = RuleFor(x => x.ChildId).NotNull();
        _ = RuleFor(x => x.At).Moment();
        _ = RuleFor(x => x.Temperature).Must(ChildcareMomentRules.IsTemperature).WithMessage("The temperature must be between 34 and 43 with one decimal at most.");
    }
}
