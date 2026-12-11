// <copyright file="PutawayPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Inventory.Putaway;

namespace FatturaFacile.Api.Inventory;

/// <summary>
/// Reads the JSON bodies of the putaway endpoints.
/// </summary>
public static class PutawayPayload
{
    /// <summary>
    /// Reads the body that creates a putaway rule.
    /// </summary>
    /// <param name="body">The body.</param>
    /// <param name="reader">The field reader.</param>
    /// <returns>The command.</returns>
    public static CreatePutawayRuleCommand CreateRule(JsonElement body, JsonFieldReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new CreatePutawayRuleCommand
        {
            WarehouseId = reader.ReadGuid(body, "warehouse_id"),
            StockItemId = reader.ReadGuid(body, "stock_item_id"),
            CategoryId = reader.ReadGuid(body, "category_id"),
            TargetZoneId = reader.ReadGuid(body, "target_zone_id"),
            TargetBinId = reader.ReadGuid(body, "target_bin_id"),
            BinType = reader.ReadString(body, "bin_type"),
            AbcClass = reader.ReadString(body, "abc_class"),
            TemperatureControl = reader.ReadString(body, "temperature_control"),
            PackagingUnit = reader.ReadString(body, "packaging_unit"),
            Strategy = reader.ReadString(body, "strategy"),
            Priority = reader.ReadInt(body, "priority"),
            IsActive = reader.ReadBoolean(body, "is_active"),
        };
    }

    /// <summary>
    /// Reads the body that changes a putaway rule.
    /// </summary>
    /// <param name="body">The body.</param>
    /// <param name="reader">The field reader.</param>
    /// <param name="id">The rule.</param>
    /// <returns>The command.</returns>
    public static UpdatePutawayRuleCommand UpdateRule(JsonElement body, JsonFieldReader reader, Guid id)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new UpdatePutawayRuleCommand(id)
        {
            WarehouseId = reader.ReadGuid(body, "warehouse_id"),
            StockItemId = reader.ReadGuid(body, "stock_item_id"),
            CategoryId = reader.ReadGuid(body, "category_id"),
            TargetZoneId = reader.ReadGuid(body, "target_zone_id"),
            TargetBinId = reader.ReadGuid(body, "target_bin_id"),
            BinType = reader.ReadString(body, "bin_type"),
            AbcClass = reader.ReadString(body, "abc_class"),
            TemperatureControl = reader.ReadString(body, "temperature_control"),
            PackagingUnit = reader.ReadString(body, "packaging_unit"),
            Strategy = reader.ReadString(body, "strategy"),
            Priority = reader.ReadInt(body, "priority"),
            IsActive = reader.ReadBoolean(body, "is_active"),
        };
    }

    /// <summary>
    /// Reads the body that asks for putaway suggestions.
    /// </summary>
    /// <param name="body">The body.</param>
    /// <param name="reader">The field reader.</param>
    /// <returns>The query.</returns>
    public static SuggestPutawayQuery Suggest(JsonElement body, JsonFieldReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new SuggestPutawayQuery
        {
            WarehouseId = reader.ReadGuid(body, "warehouse_id"),
            StockItemId = reader.ReadGuid(body, "stock_item_id"),
            LotId = reader.ReadGuid(body, "lot_id"),
            Quantity = reader.ReadDecimal(body, "quantity"),
            Limit = reader.ReadInt(body, "limit"),
            TemperatureControl = reader.ReadString(body, "temperature_control"),
            PackagingUnit = reader.ReadString(body, "packaging_unit"),
            AbcClass = reader.ReadString(body, "abc_class"),
            SourceBinId = reader.ReadGuid(body, "source_bin_id"),
            DestinationBinId = reader.ReadGuid(body, "destination_bin_id"),
        };
    }

    /// <summary>
    /// Reads the body that puts stock away.
    /// </summary>
    /// <param name="body">The body.</param>
    /// <param name="reader">The field reader.</param>
    /// <returns>The command.</returns>
    public static ExecutePutawayCommand Execute(JsonElement body, JsonFieldReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new ExecutePutawayCommand
        {
            SourceBinId = reader.ReadGuid(body, "source_bin_id"),
            DestinationBinId = reader.ReadGuid(body, "destination_bin_id"),
            StockItemId = reader.ReadGuid(body, "stock_item_id"),
            LotId = reader.ReadGuid(body, "lot_id"),
            Quantity = reader.ReadDecimal(body, "quantity"),
            WarehouseId = reader.ReadGuid(body, "warehouse_id"),
            TemperatureControl = reader.ReadString(body, "temperature_control"),
            PackagingUnit = reader.ReadString(body, "packaging_unit"),
            AbcClass = reader.ReadString(body, "abc_class"),
            Limit = reader.ReadInt(body, "limit"),
        };
    }
}
