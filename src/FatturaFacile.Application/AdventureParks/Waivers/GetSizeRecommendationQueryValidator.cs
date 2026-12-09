// <copyright file="GetSizeRecommendationQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.AdventureParks.Waivers;

/// <summary>
/// Validates the measures of a size recommendation (Laravel "SizeRecommendationRequest").
/// </summary>
public sealed class GetSizeRecommendationQueryValidator : AbstractValidator<GetSizeRecommendationQuery>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="GetSizeRecommendationQueryValidator"/> class.
    /// </summary>
    public GetSizeRecommendationQueryValidator()
    {
        _ = RuleFor(q => q).Custom((query, context) =>
        {
            Measure(context, query.HeightCm, "height_cm", 40m, 250m);
            Measure(context, query.WeightKg, "weight_kg", 5m, 300m);
        });
    }

    private static void Measure(ValidationContext<GetSizeRecommendationQuery> context, string? text, string name, decimal min, decimal max)
    {
        var label = name.Replace('_', ' ');
        if (string.IsNullOrWhiteSpace(text))
        {
            context.AddFailure(name, $"The {label} field is required.");
        }
        else if (!decimal.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var value))
        {
            context.AddFailure(name, $"The {label} field must be a number.");
        }
        else if (value < min || value > max)
        {
            context.AddFailure(name, $"The {label} field must be between {min.ToString(CultureInfo.InvariantCulture)} and {max.ToString(CultureInfo.InvariantCulture)}.");
        }
    }
}
