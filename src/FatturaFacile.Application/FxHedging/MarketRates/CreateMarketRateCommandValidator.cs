// <copyright file="CreateMarketRateCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.FxHedging.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.FxHedging.MarketRates;

/// <summary>Validates <see cref="CreateMarketRateCommand"/> (Laravel "StoreMarketRateRequest").</summary>
public sealed class CreateMarketRateCommandValidator : AbstractValidator<CreateMarketRateCommand>
{
    /// <summary>Initializes a new instance of the <see cref="CreateMarketRateCommandValidator"/> class.</summary>
    public CreateMarketRateCommandValidator()
    {
        this.Check((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "rate_date", command.RateDate, Presence.Required);
            FxRules.CurrencyCode(failures, "base_currency", command.BaseCurrency, Presence.Required);
            FxRules.CurrencyCode(failures, "quote_currency", command.QuoteCurrency, Presence.Required);
            FxRules.Different(failures, "quote_currency", "base_currency", command.QuoteCurrency, command.BaseCurrency);
            ContractRules.Amount(failures, "rate", command.Rate, Presence.Required, min: 0m, max: null, minExclusive: true);
            ClmValidation.Whole(failures, "tenor_days", command.TenorDays, Presence.Optional, 0, 3650);
        });
    }
}
