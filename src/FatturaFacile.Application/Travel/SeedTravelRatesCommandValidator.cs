// <copyright file="SeedTravelRatesCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.Travel;

/// <summary>Validates <see cref="SeedTravelRatesCommand"/>.</summary>
public sealed class SeedTravelRatesCommandValidator : AbstractValidator<SeedTravelRatesCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SeedTravelRatesCommandValidator"/> class.</summary>
    public SeedTravelRatesCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (command.Jurisdiction is null)
            {
                context.AddFailure("jurisdiction", "The jurisdiction field is required.");
            }
            else if (!TravelRules.IsJurisdiction(command.Jurisdiction))
            {
                context.AddFailure("jurisdiction", "The selected jurisdiction is invalid.");
            }

            if (command.Year is not { } year)
            {
                context.AddFailure("year", "The year field is required.");
            }
            else if (year is < TravelRules.MinYear or > TravelRules.MaxYear)
            {
                context.AddFailure("year", "The year field must be between 2000 and 2100.");
            }
        });
    }
}
