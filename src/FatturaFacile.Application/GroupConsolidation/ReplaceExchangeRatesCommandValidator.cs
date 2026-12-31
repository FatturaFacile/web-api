// <copyright file="ReplaceExchangeRatesCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.TransferPricing;
using FatturaFacile.Domain.GroupConsolidation;
using FluentValidation;

namespace FatturaFacile.Application.GroupConsolidation;

/// <summary>Validates <see cref="ReplaceExchangeRatesCommand"/>.</summary>
public sealed class ReplaceExchangeRatesCommandValidator : AbstractValidator<ReplaceExchangeRatesCommand>
{
    private const int MaxRates = 500;

    /// <summary>Initializes a new instance of the <see cref="ReplaceExchangeRatesCommandValidator"/> class.</summary>
    public ReplaceExchangeRatesCommandValidator()
    {
        _ = RuleFor(c => c).Custom(Validate);
    }

    private static void Validate(ReplaceExchangeRatesCommand command, ValidationContext<ReplaceExchangeRatesCommand> context)
    {
        if (command.Rates is not { } rates)
        {
            TransferPricingChecks.Missing(context, "rates");
            return;
        }

        if (rates.Count > MaxRates)
        {
            context.AddFailure("rates", "The rates field must not have more than 500 items.");
            return;
        }

        var seen = new HashSet<(Guid?, string?, string?)>();
        for (var index = 0; index < rates.Count; index++)
        {
            var prefix = string.Create(CultureInfo.InvariantCulture, $"rates.{index}.");
            var rate = rates[index];
            if (rate.Currency is null)
            {
                TransferPricingChecks.Missing(context, prefix + "currency");
            }

            if (rate.RateType is null)
            {
                TransferPricingChecks.Missing(context, prefix + "rate_type");
            }

            TransferPricingChecks.OneOf(context, prefix + "currency", rate.Currency, GroupConsolidationVocabulary.NodeCurrencies);
            TransferPricingChecks.OneOf(context, prefix + "rate_type", rate.RateType, GroupConsolidationVocabulary.RateTypes);
            if (rate.Rate is (not > 0m) or >= 1_000_000m)
            {
                context.AddFailure(prefix + "rate", "The rate field must be greater than 0 and less than 1000000.");
            }

            if (!seen.Add((rate.NodeId, rate.Currency, rate.RateType)))
            {
                context.AddFailure(prefix + "rate_type", "The same rate is given twice.");
            }
        }
    }
}
