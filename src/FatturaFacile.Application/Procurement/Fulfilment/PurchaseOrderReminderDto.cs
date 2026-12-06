// <copyright file="PurchaseOrderReminderDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Procurement.Fulfilment;

/// <summary>
/// A reminder sent to a supplier as the reminder resource of the procurement module shows it.
/// </summary>
/// <param name="Id">The reminder.</param>
/// <param name="PurchaseOrderId">The order.</param>
/// <param name="Level">The level of the reminder.</param>
/// <param name="Channel">The channel.</param>
/// <param name="Trigger">The trigger (auto or manual).</param>
/// <param name="DaysOverdue">The days of the longest delay.</param>
/// <param name="OverdueLineIds">The late lines.</param>
/// <param name="MessageReference">The reference of the message.</param>
/// <param name="SentBy">The user who sent the reminder.</param>
/// <param name="SentAt">The moment of the reminder.</param>
public sealed record PurchaseOrderReminderDto(
    Guid Id,
    Guid PurchaseOrderId,
    int Level,
    string Channel,
    string Trigger,
    int DaysOverdue,
    IReadOnlyList<Guid> OverdueLineIds,
    string MessageReference,
    Guid? SentBy,
    DateTime SentAt);
