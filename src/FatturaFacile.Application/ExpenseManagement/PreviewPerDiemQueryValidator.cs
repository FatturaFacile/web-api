// <copyright file="PreviewPerDiemQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.ExpenseManagement;
using FluentValidation;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Validates <see cref="PreviewPerDiemQuery"/>.</summary>
public sealed class PreviewPerDiemQueryValidator : AbstractValidator<PreviewPerDiemQuery>
{
    private const decimal MaxRate = 100_000m;

    /// <summary>Initializes a new instance of the <see cref="PreviewPerDiemQueryValidator"/> class.</summary>
    public PreviewPerDiemQueryValidator()
    {
        _ = RuleFor(c => c).Custom((query, context) =>
        {
            if (string.IsNullOrWhiteSpace(query.CountryCode))
            {
                context.AddFailure("country_code", "The country code field is required.");
            }
            else if (query.CountryCode.Trim().Length != 2)
            {
                context.AddFailure("country_code", "The country code field must be 2 characters.");
            }

            if (string.IsNullOrEmpty(query.DestinationType))
            {
                context.AddFailure("destination_type", "The destination type field is required.");
            }
            else if (!ExpenseDestinationTypes.All.Contains(query.DestinationType, StringComparer.Ordinal))
            {
                context.AddFailure("destination_type", "The selected destination type is invalid.");
            }

            if (string.IsNullOrEmpty(query.AllowanceMethod))
            {
                context.AddFailure("allowance_method", "The allowance method field is required.");
            }
            else if (!ExpenseAllowanceMethods.All.Contains(query.AllowanceMethod, StringComparer.Ordinal))
            {
                context.AddFailure("allowance_method", "The selected allowance method is invalid.");
            }

            if (query.TripStartAt is null)
            {
                context.AddFailure("trip_start_at", "The trip start at field is required.");
            }

            if (query.TripEndAt is null)
            {
                context.AddFailure("trip_end_at", "The trip end at field is required.");
            }
            else if (query.TripStartAt is { } start && query.TripEndAt <= start)
            {
                context.AddFailure("trip_end_at", "The trip end at field must be a date after trip start at.");
            }

            if (query.AllowanceRatePerDay is < 0m or > MaxRate)
            {
                context.AddFailure("allowance_rate_per_day", "The allowance rate per day field must be between 0 and 100000.");
            }
        });
    }
}
