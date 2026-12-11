// <copyright file="ActivateSubscriptionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.SubscriptionBilling.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.SubscriptionBilling;
using MediatR;

namespace FatturaFacile.Application.SubscriptionBilling.Subscriptions;

/// <summary>
/// Handles <see cref="ActivateSubscriptionCommand"/> (Laravel "SubscriptionLifecycleService::activateSubscription"): a pending or draft
/// subscription goes to trial or active, its recurring revenue is computed and an activation version is recorded.
/// </summary>
/// <param name="subscriptions">The subscriptions.</param>
/// <param name="plans">The plans.</param>
/// <param name="items">The subscription lines.</param>
/// <param name="planReader">The plan presenter.</param>
/// <param name="book">The books of the subscriptions.</param>
/// <param name="reader">The subscription presenter.</param>
/// <param name="calendar">The calendar of the active company.</param>
/// <param name="events">The document timeline.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ActivateSubscriptionCommandHandler(
    IRepository<Subscription> subscriptions,
    IRepository<SubscriptionPlan> plans,
    IRepository<SubscriptionItem> items,
    PlanReader planReader,
    SubscriptionBook book,
    SubscriptionReader reader,
    ITenantCalendar calendar,
    IDocumentEventRecorder events,
    IUnitOfWork unitOfWork) : IRequestHandler<ActivateSubscriptionCommand, SubscriptionDto>
{
    /// <inheritdoc/>
    public Task<SubscriptionDto> Handle(ActivateSubscriptionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SubscriptionDto> HandleCoreAsync(ActivateSubscriptionCommand command, CancellationToken cancellationToken)
    {
        var subscription = await subscriptions.GetByIdAsync(command.SubscriptionId, cancellationToken).ConfigureAwait(false)
            ?? throw SubscriptionBillingErrors.SubscriptionNotFound();
        if (subscription.Status is not (SubscriptionStatuses.Pending or SubscriptionStatuses.Draft))
        {
            throw SubscriptionBillingErrors.InvalidTransition(subscription.Status, "activate");
        }

        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var status = subscription.TrialEndDate is { } trialEnd && trialEnd >= today ? SubscriptionStatuses.Trialing : SubscriptionStatuses.Active;
        subscription.Activate(status);

        var plan = (await plans.GetByIdAsync(subscription.PlanId, cancellationToken).ConfigureAwait(false))!;
        var tiers = await planReader.TiersOfAsync(plan.Id, cancellationToken).ConfigureAwait(false);
        var lines = await items.ListAsync(i => i.SubscriptionId == subscription.Id, cancellationToken).ConfigureAwait(false);
        var (before, after) = SubscriptionBook.RefreshMrr(subscription, lines, plan, tiers, counted: string.Equals(status, SubscriptionStatuses.Active, StringComparison.Ordinal));
        await book.AppendVersionAsync(subscription, today, SubscriptionChangeTypes.Activation, before, after, "Subscription activated", cancellationToken).ConfigureAwait(false);
        await events.RecordAsync(DocumentTypes.Subscription, subscription.Id, "activated", payload: null, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await reader.PresentAsync([subscription], detailed: true, cancellationToken).ConfigureAwait(false))[0];
    }
}
