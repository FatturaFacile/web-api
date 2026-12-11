// <copyright file="RecordUsageCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.SubscriptionBilling.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SubscriptionBilling;
using MediatR;

namespace FatturaFacile.Application.SubscriptionBilling.Usage;

/// <summary>
/// Handles <see cref="RecordUsageCommand"/> (Laravel "UsageBillingService::recordUsage"): the same idempotency key returns the record
/// already stored; the line must be a metered line of a subscription that is not closed. The metric of the line is not checked, because the
/// usage metrics are not ported.
/// </summary>
/// <param name="events">The usage records.</param>
/// <param name="items">The subscription lines.</param>
/// <param name="subscriptions">The subscriptions.</param>
/// <param name="calendar">The calendar of the active company.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class RecordUsageCommandHandler(
    IRepository<UsageEvent> events,
    IRepository<SubscriptionItem> items,
    IRepository<Subscription> subscriptions,
    ITenantCalendar calendar,
    IUnitOfWork unitOfWork) : IRequestHandler<RecordUsageCommand, UsageEventDto>
{
    /// <inheritdoc/>
    public Task<UsageEventDto> Handle(RecordUsageCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<UsageEventDto> HandleCoreAsync(RecordUsageCommand command, CancellationToken cancellationToken)
    {
        var key = command.IdempotencyKey.Value is { Length: > 0 } given ? given : Guid.CreateVersion7().ToString("D");
        var existing = (await events.ListAsync(e => e.IdempotencyKey == key, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (existing is not null)
        {
            return UsageEventDto.From(existing);
        }

        var item = await items.GetByIdAsync(command.SubscriptionItemId.Value!.Value, cancellationToken).ConfigureAwait(false);
        if (item is null || !UsageAggregator.IsMetered(item))
        {
            throw SubscriptionBillingErrors.UsageItemNotMetered();
        }

        var subscription = await subscriptions.GetByIdAsync(item.SubscriptionId, cancellationToken).ConfigureAwait(false);
        if (subscription is not { IsCancelled: false })
        {
            throw SubscriptionBillingErrors.UsageSubscriptionClosed();
        }

        var timestamp = command.EventTimestamp.Value ?? await calendar.NowAsync(cancellationToken).ConfigureAwait(false);
        var usage = new UsageEvent(subscription.Id, item.Id, command.MetricCode.Value!, key, command.Quantity.Value!.Value, timestamp, command.Metadata.Value);
        await events.AddAsync(usage, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return UsageEventDto.From(usage);
    }
}
