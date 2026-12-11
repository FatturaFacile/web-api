// <copyright file="GetSubscriptionMetricsQueryValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FluentValidation;

namespace FatturaFacile.Application.SubscriptionBilling.Metrics;

/// <summary>
/// Validates <see cref="GetSubscriptionMetricsQuery"/>: the window is from 1 to 366 days.
/// </summary>
public sealed class GetSubscriptionMetricsQueryValidator : AbstractValidator<GetSubscriptionMetricsQuery>
{
    /// <summary>The most days of a window.</summary>
    public const int MaxWindowDays = 366;

    /// <summary>
    /// Initializes a new instance of the <see cref="GetSubscriptionMetricsQueryValidator"/> class.
    /// </summary>
    public GetSubscriptionMetricsQueryValidator()
    {
        this.Check((query, failures) =>
        {
            var days = query.WindowDays is { } window ? new Optional<decimal?>(window) : default;
            ContractRules.Amount(failures, "window_days", days, Presence.Optional, 1m, MaxWindowDays);
        });
    }
}
