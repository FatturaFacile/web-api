// <copyright file="ValuationPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Inventory.Valuation;

namespace FatturaFacile.Api.Inventory;

/// <summary>
/// Reads the queries and commands of the valuation endpoints.
/// </summary>
public static class ValuationPayload
{
    /// <summary>
    /// Reads the query of the valuation at a date.
    /// </summary>
    /// <param name="query">The query string as an object.</param>
    /// <param name="reader">The field reader.</param>
    /// <returns>The query.</returns>
    public static GetValuationAtDateQuery AtDate(JsonElement query, JsonFieldReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new GetValuationAtDateQuery
        {
            Date = reader.ReadDate(query, "date"),
            WarehouseId = reader.ReadGuid(query, "warehouse_id"),
            ValuationMethod = reader.ReadString(query, "valuation_method"),
        };
    }

    /// <summary>
    /// Reads the query of the cost layers.
    /// </summary>
    /// <param name="query">The query string as an object.</param>
    /// <param name="reader">The field reader.</param>
    /// <param name="openOnly">Whether only the layers that still hold stock are wanted.</param>
    /// <returns>The query.</returns>
    public static ListCostLayersQuery CostLayers(JsonElement query, JsonFieldReader reader, bool openOnly)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new ListCostLayersQuery
        {
            ItemId = reader.ReadGuid(query, "item_id"),
            WarehouseId = reader.ReadGuid(query, "warehouse_id"),
            LotId = reader.ReadGuid(query, "lot_id"),
            OpenOnly = openOnly,
            PerPage = reader.ReadInt(query, "per_page"),
            Page = reader.ReadInt(query, "page"),
        };
    }

    /// <summary>
    /// Reads the query of the valuation summary.
    /// </summary>
    /// <param name="query">The query string as an object.</param>
    /// <param name="reader">The field reader.</param>
    /// <returns>The query.</returns>
    public static GetValuationSummaryQuery Summary(JsonElement query, JsonFieldReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new GetValuationSummaryQuery
        {
            WarehouseId = reader.ReadGuid(query, "warehouse_id"),
            ValuationMethod = reader.ReadString(query, "valuation_method"),
        };
    }

    /// <summary>
    /// Reads the query of the inventory KPIs.
    /// </summary>
    /// <param name="query">The query string as an object.</param>
    /// <param name="reader">The field reader.</param>
    /// <returns>The query.</returns>
    public static GetInventoryKpisQuery Kpis(JsonElement query, JsonFieldReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new GetInventoryKpisQuery
        {
            From = reader.ReadDate(query, "from"),
            To = reader.ReadDate(query, "to"),
            WarehouseId = reader.ReadGuid(query, "warehouse_id"),
            DeadStockDays = reader.ReadInt(query, "dead_stock_days"),
        };
    }

    /// <summary>
    /// Reads the command that captures a snapshot.
    /// </summary>
    /// <param name="body">The request body.</param>
    /// <param name="reader">The field reader.</param>
    /// <returns>The command.</returns>
    public static CaptureValuationSnapshotCommand Snapshot(JsonElement body, JsonFieldReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new CaptureValuationSnapshotCommand
        {
            StockItemId = reader.ReadGuid(body, "stock_item_id"),
            WarehouseId = reader.ReadGuid(body, "warehouse_id"),
            ValuationMethod = reader.ReadString(body, "valuation_method"),
        };
    }

    /// <summary>
    /// Reads the command that changes the valuation settings of a category.
    /// </summary>
    /// <param name="body">The request body.</param>
    /// <param name="reader">The field reader.</param>
    /// <param name="id">The category.</param>
    /// <returns>The command.</returns>
    public static UpdateValuationCategoryCommand Category(JsonElement body, JsonFieldReader reader, Guid id)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new UpdateValuationCategoryCommand(id)
        {
            ValuationMethod = reader.ReadString(body, "valuation_method"),
            InventoryAccountId = reader.ReadGuid(body, "inventory_account_id"),
            CogsAccountId = reader.ReadGuid(body, "cogs_account_id"),
            PpvAccountId = reader.ReadGuid(body, "ppv_account_id"),
            LandedCostClearingAccountId = reader.ReadGuid(body, "landed_cost_clearing_account_id"),
        };
    }

    /// <summary>
    /// Reads the command that changes the valuation settings of an item.
    /// </summary>
    /// <param name="body">The request body.</param>
    /// <param name="reader">The field reader.</param>
    /// <param name="id">The item.</param>
    /// <returns>The command.</returns>
    public static UpdateValuationItemCommand Item(JsonElement body, JsonFieldReader reader, Guid id)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new UpdateValuationItemCommand(id)
        {
            ValuationMethod = reader.ReadString(body, "valuation_method"),
            StandardCost = reader.ReadDecimal(body, "standard_cost"),
            WeightKg = reader.ReadDecimal(body, "weight_kg"),
            VolumeM3 = reader.ReadDecimal(body, "volume_m3"),
            RevalueOnChange = reader.ReadBoolean(body, "revalue_on_change"),
        };
    }
}
