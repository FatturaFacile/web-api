// <copyright file="SaveFrontierNightsCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Checks <see cref="SaveFrontierNightsCommand"/>.</summary>
public sealed class SaveFrontierNightsCommandValidator : AbstractValidator<SaveFrontierNightsCommand>
{
    /// <summary>Initializes a new instance of the <see cref="SaveFrontierNightsCommandValidator"/> class.</summary>
    public SaveFrontierNightsCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (command.Year.Value is not { } year)
            {
                context.AddFailure("year", "The year field is required.");
            }
            else if (year is < SaveFrontierNightsCommand.MinimumYear or > SaveFrontierNightsCommand.MaximumYear)
            {
                context.AddFailure("year", string.Create(CultureInfo.InvariantCulture, $"The year field must be between {SaveFrontierNightsCommand.MinimumYear} and {SaveFrontierNightsCommand.MaximumYear}."));
            }

            if (command.NightsAway.Value is not { } nights)
            {
                context.AddFailure("nights_away", "The nights away field is required.");
            }
            else if (nights is < 0 or > SaveFrontierNightsCommand.MaximumNights)
            {
                context.AddFailure("nights_away", string.Create(CultureInfo.InvariantCulture, $"The nights away field must be between 0 and {SaveFrontierNightsCommand.MaximumNights}."));
            }
        });
    }
}
