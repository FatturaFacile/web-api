// <copyright file="GetExposureQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.FxHedging.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.FxHedging.Exposure;

/// <summary>Validates <see cref="GetExposureQuery"/>.</summary>
public sealed class GetExposureQueryValidator : AbstractValidator<GetExposureQuery>
{
    private const int MaxCurrencies = 12;

    /// <summary>Initializes a new instance of the <see cref="GetExposureQueryValidator"/> class.</summary>
    public GetExposureQueryValidator()
    {
        this.Check((query, failures) =>
        {
            FxQueryValues.CheckPeriod(failures, query.AsOf, query.HorizonMonths);
            if (query.Currencies.Count > MaxCurrencies)
            {
                ContractRules.Add(failures, "currencies", "The currencies field must not have more than 12 items.");
            }

            for (var index = 0; index < query.Currencies.Count; index++)
            {
                FxRules.CurrencyCode(failures, "currencies." + index.ToString(System.Globalization.CultureInfo.InvariantCulture), new Optional<string?>(query.Currencies[index]), Presence.Required);
            }
        });
    }
}
