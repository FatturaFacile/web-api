// <copyright file="OverdueOrderFinder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.Application.Sales.Documents;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// Finds the overdue orders of the tenant for the reminders (see <see cref="OverdueOrderCalculator"/>).
/// </summary>
/// <param name="orders">The purchase orders.</param>
/// <param name="lines">The lines of the purchase orders.</param>
/// <param name="calendar">The calendar of the tenant.</param>
public sealed class OverdueOrderFinder(IRepository<PurchaseOrder> orders, IRepository<PurchaseOrderLine> lines, ITenantCalendar calendar)
{
    /// <summary>
    /// Finds every open order of the tenant that is late, the longest delay first.
    /// </summary>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The findings (their orders are detached from the unit of work).</returns>
    public Task<IReadOnlyList<OverdueFinding>> FindAllAsync(CancellationToken cancellationToken) => FindCoreAsync(orderId: null, cancellationToken);

    /// <summary>
    /// Finds the delay of one order.
    /// </summary>
    /// <param name="orderId">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The finding, or <see langword="null"/> when the order has no overdue open lines.</returns>
    public Task<OverdueFinding?> FindOneAsync(Guid orderId, CancellationToken cancellationToken) => FindOneCoreAsync(orderId, cancellationToken);

    private async Task<OverdueFinding?> FindOneCoreAsync(Guid orderId, CancellationToken cancellationToken) =>
        (await FindCoreAsync(orderId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();

    private async Task<IReadOnlyList<OverdueFinding>> FindCoreAsync(Guid? orderId, CancellationToken cancellationToken)
    {
        var open = OverdueOrderCalculator.OpenStatuses;
        var candidates = await orders.ListAsync(o => open.Contains(o.Status) && (orderId == null || o.Id == orderId), cancellationToken).ConfigureAwait(false);
        if (candidates.Count == 0)
        {
            return [];
        }

        var ids = candidates.Select(o => o.Id).ToList();
        var rows = await lines.ListAsync(l => ids.Contains(l.PurchaseOrderId), cancellationToken).ConfigureAwait(false);
        var today = await calendar.TodayAsync(cancellationToken).ConfigureAwait(false);
        return OverdueOrderCalculator.Find(candidates, rows, today);
    }
}
