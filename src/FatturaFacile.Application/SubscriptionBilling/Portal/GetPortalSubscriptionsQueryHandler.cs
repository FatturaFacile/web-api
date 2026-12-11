// <copyright file="GetPortalSubscriptionsQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.SubscriptionBilling.Common;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Sales;
using FatturaFacile.Domain.SubscriptionBilling;
using MediatR;

namespace FatturaFacile.Application.SubscriptionBilling.Portal;

/// <summary>
/// Handles <see cref="GetPortalSubscriptionsQuery"/> (Laravel "PortalSubscriptionController::index"): a link limited to a record gives no
/// access to the subscriptions (403); the others list the subscriptions of the contact of the link, newest first, with their issued invoices.
/// </summary>
/// <param name="gate">The door of the customer portal.</param>
/// <param name="subscriptions">The subscriptions.</param>
/// <param name="plans">The plans.</param>
/// <param name="schedules">The billed periods.</param>
/// <param name="invoices">The invoices.</param>
public sealed class GetPortalSubscriptionsQueryHandler(
    SubscriptionPortalGate gate,
    IRepository<Subscription> subscriptions,
    IRepository<SubscriptionPlan> plans,
    IRepository<InvoiceSchedule> schedules,
    IRepository<Invoice> invoices) : IRequestHandler<GetPortalSubscriptionsQuery, IReadOnlyList<PortalSubscriptionDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<PortalSubscriptionDto>> Handle(GetPortalSubscriptionsQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<IReadOnlyList<PortalSubscriptionDto>> HandleCoreAsync(GetPortalSubscriptionsQuery request, CancellationToken cancellationToken)
    {
        var link = await gate.OpenAsync(request.Token, cancellationToken).ConfigureAwait(false);
        if (link.ScopeType is not null)
        {
            throw SubscriptionBillingErrors.PortalLinkScoped();
        }

        var contactId = link.ContactId;
        var owned = (await subscriptions.ListAsync(s => s.CustomerId == contactId, cancellationToken).ConfigureAwait(false)).OrderByDescending(s => s.StartDate).ThenBy(s => s.Id).ToList();
        var subscriptionIds = owned.Select(s => s.Id).ToArray();
        var planIds = owned.Select(s => s.PlanId).Distinct().ToArray();
        var planNames = (await plans.ListAsync(p => planIds.Contains(p.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(p => p.Id, p => p.Name);
        var billed = await schedules.ListAsync(s => subscriptionIds.Contains(s.SubscriptionId) && s.InvoiceId != null && s.Status == InvoiceScheduleStatuses.Invoiced, cancellationToken).ConfigureAwait(false);
        var invoiceIds = billed.Select(s => s.InvoiceId!.Value).Distinct().ToArray();
        var issued = (await invoices.ListAsync(i => invoiceIds.Contains(i.Id) && i.Status == InvoiceStatuses.Posted, cancellationToken).ConfigureAwait(false)).ToDictionary(i => i.Id);
        return
        [
            .. owned.Select(s => new PortalSubscriptionDto(
                s.Id,
                s.SubscriptionNumber,
                s.Name,
                planNames.GetValueOrDefault(s.PlanId),
                s.Status,
                s.Currency,
                s.IsCancelled ? null : s.CurrentPeriodStart,
                s.TermEndDate,
                s.AutoRenew,
                [
                    .. billed.Where(b => b.SubscriptionId == s.Id).Select(b => b.InvoiceId!.Value).Distinct()
                        .Where(issued.ContainsKey)
                        .Select(id => issued[id])
                        .Select(i => new PortalInvoiceDto(i.InvoiceNumber, i.Date, i.TotalGross, i.PaymentStatus)),
                ])),
        ];
    }
}
