// <copyright file="GetRpHolidaysQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.ResourceCapacity;

/// <summary>Validates <see cref="GetRpHolidaysQuery"/>.</summary>
public sealed class GetRpHolidaysQueryValidator : AbstractValidator<GetRpHolidaysQuery>
{
    /// <summary>Initializes a new instance of the <see cref="GetRpHolidaysQueryValidator"/> class.</summary>
    public GetRpHolidaysQueryValidator()
    {
        this.Check<GetRpHolidaysQuery>((query, failures) =>
        {
            if (!string.IsNullOrEmpty(query.Country) && query.Country.Length != 2)
            {
                ContractRules.Add(failures, "country", "The country field must be 2 characters.");
            }

            if (query.Region?.Length > 10)
            {
                ContractRules.Add(failures, "region", "The region field must not be greater than 10 characters.");
            }

            if (query.Municipality?.Length > 120)
            {
                ContractRules.Add(failures, "municipality", "The municipality field must not be greater than 120 characters.");
            }

            if (!string.IsNullOrEmpty(query.Year)
                && !(int.TryParse(query.Year, NumberStyles.None, CultureInfo.InvariantCulture, out var year) && year is >= 2000 and <= 2100))
            {
                ContractRules.Add(failures, "year", "The year field must be between 2000 and 2100.");
            }
        });
    }
}
