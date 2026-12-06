// <copyright file="OrderReminderSender.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// Sends a reminder about an overdue purchase order (Laravel "OverdueOrderReminderService::remind"): the reminder log and the
/// counters on the order are the audit trail; the delivery to the supplier is left to the modules that consume the event.
/// </summary>
/// <param name="reminders">The reminders.</param>
/// <param name="journal">The event log of the purchase orders.</param>
/// <param name="clock">The clock.</param>
/// <param name="tenants">The tenant provider.</param>
public sealed class OrderReminderSender(IRepository<PurchaseOrderReminder> reminders, PurchaseOrderJournal journal, IDateTimeProvider clock, ITenantProvider tenants)
{
    /// <summary>
    /// The highest level of the automatic reminders: an order that was reminded this often is left alone.
    /// </summary>
    public const int MaxAutomaticLevel = 3;

    /// <summary>
    /// Sends a reminder; the changes are saved by the caller.
    /// </summary>
    /// <param name="order">The tracked order.</param>
    /// <param name="finding">The delay of the order and its late lines.</param>
    /// <param name="trigger">The trigger, automatic or manual.</param>
    /// <param name="sentBy">The user who sent the reminder, or <see langword="null"/> for an automatic one.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The reminder.</returns>
    public Task<PurchaseOrderReminder> SendAsync(PurchaseOrder order, OverdueFinding finding, string trigger, Guid? sentBy, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(finding);
        ArgumentException.ThrowIfNullOrWhiteSpace(trigger);
        return SendCoreAsync(order, finding, trigger, sentBy, cancellationToken);
    }

    private async Task<PurchaseOrderReminder> SendCoreAsync(PurchaseOrder order, OverdueFinding finding, string trigger, Guid? sentBy, CancellationToken cancellationToken)
    {
        var now = clock.UtcNow;
        var level = order.RecordReminder(now);
        var number = order.PoNumber ?? order.OrderNumber;
        var reminder = new PurchaseOrderReminder(
            order.Id,
            level,
            PurchaseOrderDispatchChannels.ForReminder(order.DispatchChannel),
            trigger,
            finding.DaysOverdue,
            JsonSerializer.Serialize(finding.LineIds),
            PurchaseOrderReferences.Reminder(number, level));
        reminder.AssignTenant(tenants.TenantId);
        reminder.Record(now, sentBy);
        await reminders.AddAsync(reminder, cancellationToken).ConfigureAwait(false);
        var payload = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["level"] = level,
            ["days_overdue"] = finding.DaysOverdue,
            ["trigger"] = trigger,
            ["message_reference"] = reminder.MessageReference,
        };
        await journal.RecordAsync(order.Id, "reminder_sent", payload, cancellationToken).ConfigureAwait(false);
        return reminder;
    }
}
