// <copyright file="GetSubscriptionForecastQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.SubscriptionBilling.Metrics;

/// <summary>
/// Validates <see cref="GetSubscriptionForecastQuery"/>: the forecast covers from 1 to 36 months.
/// </summary>
public sealed class GetSubscriptionForecastQueryValidator : AbstractValidator<GetSubscriptionForecastQuery>
{
    /// <summary>The most months of a forecast.</summary>
    public const int MaxMonths = 36;

    /// <summary>
    /// Initializes a new instance of the <see cref="GetSubscriptionForecastQueryValidator"/> class.
    /// </summary>
    public GetSubscriptionForecastQueryValidator()
    {
        this.Check((query, failures) =>
        {
            var months = query.Months is { } value ? new Optional<decimal?>(value) : default;
            ContractRules.Amount(failures, "months", months, Presence.Optional, 1m, MaxMonths);
        });
    }
}
