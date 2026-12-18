// <copyright file="ListTimeHolidaysQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Application.TimeTracking;
using FluentValidation;

namespace FatturaFacile.Application.HumanResources.WorkingTime;

/// <summary>Validates <see cref="ListTimeHolidaysQuery"/>.</summary>
public sealed class ListTimeHolidaysQueryValidator : AbstractValidator<ListTimeHolidaysQuery>
{
    private const int FirstYear = 1900;

    private const int LastYear = 2200;

    /// <summary>Initializes a new instance of the <see cref="ListTimeHolidaysQueryValidator"/> class.</summary>
    public ListTimeHolidaysQueryValidator()
    {
        this.Check<ListTimeHolidaysQuery>((query, failures) =>
        {
            if (query.Canton is { } canton && !SwissHolidayCalendar.Cantons.Contains(canton.ToUpperInvariant(), StringComparer.Ordinal))
            {
                ContractRules.Add(failures, "canton", "The selected canton is invalid.");
            }

            if (query.Year is { } year && year is < FirstYear or > LastYear)
            {
                ContractRules.Add(failures, "year", $"The year field must be between {FirstYear} and {LastYear}.");
            }
        });
    }
}
