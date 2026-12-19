// <copyright file="ValidateTeleworkRequestQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Validates <see cref="ValidateTeleworkRequestQuery"/>.</summary>
public sealed class ValidateTeleworkRequestQueryValidator : AbstractValidator<ValidateTeleworkRequestQuery>
{
    /// <summary>Initializes a new instance of the <see cref="ValidateTeleworkRequestQueryValidator"/> class.</summary>
    public ValidateTeleworkRequestQueryValidator()
    {
        _ = RuleFor(q => q).Custom((query, context) =>
        {
            var minimum = new DateOnly(FrontierFilter.MinimumYear, 1, 1);
            if (query.StartDate.Value is not { } start)
            {
                context.AddFailure("start_date", "The start date field is required.");
            }
            else if (start < minimum)
            {
                context.AddFailure("start_date", string.Create(CultureInfo.InvariantCulture, $"The start date field must be a date after or equal to {minimum:yyyy-MM-dd}."));
            }

            if (query.EndDate.Value is not { } end)
            {
                context.AddFailure("end_date", "The end date field is required.");
            }
            else if (query.StartDate.Value is { } from)
            {
                if (end < from)
                {
                    context.AddFailure("end_date", "The end date field must be a date after or equal to start date.");
                }
                else if (end.Year != from.Year)
                {
                    context.AddFailure("end_date", string.Create(CultureInfo.InvariantCulture, $"The end date field must be a date before or equal to {from.Year}-12-31."));
                }
            }

            if (query.IncludeWeekends.HasValue && query.IncludeWeekends.Value is null)
            {
                context.AddFailure("include_weekends", "The include weekends field must be true or false.");
            }
        });
    }
}
