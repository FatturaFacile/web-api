// <copyright file="EcommerceOrderStatusMap.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Ecommerce.Common;
using FatturaFacile.Domain.Ecommerce;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Ecommerce.Sync;

/// <summary>
/// Chooses the status of the sales order that matches the status of a shop order.
/// </summary>
public static class EcommerceOrderStatusMap
{
    private static readonly string[] ManualStatuses =
    [
        SalesOrderStatus.Draft,
        SalesOrderStatus.Confirmed,
        SalesOrderStatus.InProduction,
        SalesOrderStatus.Shipped,
        SalesOrderStatus.Completed,
        SalesOrderStatus.Cancelled,
    ];

    /// <summary>
    /// Gets the status of the sales order: the status map of the channel (remote status to ERP status) wins over the
    /// default of the canonical status.
    /// </summary>
    /// <param name="settings">The settings of the channel.</param>
    /// <param name="order">The shop order.</param>
    /// <returns>The status.</returns>
    public static string LocalStatus(IReadOnlyDictionary<string, JsonElement> settings, RemoteOrder order)
    {
        ArgumentNullException.ThrowIfNull(settings);
        ArgumentNullException.ThrowIfNull(order);
        return Custom(settings, order.Status) ?? order.CanonicalStatus switch
        {
            CanonicalOrderStatuses.Processing => SalesOrderStatus.Confirmed,
            CanonicalOrderStatuses.Completed => SalesOrderStatus.Completed,
            CanonicalOrderStatuses.Cancelled => SalesOrderStatus.Cancelled,
            _ => SalesOrderStatus.Draft,
        };
    }

    private static string? Custom(IReadOnlyDictionary<string, JsonElement> settings, string remoteStatus)
    {
        if (!settings.TryGetValue("order_status_map", out var map) || map.ValueKind != JsonValueKind.Object)
        {
            return null;
        }

        if (!map.TryGetProperty(remoteStatus, out var custom) || custom.ValueKind != JsonValueKind.String)
        {
            return null;
        }

        var status = custom.GetString();
        return ManualStatuses.Contains(status, StringComparer.Ordinal) ? status : null;
    }
}
