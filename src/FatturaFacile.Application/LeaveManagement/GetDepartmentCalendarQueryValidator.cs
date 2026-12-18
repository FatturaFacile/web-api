// <copyright file="GetDepartmentCalendarQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.LeaveManagement;
using FluentValidation;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>Validates <see cref="GetDepartmentCalendarQuery"/>.</summary>
public sealed class GetDepartmentCalendarQueryValidator : AbstractValidator<GetDepartmentCalendarQuery>
{
    /// <summary>The longest period the calendar covers, in days.</summary>
    public const int MaxPeriodDays = 366;

    /// <summary>Initializes a new instance of the <see cref="GetDepartmentCalendarQueryValidator"/> class.</summary>
    public GetDepartmentCalendarQueryValidator()
    {
        _ = RuleFor(q => q).Custom((query, context) =>
        {
            var from = LmDates.TryParse(query.From, out var first);
            var to = LmDates.TryParse(query.To, out var last);
            if (!string.IsNullOrEmpty(query.From) && !from)
            {
                context.AddFailure("from", "The from field must match the format Y-m-d.");
            }

            if (!string.IsNullOrEmpty(query.To) && !to)
            {
                context.AddFailure("to", "The to field must match the format Y-m-d.");
            }

            if (from && to && (last < first || last.DayNumber - first.DayNumber > MaxPeriodDays))
            {
                context.AddFailure("to", "The to field must be a date after or equal to from and at most 366 days later.");
            }

            if (!string.IsNullOrEmpty(query.Country) && !LmCountries.All.Contains(query.Country.ToUpperInvariant(), StringComparer.Ordinal))
            {
                context.AddFailure("country", "The selected country is invalid.");
            }
        });
    }
}
