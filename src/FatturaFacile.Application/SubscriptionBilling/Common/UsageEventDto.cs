// <copyright file="UsageEventDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.SubscriptionBilling;

namespace FatturaFacile.Application.SubscriptionBilling.Common;

/// <summary>
/// A metered usage record.
/// </summary>
/// <param name="Id">The record.</param>
/// <param name="SubscriptionId">The subscription.</param>
/// <param name="SubscriptionItemId">The metered line.</param>
/// <param name="MetricCode">The metric consumed.</param>
/// <param name="IdempotencyKey">The key that makes a retry safe.</param>
/// <param name="Quantity">The quantity consumed.</param>
/// <param name="EventTimestamp">When it was consumed.</param>
/// <param name="IsProcessed">Whether an aggregation counted it.</param>
/// <param name="ProcessedAt">When an aggregation counted it.</param>
/// <param name="CreatedAt">When it was recorded.</param>
public sealed record UsageEventDto(
    Guid Id,
    Guid SubscriptionId,
    Guid SubscriptionItemId,
    string MetricCode,
    string IdempotencyKey,
    decimal Quantity,
    DateTime EventTimestamp,
    bool IsProcessed,
    DateTime? ProcessedAt,
    DateTime? CreatedAt)
{
    /// <summary>Presents a usage record.</summary>
    /// <param name="usage">The record.</param>
    /// <returns>The DTO.</returns>
    public static UsageEventDto From(UsageEvent usage)
    {
        ArgumentNullException.ThrowIfNull(usage);
        return new UsageEventDto(usage.Id, usage.SubscriptionId, usage.SubscriptionItemId, usage.MetricCode, usage.IdempotencyKey, usage.Quantity, usage.EventTimestamp, usage.IsProcessed, usage.ProcessedAt, usage.CreatedAt);
    }
}
