// <copyright file="RecordUsageCommandValidator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Clm.Common;
using FatturaFacile.Application.RecurringContracts.Common;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SubscriptionBilling;
using FluentValidation;

namespace FatturaFacile.Application.SubscriptionBilling.Usage;

/// <summary>
/// Validates <see cref="RecordUsageCommand"/>, worded like the Laravel "RecordUsageRequest".
/// </summary>
public sealed class RecordUsageCommandValidator : AbstractValidator<RecordUsageCommand>
{
    private const decimal MaxQuantity = 999_999_999m;

    /// <summary>
    /// Initializes a new instance of the <see cref="RecordUsageCommandValidator"/> class.
    /// </summary>
    /// <param name="items">The subscription lines.</param>
    /// <param name="calendar">The calendar of the active company.</param>
    public RecordUsageCommandValidator(IRepository<SubscriptionItem> items, ITenantCalendar calendar)
    {
        ArgumentNullException.ThrowIfNull(items);
        ArgumentNullException.ThrowIfNull(calendar);
        this.Check((command, failures) =>
        {
            _ = ContractRules.Filled(failures, "subscription_item_id", command.SubscriptionItemId, Presence.Required);
            ContractRules.Text(failures, "metric_code", command.MetricCode, Presence.Required, UsageEvent.MetricCodeMaxLength);
            ContractRules.Amount(failures, "quantity", command.Quantity, Presence.Required, 0m, MaxQuantity);
            ContractRules.Text(failures, "idempotency_key", command.IdempotencyKey, Presence.Optional, UsageEvent.IdempotencyKeyMaxLength);
        });
        this.CheckLookups(async (command, failures, cancellationToken) =>
        {
            if (command.SubscriptionItemId.Value is { } itemId && !await items.AnyAsync(i => i.Id == itemId, cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "subscription_item_id", "The selected subscription item id is invalid.");
            }

            if (command.EventTimestamp.Value is { } timestamp && timestamp > await calendar.NowAsync(cancellationToken).ConfigureAwait(false))
            {
                ContractRules.Add(failures, "event_timestamp", "The event timestamp field must be a date before or equal to now.");
            }
        });
    }
}
