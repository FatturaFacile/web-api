// <copyright file="ExecuteBillingRunCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SubscriptionBilling;
using FluentValidation;

namespace FatturaFacile.Application.SubscriptionBilling.BillingRuns;

/// <summary>
/// Validates <see cref="ExecuteBillingRunCommand"/>, worded like the Laravel "ExecuteBillingRunRequest".
/// </summary>
public sealed class ExecuteBillingRunCommandValidator : AbstractValidator<ExecuteBillingRunCommand>
{
    /// <summary>The most days a run looks ahead.</summary>
    public const int MaxLookaheadDays = 90;

    /// <summary>
    /// Initializes a new instance of the <see cref="ExecuteBillingRunCommandValidator"/> class.
    /// </summary>
    /// <param name="subscriptions">The subscriptions.</param>
    /// <param name="calendar">The calendar of the active company.</param>
    public ExecuteBillingRunCommandValidator(IRepository<Subscription> subscriptions, ITenantCalendar calendar)
    {
        ArgumentNullException.ThrowIfNull(subscriptions);
        ArgumentNullException.ThrowIfNull(calendar);
        this.Check((command, failures) =>
        {
            var look = command.LookaheadDays.HasValue ? new Optional<decimal?>(command.LookaheadDays.Value) : default;
            ContractRules.Amount(failures, "lookahead_days", look, Presence.Optional, 0m, MaxLookaheadDays);
        });
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            if (command.RunDate.Value is { } runDate && runDate > await calendar.TodayAsync(cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "run_date", "The run date field must be a date before or equal to today.");
            }

            if (command.SubscriptionId.Value is { } subscriptionId && !await subscriptions.AnyAsync(s => s.Id == subscriptionId, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "subscription_id", "The selected subscription id is invalid.");
            }
        });
    }
}
