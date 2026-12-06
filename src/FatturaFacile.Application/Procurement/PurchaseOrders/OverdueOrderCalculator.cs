// <copyright file="OverdueOrderCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;

namespace FatturaFacile.Application.Procurement.PurchaseOrders;

/// <summary>
/// Finds the orders whose delivery date passed with open lines (Laravel "OverdueOrderReminderService::overdue"): the date
/// of a line is the promised, else the confirmed, else the requested date of the line, else the promised, else the
/// expected date of the order.
/// </summary>
public static class OverdueOrderCalculator
{
    /// <summary>
    /// The days between two reminders.
    /// </summary>
    public const int DefaultIntervalDays = 7;

    /// <summary>
    /// Gets the statuses of an order the supplier holds and that still expects goods.
    /// </summary>
    public static IReadOnlyList<string> OpenStatuses { get; } = [PurchaseOrderStatus.Sent, PurchaseOrderStatus.Confirmed, PurchaseOrderStatus.PartiallyReceived];

    /// <summary>
    /// Finds the late orders, the longest delay first (orders with the same delay stay in order-date order).
    /// </summary>
    /// <param name="orders">The orders in an open status.</param>
    /// <param name="lines">The lines of those orders.</param>
    /// <param name="today">The day of the check.</param>
    /// <param name="intervalDays">The days between two reminders.</param>
    /// <returns>The late orders.</returns>
    public static IReadOnlyList<OverdueFinding> Find(IReadOnlyList<PurchaseOrder> orders, IReadOnlyList<PurchaseOrderLine> lines, DateOnly today, int intervalDays = DefaultIntervalDays)
    {
        ArgumentNullException.ThrowIfNull(orders);
        ArgumentNullException.ThrowIfNull(lines);
        var linesByOrder = lines.ToLookup(l => l.PurchaseOrderId);
        var findings = new List<OverdueFinding>();
        foreach (var order in orders.OrderBy(o => o.Date))
        {
            var late = linesByOrder[order.Id]
                .OrderBy(l => l.LineNumber)
                .Select(line => (Line: line, Due: DueDate(order, line)))
                .Where(pair => !pair.Line.IsClosed && pair.Due is { } due && due < today)
                .ToList();
            if (late.Count == 0)
            {
                continue;
            }

            var days = late.Max(pair => today.DayNumber - pair.Due!.Value.DayNumber);
            var last = order.LastReminderAt is { } at ? DateOnly.FromDateTime(at) : (DateOnly?)null;
            findings.Add(new OverdueFinding(order, days, [.. late.Select(pair => pair.Line.Id)], last is null || last.Value.AddDays(intervalDays) <= today));
        }

        return [.. findings.OrderByDescending(f => f.DaysOverdue)];
    }

    private static DateOnly? DueDate(PurchaseOrder order, PurchaseOrderLine line) =>
        line.PromisedDeliveryDate ?? line.ConfirmedDeliveryDate ?? line.ExpectedDeliveryDate ?? order.PromisedDeliveryDate ?? order.ExpectedDeliveryDate;
}
