// <copyright file="QuoteMileageQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Domain.ExpenseManagement;
using FluentValidation;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Validates <see cref="QuoteMileageQuery"/>.</summary>
public sealed class QuoteMileageQueryValidator : AbstractValidator<QuoteMileageQuery>
{
    private const int MaxAddress = 300;
    private const int MaxWaypoints = 20;
    private const decimal MaxDistance = 100_000m;

    /// <summary>Initializes a new instance of the <see cref="QuoteMileageQueryValidator"/> class.</summary>
    public QuoteMileageQueryValidator()
    {
        _ = RuleFor(c => c).Custom((query, context) =>
        {
            Text(query.OriginAddress, MaxAddress, "origin_address", context);
            Text(query.DestinationAddress, MaxAddress, "destination_address", context);
            if (query.WaypointAddresses is { } waypoints)
            {
                if (waypoints.Count > MaxWaypoints)
                {
                    context.AddFailure("waypoint_addresses", "The waypoint addresses field must not have more than 20 items.");
                }

                for (var index = 0; index < waypoints.Count; index++)
                {
                    Text(waypoints[index], MaxAddress, $"waypoint_addresses.{index.ToString(CultureInfo.InvariantCulture)}", context);
                }
            }

            if (query.DistanceKm is null)
            {
                context.AddFailure("distance_km", "The distance km field is required.");
            }
            else if (query.DistanceKm <= 0m)
            {
                context.AddFailure("distance_km", "The distance km field must be greater than 0.");
            }
            else if (query.DistanceKm > MaxDistance)
            {
                context.AddFailure("distance_km", "The distance km field must not be greater than 100000.");
            }

            if (string.IsNullOrWhiteSpace(query.VehicleClassCode))
            {
                context.AddFailure("vehicle_class_code", "The vehicle class code field is required.");
            }
            else
            {
                Text(query.VehicleClassCode, 40, "vehicle_class_code", context);
            }

            Text(query.VehicleMakeModel, 160, "vehicle_make_model", context);
            Text(query.Description, 500, "description", context);
            if (query.CalculationSource is { } source && !ExpenseCalculationSources.All.Contains(source, StringComparer.Ordinal))
            {
                context.AddFailure("calculation_source", "The selected calculation source is invalid.");
            }

            if (query.AnnualKmBracket is < 1000 or > 100000)
            {
                context.AddFailure("annual_km_bracket", "The annual km bracket field must be between 1000 and 100000.");
            }
        });
    }

    private static void Text(string? value, int max, string field, FluentValidation.ValidationContext<QuoteMileageQuery> context)
    {
        if (value is not null && value.Length > max)
        {
            context.AddFailure(field, $"The {field.Replace('_', ' ')} field must not be greater than {max.ToString(CultureInfo.InvariantCulture)} characters.");
        }
    }
}
