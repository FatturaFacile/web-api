// <copyright file="EcommerceChannelGridColumns.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Ecommerce;

namespace FatturaFacile.Application.Ecommerce.Channels;

/// <summary>
/// The columns of the channels grid.
/// </summary>
public static class EcommerceChannelGridColumns
{
    /// <summary>Gets the status shown for an active channel.</summary>
    public const string Active = "active";

    /// <summary>Gets the status shown for an inactive channel.</summary>
    public const string Inactive = "inactive";

    /// <summary>Gets the columns a client can sort, filter and group by.</summary>
    public static GridColumnMap<EcommerceChannel> Map { get; } = new GridColumnMap<EcommerceChannel>()
        .Add("id", c => c.Id)
        .Add("name", c => c.Name)
        .Add("driver", c => c.Driver)
        .Add("api_url", c => c.ApiUrl)
        .Add("is_active", c => c.IsActive)
        .Add("sync_stock_enabled", c => c.SyncStockEnabled)
        .Add("sync_orders_enabled", c => c.SyncOrdersEnabled)
        .Add("last_sync_at", c => c.LastSyncAt)
        .Add("created_at", c => c.CreatedAt)
        .Add("status", c => c.IsActive ? Active : Inactive);
}
