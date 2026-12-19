// <copyright file="FrontierStatementValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Validates the year, the exchange rate and the other income of a request with <see cref="FrontierStatementOptions"/>.</summary>
/// <typeparam name="T">The request type.</typeparam>
public abstract class FrontierStatementValidator<T> : AbstractValidator<T>
    where T : IFrontierStatementRequest
{
    /// <summary>Initializes a new instance of the <see cref="FrontierStatementValidator{T}"/> class.</summary>
    protected FrontierStatementValidator()
    {
        _ = RuleFor(request => request.Options).Custom((options, context) =>
        {
            if (options.Year is { } year && (year < FrontierFilter.MinimumYear || year > FrontierFilter.MaximumYear))
            {
                context.AddFailure("year", string.Create(CultureInfo.InvariantCulture, $"The year field must be between {FrontierFilter.MinimumYear} and {FrontierFilter.MaximumYear}."));
            }

            if (options.ExchangeRate is { } rate)
            {
                if (rate <= 0m)
                {
                    context.AddFailure("exchange_rate", "The exchange rate field must be greater than 0.");
                }
                else if (rate != decimal.Round(rate, 6, MidpointRounding.AwayFromZero))
                {
                    context.AddFailure("exchange_rate", "The exchange rate field must have 0 to 6 decimal places.");
                }
            }

            if (options.OtherIncomeEur is { } income)
            {
                if (income < 0m)
                {
                    context.AddFailure("other_income_eur", "The other income eur field must be at least 0.");
                }
                else if (income != decimal.Round(income, 2, MidpointRounding.AwayFromZero))
                {
                    context.AddFailure("other_income_eur", "The other income eur field must have 0 to 2 decimal places.");
                }
            }
        });
    }
}
