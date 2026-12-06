// <copyright file="OverduePurchaseOrderDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.PurchaseOrders;

/// <summary>
/// An open purchase order whose delivery date passed with open lines.
/// </summary>
/// <param name="Order">The order resource.</param>
/// <param name="DaysOverdue">The days of the longest delay among the open lines.</param>
/// <param name="OverdueLineIds">The lines that are late.</param>
/// <param name="ReminderCount">The reminders sent so far.</param>
/// <param name="LastReminderAt">When the last reminder was sent.</param>
/// <param name="NextReminderDue">Whether the interval since the last reminder elapsed.</param>
public sealed record OverduePurchaseOrderDto(
    PurchaseOrderDto Order,
    int DaysOverdue,
    IReadOnlyList<Guid> OverdueLineIds,
    int ReminderCount,
    DateTime? LastReminderAt,
    bool NextReminderDue);
