// <copyright file="ListOverdueProcurementOrdersQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;
using MediatR;

namespace FatturaFacile.Application.Procurement.PurchaseOrders;

/// <summary>
/// Lists the open orders of the supplier that are late (see <see cref="OverdueOrderCalculator"/>).
/// </summary>
/// <param name="orders">The purchase orders.</param>
/// <param name="lines">The lines of the purchase orders.</param>
/// <param name="calendar">The calendar of the tenant.</param>
/// <param name="loader">The loader of the related rows.</param>
public sealed class ListOverdueProcurementOrdersQueryHandler(IRepository<PurchaseOrder> orders, IRepository<PurchaseOrderLine> lines, ITenantCalendar calendar, PurchaseOrderLoader loader)
    : IRequestHandler<ListOverdueProcurementOrdersQuery, IReadOnlyList<OverduePurchaseOrderDto>>
{
    /// <inheritdoc/>
    public Task<IReadOnlyList<OverduePurchaseOrderDto>> Handle(ListOverdueProcurementOrdersQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(cancellationToken);
    }

    private async Task<IReadOnlyList<OverduePurchaseOrderDto>> HandleCoreAsync(CancellationToken cancellationToken)
    {
        var open = OverdueOrderCalculator.OpenStatuses;
        var candidates = await orders.ListAsync(o => open.Contains(o.Status), cancellationToken).ConfigureAwait(false);
        if (candidates.Count == 0)
        {
            return [];
        }

        var ids = candidates.Select(o => o.Id).ToList();
        var rows = await lines.ListAsync(l => ids.Contains(l.PurchaseOrderId), cancellationToken).ConfigureAwait(false);
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        var findings = OverdueOrderCalculator.Find(candidates, rows, today);
        var presented = (await loader.PresentManyAsync([.. findings.Select(f => f.Order)], cancellationToken).ConfigureAwait(false)).ToList();
        return [.. findings.Select((f, index) => new OverduePurchaseOrderDto(presented[index], f.DaysOverdue, f.LineIds, f.Order.ReminderCount, f.Order.LastReminderAt, f.NextReminderDue))];
    }
}
