// <copyright file="DunningRecordDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Domain.SubscriptionBilling;

namespace FatturaFacile.Application.SubscriptionBilling.Common;

/// <summary>
/// A dunning case of an overdue invoice of a subscription.
/// </summary>
/// <param name="Id">The case.</param>
/// <param name="SubscriptionId">The subscription.</param>
/// <param name="InvoiceId">The invoice.</param>
/// <param name="DunningLevel">The escalation level, from 0 to 4.</param>
/// <param name="Status">The status.</param>
/// <param name="ActionTaken">The last action.</param>
/// <param name="RetryCount">The failed collections so far.</param>
/// <param name="NextRetryAt">When the next collection is retried.</param>
/// <param name="LastFailureReason">Why the last collection failed.</param>
/// <param name="DaysOverdue">The days the invoice is overdue.</param>
/// <param name="CommunicationsLog">The log of what was done.</param>
/// <param name="ResolvedAt">When the case was closed.</param>
/// <param name="CreatedAt">When the case was opened.</param>
public sealed record DunningRecordDto(
    Guid Id,
    Guid SubscriptionId,
    Guid InvoiceId,
    int DunningLevel,
    string Status,
    string ActionTaken,
    int RetryCount,
    DateTime? NextRetryAt,
    string? LastFailureReason,
    int DaysOverdue,
    JsonElement CommunicationsLog,
    DateTime? ResolvedAt,
    DateTime? CreatedAt)
{
    /// <summary>Presents a case.</summary>
    /// <param name="record">The case.</param>
    /// <returns>The DTO.</returns>
    public static DunningRecordDto From(DunningRecord record)
    {
        ArgumentNullException.ThrowIfNull(record);
        using var log = JsonDocument.Parse(record.CommunicationsLog);
        return new DunningRecordDto(
            record.Id,
            record.SubscriptionId,
            record.InvoiceId,
            record.DunningLevel,
            record.Status,
            record.ActionTaken,
            record.RetryCount,
            record.NextRetryAt,
            record.LastFailureReason,
            record.DaysOverdue,
            log.RootElement.Clone(),
            record.ResolvedAt,
            record.CreatedAt);
    }
}
