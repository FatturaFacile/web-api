// <copyright file="GetHolidayCatalogQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.LeaveManagement;
using FluentValidation;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>Validates <see cref="GetHolidayCatalogQuery"/>.</summary>
public sealed class GetHolidayCatalogQueryValidator : AbstractValidator<GetHolidayCatalogQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetHolidayCatalogQueryValidator"/> class.</summary>
    public GetHolidayCatalogQueryValidator()
    {
        _ = RuleFor(q => q).Custom((query, context) =>
        {
            LmFieldRules.Range(context, "year", query.Year, 2000m, 2100m, required: false);
            if (!string.IsNullOrEmpty(query.Country) && !LmCountries.All.Contains(query.Country.ToUpperInvariant(), StringComparer.Ordinal))
            {
                context.AddFailure("country", "The selected country is invalid.");
            }
        });
    }
}
