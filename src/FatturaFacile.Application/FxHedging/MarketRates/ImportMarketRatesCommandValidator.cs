// <copyright file="ImportMarketRatesCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Domain.FxHedging;
using FluentValidation;

namespace FatturaFacile.Application.FxHedging.MarketRates;

/// <summary>Validates <see cref="ImportMarketRatesCommand"/> (Laravel "ImportMarketRatesRequest").</summary>
public sealed class ImportMarketRatesCommandValidator : AbstractValidator<ImportMarketRatesCommand>
{
    private const int MaxQuotes = 60;

    /// <summary>Initializes a new instance of the <see cref="ImportMarketRatesCommandValidator"/> class.</summary>
    public ImportMarketRatesCommandValidator()
    {
        this.Check((command, failures) =>
        {
            ContractRules.OneOf(failures, "source", command.Source, Presence.Required, FxRateSources.Importable);
            _ = ContractRules.Filled(failures, "rate_date", command.RateDate, Presence.Required);
            var quotes = command.Quotes.Value;
            if (quotes is null || quotes.Count == 0)
            {
                ContractRules.Add(failures, "quotes", "The quotes field is required.");
                return;
            }

            if (quotes.Count > MaxQuotes)
            {
                ContractRules.Add(failures, "quotes", $"The quotes field must not have more than {MaxQuotes.ToString(CultureInfo.InvariantCulture)} items.");
            }

            foreach (var (currency, rate) in quotes)
            {
                var field = "quotes." + currency;
                if (currency.Length != 3 || !currency.All(char.IsAsciiLetter))
                {
                    ContractRules.Add(failures, field, $"The {field} currency must be 3 letters.");
                }
                else if (rate <= 0m)
                {
                    ContractRules.Add(failures, field, $"The {field} field must be greater than 0.");
                }
            }
        });
    }
}
