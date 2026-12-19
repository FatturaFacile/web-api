// <copyright file="SimulateArt165QueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FluentValidation;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Validates <see cref="SimulateArt165Query"/>.</summary>
public sealed class SimulateArt165QueryValidator : AbstractValidator<SimulateArt165Query>
{
    /// <summary>Initializes a new instance of the <see cref="SimulateArt165QueryValidator"/> class.</summary>
    public SimulateArt165QueryValidator()
    {
        _ = RuleFor(q => q).Custom((query, context) =>
        {
            if (query.Year is not { } year)
            {
                context.AddFailure("year", "The year field is required.");
            }
            else if (year is < FrontierFilter.MinimumYear or > FrontierFilter.MaximumYear)
            {
                context.AddFailure("year", string.Create(CultureInfo.InvariantCulture, $"The year field must be between {FrontierFilter.MinimumYear} and {FrontierFilter.MaximumYear}."));
            }

            Amount(query.GrossIncomeChf, "gross_income_chf", required: true, context);
            Amount(query.SocialContributionsChf, "social_contributions_chf", required: true, context);
            Amount(query.SwissTaxPaidChf, "swiss_tax_paid_chf", required: true, context);
            Amount(query.OtherIncomeEur, "other_income_eur", required: false, context);
            if (query.ExchangeRate is not { } rate)
            {
                context.AddFailure("exchange_rate", "The exchange rate field is required.");
            }
            else if (rate <= 0m)
            {
                context.AddFailure("exchange_rate", "The exchange rate field must be greater than 0.");
            }
            else if (rate != decimal.Round(rate, 6, MidpointRounding.AwayFromZero))
            {
                context.AddFailure("exchange_rate", "The exchange rate field must have 0 to 6 decimal places.");
            }
        });
    }

    private static void Amount(decimal? value, string field, bool required, ValidationContext<SimulateArt165Query> context)
    {
        var label = field.Replace('_', ' ');
        if (value is not { } amount)
        {
            if (required)
            {
                context.AddFailure(field, $"The {label} field is required.");
            }

            return;
        }

        if (amount < 0m)
        {
            context.AddFailure(field, $"The {label} field must be at least 0.");
        }
        else if (amount != decimal.Round(amount, 2, MidpointRounding.AwayFromZero))
        {
            context.AddFailure(field, $"The {label} field must have 0 to 2 decimal places.");
        }
    }
}
