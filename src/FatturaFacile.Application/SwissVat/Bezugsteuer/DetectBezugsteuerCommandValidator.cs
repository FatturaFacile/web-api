// <copyright file="DetectBezugsteuerCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.SwissVat.Bezugsteuer;

/// <summary>
/// Validates <see cref="DetectBezugsteuerCommand"/> with the rules of Laravel "DetectBezugsteuerRequest": both days are required
/// and the period cannot end before it starts.
/// </summary>
public sealed class DetectBezugsteuerCommandValidator : AbstractValidator<DetectBezugsteuerCommand>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DetectBezugsteuerCommandValidator"/> class.
    /// </summary>
    public DetectBezugsteuerCommandValidator()
    {
        _ = RuleFor(c => c.PeriodFrom)
            .NotNull()
            .WithMessage("The period from field is required.")
            .OverridePropertyName("period_from");
        _ = RuleFor(c => c.PeriodTo)
            .Cascade(CascadeMode.Stop)
            .NotNull()
            .WithMessage("The period to field is required.")
            .Must((command, to) => command.PeriodFrom is null || to >= command.PeriodFrom)
            .WithMessage("The period to field must be a date after or equal to period from.")
            .OverridePropertyName("period_to");
    }
}
