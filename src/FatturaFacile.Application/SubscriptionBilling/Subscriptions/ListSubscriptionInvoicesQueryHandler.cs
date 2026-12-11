// <copyright file="ListSubscriptionInvoicesQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SubscriptionBilling.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.SubscriptionBilling;
using MediatR;

namespace FatturaFacile.Application.SubscriptionBilling.Subscriptions;

/// <summary>
/// Handles <see cref="ListSubscriptionInvoicesQuery"/> (Laravel "SubscriptionController::invoices").
/// </summary>
/// <param name="subscriptions">The subscriptions.</param>
/// <param name="schedules">The billed periods.</param>
/// <param name="reader">The presenter of the billed periods.</param>
public sealed class ListSubscriptionInvoicesQueryHandler(IRepository<Subscription> subscriptions, IRepository<InvoiceSchedule> schedules, InvoiceScheduleReader reader)
    : IRequestHandler<ListSubscriptionInvoicesQuery, IReadOnlyList<InvoiceScheduleDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<InvoiceScheduleDto>> Handle(ListSubscriptionInvoicesQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<InvoiceScheduleDto>> HandleCoreAsync(ListSubscriptionInvoicesQuery query, CancellationToken cancellationToken)
    {
        if (!await subscriptions.AnyAsync(s => s.Id == query.SubscriptionId, cancellationToken).ConfigureAwait(false))
        {
            throw SubscriptionBillingErrors.SubscriptionNotFound();
        }

        var periods = await schedules.ListAsync(s => s.SubscriptionId == query.SubscriptionId, cancellationToken).ConfigureAwait(false);
        IReadOnlyList<InvoiceSchedule> ordered = [.. periods.OrderBy(s => s.ServicePeriodStart).ThenBy(s => s.CreatedAt)];
        return await reader.PresentAsync(ordered, withInvoices: true, cancellationToken).ConfigureAwait(false);
    }
}
