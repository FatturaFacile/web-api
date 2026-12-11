// <copyright file="UsageEventGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.SubscriptionBilling;

namespace FatturaFacile.Application.SubscriptionBilling.Usage;

/// <summary>
/// The columns of the usage grid.
/// </summary>
public static class UsageEventGridColumns
{
    /// <summary>Gets the columns a client can sort, filter and group by.</summary>
    public static GridColumnMap<UsageEvent> Map { get; } = new GridColumnMap<UsageEvent>()
        .Add("id", e => e.Id)
        .Add("subscription_id", e => e.SubscriptionId)
        .Add("subscription_item_id", e => e.SubscriptionItemId)
        .Add("metric_code", e => e.MetricCode)
        .Add("quantity", e => e.Quantity)
        .Add("event_timestamp", e => e.EventTimestamp)
        .Add("is_processed", e => e.IsProcessed)
        .Add("created_at", e => e.CreatedAt);
}
