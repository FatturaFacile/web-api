// <copyright file="ListAciRatesQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FluentValidation;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Validates <see cref="ListAciRatesQuery"/>.</summary>
public sealed class ListAciRatesQueryValidator : AbstractValidator<ListAciRatesQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ListAciRatesQueryValidator"/> class.</summary>
    public ListAciRatesQueryValidator()
    {
        _ = RuleFor(c => c).Custom((query, context) =>
        {
            Length(query.Source, 20, "source", context);
            Length(query.VehicleCode, 40, "vehicle_code", context);
            Length(query.Fuel, 20, "fuel", context);
            Length(query.VehicleClass, 40, "vehicle_class", context);
            Length(query.Search, 100, "q", context);
        });
    }

    private static void Length(string? value, int maxLength, string field, FluentValidation.ValidationContext<ListAciRatesQuery> context)
    {
        if (value is not null && value.Length > maxLength)
        {
            context.AddFailure(field, $"The {field.Replace('_', ' ')} field must not be greater than {maxLength.ToString(System.Globalization.CultureInfo.InvariantCulture)} characters.");
        }
    }
}
