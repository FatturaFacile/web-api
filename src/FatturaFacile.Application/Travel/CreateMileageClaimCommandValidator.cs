// <copyright file="CreateMileageClaimCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Travel;
using FluentValidation;

namespace FatturaFacile.Application.Travel;

/// <summary>Validates <see cref="CreateMileageClaimCommand"/>.</summary>
public sealed class CreateMileageClaimCommandValidator : AbstractValidator<CreateMileageClaimCommand>
{
    private const int MaxLocation = 150;
    private const int MaxNotes = 500;
    private const decimal MaxDistance = 99_999m;

    /// <summary>Initializes a new instance of the <see cref="CreateMileageClaimCommandValidator"/> class.</summary>
    public CreateMileageClaimCommandValidator()
    {
        _ = RuleFor(c => c).Custom((command, context) =>
        {
            if (command.TravelDate is null)
            {
                context.AddFailure("travel_date", "The travel date field is required.");
            }

            Location(command.FromLocation, "from_location", "from location", context);
            Location(command.ToLocation, "to_location", "to location", context);
            if (string.IsNullOrWhiteSpace(command.VehicleType))
            {
                context.AddFailure("vehicle_type", "The vehicle type field is required.");
            }
            else if (!TravelVehicleTypes.All.Contains(command.VehicleType, StringComparer.Ordinal))
            {
                context.AddFailure("vehicle_type", "The selected vehicle type is invalid.");
            }

            if (command.DistanceKm is null)
            {
                context.AddFailure("distance_km", "The distance km field is required.");
            }
            else if (command.DistanceKm <= 0)
            {
                context.AddFailure("distance_km", "The distance km field must be greater than 0.");
            }
            else if (command.DistanceKm > MaxDistance)
            {
                context.AddFailure("distance_km", "The distance km field must not be greater than 99999.");
            }

            if (command.Notes is { Length: > MaxNotes })
            {
                context.AddFailure("notes", "The notes field must not be greater than 500 characters.");
            }
        });
    }

    private static void Location(string? value, string field, string label, FluentValidation.ValidationContext<CreateMileageClaimCommand> context)
    {
        if (string.IsNullOrWhiteSpace(value))
        {
            context.AddFailure(field, $"The {label} field is required.");
        }
        else if (value.Length > MaxLocation)
        {
            context.AddFailure(field, $"The {label} field must not be greater than 150 characters.");
        }
    }
}
