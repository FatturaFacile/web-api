// <copyright file="ReactivateSubscriptionCommandHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Application.SubscriptionBilling.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SubscriptionBilling;
using MediatR;

namespace FatturaFacile.Application.SubscriptionBilling.Subscriptions;

/// <summary>
/// Handles <see cref="ReactivateSubscriptionCommand"/> (Laravel "SubscriptionLifecycleService::reactivateSubscription").
/// </summary>
/// <param name="loader">The subscription loader.</param>
/// <param name="lifecycle">The status changes of a subscription.</param>
/// <param name="reader">The subscription presenter.</param>
/// <param name="calendar">The calendar of the active company.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class ReactivateSubscriptionCommandHandler(SubscriptionLoader loader, SubscriptionLifecycle lifecycle, SubscriptionReader reader, ITenantCalendar calendar, IUnitOfWork unitOfWork)
    : IRequestHandler<ReactivateSubscriptionCommand, SubscriptionDto>
{
    /// <inheritdoc/>
    public Task<SubscriptionDto> Handle(ReactivateSubscriptionCommand request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<SubscriptionDto> HandleCoreAsync(ReactivateSubscriptionCommand command, CancellationToken cancellationToken)
    {
        var context = await loader.LoadAsync(command.SubscriptionId, cancellationToken).ConfigureAwait(false);
        SubscriptionLifecycle.RequireStatus(context.Subscription, [SubscriptionStatuses.Paused, SubscriptionStatuses.Suspended], "resume");
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        await lifecycle.ResumeAsync(context, today, "Subscription resumed", cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return (await reader.PresentAsync([context.Subscription], detailed: true, cancellationToken).ConfigureAwait(false))[0];
    }
}
