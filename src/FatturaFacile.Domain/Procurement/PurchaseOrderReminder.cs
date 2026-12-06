// <copyright file="PurchaseOrderReminder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Procurement;

/// <summary>
/// A reminder sent to a supplier about an overdue purchase order (table "purchase_order_reminders").
/// </summary>
/// <param name="purchaseOrderId">The overdue order.</param>
/// <param name="level">The level of the reminder (1 for the first one).</param>
/// <param name="channel">The channel of the reminder.</param>
/// <param name="trigger">Whether the reminder was sent automatically or by hand.</param>
/// <param name="daysOverdue">The days of the longest delay.</param>
/// <param name="overdueLineIds">The JSON list of the late line identifiers.</param>
/// <param name="messageReference">The reference of the message.</param>
public sealed class PurchaseOrderReminder(
    Guid purchaseOrderId,
    int level,
    string channel,
    string trigger,
    int daysOverdue,
    string overdueLineIds,
    string messageReference)
    : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// The trigger of a reminder sent by the scheduled run.
    /// </summary>
    public const string AutoTrigger = "auto";

    /// <summary>
    /// The trigger of a reminder a user asked for.
    /// </summary>
    public const string ManualTrigger = "manual";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the overdue order.
    /// </summary>
    public Guid PurchaseOrderId { get; } = purchaseOrderId;

    /// <summary>
    /// Gets the level of the reminder.
    /// </summary>
    public int Level { get; } = level > 0
        ? level
        : throw new ArgumentOutOfRangeException(nameof(level), level, "The level must be greater than zero.");

    /// <summary>
    /// Gets the channel of the reminder.
    /// </summary>
    public string Channel { get; } = CatalogText.Required(channel, 50, nameof(channel));

    /// <summary>
    /// Gets whether the reminder was sent automatically or by hand.
    /// </summary>
    public string Trigger { get; } = CatalogText.Required(trigger, 50, nameof(trigger));

    /// <summary>
    /// Gets the days of the longest delay.
    /// </summary>
    public int DaysOverdue { get; } = daysOverdue;

    /// <summary>
    /// Gets the JSON list of the late line identifiers.
    /// </summary>
    public string OverdueLineIds { get; } = overdueLineIds ?? throw new ArgumentNullException(nameof(overdueLineIds));

    /// <summary>
    /// Gets the reference of the message.
    /// </summary>
    public string MessageReference { get; } = CatalogText.Required(messageReference, 100, nameof(messageReference));

    /// <summary>
    /// Gets the moment of the reminder.
    /// </summary>
    public DateTime SentAt { get; private set; }

    /// <summary>
    /// Gets the user who sent the reminder (empty for an automatic one).
    /// </summary>
    public Guid? SentBy { get; private set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Records the moment of the reminder and the user who sent it.
    /// </summary>
    /// <param name="at">The moment of the reminder.</param>
    /// <param name="user">The user, or <see langword="null"/> for an automatic reminder.</param>
    public void Record(DateTime at, Guid? user)
    {
        SentAt = at;
        SentBy = user;
    }
}
