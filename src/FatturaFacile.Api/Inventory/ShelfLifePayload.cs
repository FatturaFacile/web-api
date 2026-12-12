// <copyright file="ShelfLifePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Inventory.ShelfLife;

namespace FatturaFacile.Api.Inventory;

/// <summary>
/// Reads the queries and bodies of the shelf-life routes.
/// </summary>
public static class ShelfLifePayload
{
    private static readonly JsonElement EmptyObject = JsonElement.Parse("{}");

    /// <summary>
    /// Reads the filters of the dashboard from the query string.
    /// </summary>
    /// <param name="query">The query string.</param>
    /// <returns>The filters.</returns>
    public static ShelfLifeFilter Filter(IQueryCollection query)
    {
        ArgumentNullException.ThrowIfNull(query);
        return new ShelfLifeFilter(
            InventoryQuery.Text(query, "traffic_light"),
            InventoryQuery.Uuid(query, "warehouse_id").Value,
            InventoryQuery.Uuid(query, "stock_item_id").Value,
            InventoryQuery.Text(query, "status"),
            InventoryQuery.Text(query, "search"));
    }

    /// <summary>
    /// Reads the filters of the override log from the query string.
    /// </summary>
    /// <param name="query">The query string as a JSON object of text values.</param>
    /// <param name="reader">The reader that collects the type errors.</param>
    /// <param name="grid">The grid request.</param>
    /// <returns>The query.</returns>
    public static ListAllocationOverrideLogsQuery OverrideLogs(JsonElement query, JsonFieldReader reader, GridRequest grid)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new ListAllocationOverrideLogsQuery(grid)
        {
            From = reader.ReadDateOnly(query, "from"),
            To = reader.ReadDateOnly(query, "to"),
            StockItemId = reader.ReadGuid(query, "stock_item_id"),
            OverrideReasonCode = reader.ReadString(query, "override_reason_code"),
            ViolationType = reader.ReadString(query, "violation_type"),
            AuthorizedByUserId = reader.ReadGuid(query, "authorized_by_user_id"),
            SalesOrderId = reader.ReadGuid(query, "sales_order_id"),
            PickListId = reader.ReadGuid(query, "pick_list_id"),
        };
    }

    /// <summary>
    /// Reads the optional body of a quarantine sweep.
    /// </summary>
    /// <param name="body">The JSON body, if the client sent one.</param>
    /// <param name="reader">The reader that collects the type errors.</param>
    /// <returns>The command.</returns>
    public static RunQuarantineCheckCommand Quarantine(JsonElement? body, JsonFieldReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);
        var source = body is { ValueKind: JsonValueKind.Object } sent ? sent : EmptyObject;
        return new RunQuarantineCheckCommand { AsOfDate = reader.ReadDateOnly(source, "as_of_date") };
    }
}
