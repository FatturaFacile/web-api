// <copyright file="ApproveTripCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Travel;

/// <summary>Validates <see cref="ApproveTripCommand"/>.</summary>
public sealed class ApproveTripCommandValidator : AbstractValidator<ApproveTripCommand>
{
    /// <summary>Initializes a new instance of the <see cref="ApproveTripCommandValidator"/> class.</summary>
    public ApproveTripCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (command.AdvanceAmount is < 0 or > TravelRules.MaxMoney)
            {
                context.AddFailure("advance_amount", "The advance amount field must be between 0 and 999999999999.");
            }
        });
    }
}
