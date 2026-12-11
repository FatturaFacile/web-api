// <copyright file="QuantPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Inventory.Quants;

namespace FatturaFacile.Api.Inventory;

/// <summary>
/// Reads the queries of the stock record endpoints.
/// </summary>
public static class QuantPayload
{
    /// <summary>
    /// Reads the query of the stock of a warehouse at a past moment.
    /// </summary>
    /// <param name="query">The query string as an object.</param>
    /// <param name="reader">The field reader.</param>
    /// <returns>The query.</returns>
    public static GetStockBalanceAsOfQuery AsOf(JsonElement query, JsonFieldReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new GetStockBalanceAsOfQuery
        {
            WarehouseId = reader.ReadGuid(query, "warehouse_id"),
            At = reader.ReadDate(query, "at"),
            StockItemId = reader.ReadGuid(query, "stock_item_id"),
        };
    }
}
