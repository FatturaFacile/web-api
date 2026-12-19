// <copyright file="SaveMileageRateCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Travel;
using FluentValidation;

namespace FatturaFacile.Application.Travel;

/// <summary>Validates <see cref="SaveMileageRateCommand"/>.</summary>
public sealed class SaveMileageRateCommandValidator : AbstractValidator<SaveMileageRateCommand>
{
    private const decimal MaxRate = 999m;
    private const int MaxNotes = 500;

    /// <summary>Initializes a new instance of the <see cref="SaveMileageRateCommandValidator"/> class.</summary>
    public SaveMileageRateCommandValidator()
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

            if (command.VehicleType is null)
            {
                context.AddFailure("vehicle_type", "The vehicle type field is required.");
            }
            else if (!TravelVehicleTypes.All.Contains(command.VehicleType, StringComparer.Ordinal))
            {
                context.AddFailure("vehicle_type", "The selected vehicle type is invalid.");
            }

            if (command.Currency is null)
            {
                context.AddFailure("currency", "The currency field is required.");
            }
            else if (!TravelRules.Currencies.Contains(command.Currency, StringComparer.Ordinal))
            {
                context.AddFailure("currency", "The selected currency is invalid.");
            }

            if (command.RatePerKm is not { } rate)
            {
                context.AddFailure("rate_per_km", "The rate per km field is required.");
            }
            else if (rate is < 0 or > MaxRate)
            {
                context.AddFailure("rate_per_km", "The rate per km field must be between 0 and 999.");
            }

            if (command.Notes is { Length: > MaxNotes })
            {
                context.AddFailure("notes", "The notes field must not be greater than 500 characters.");
            }
        });
    }
}
