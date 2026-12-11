// <copyright file="ReorderRulePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Inventory.Replenishment;

namespace FatturaFacile.Api.Inventory;

/// <summary>
/// Reads the JSON bodies of the reorder rule endpoints.
/// </summary>
public static class ReorderRulePayload
{
    /// <summary>
    /// Reads the body that creates a reorder rule.
    /// </summary>
    /// <param name="body">The body.</param>
    /// <param name="reader">The field reader.</param>
    /// <returns>The command.</returns>
    public static CreateReorderRuleCommand Create(JsonElement body, JsonFieldReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new CreateReorderRuleCommand
        {
            WarehouseId = reader.ReadGuid(body, "warehouse_id"),
            StockItemId = reader.ReadGuid(body, "stock_item_id"),
            MinStockLevel = reader.ReadDecimal(body, "min_stock_level"),
            ReorderPoint = reader.ReadDecimal(body, "reorder_point"),
            MaxStockLevel = reader.ReadDecimal(body, "max_stock_level"),
            EconomicOrderQuantity = reader.ReadDecimal(body, "economic_order_quantity"),
            LeadTimeDays = reader.ReadInt(body, "lead_time_days"),
            PreferredSupplierId = reader.ReadGuid(body, "preferred_supplier_id"),
            AutoTriggerRequisition = reader.ReadBoolean(body, "auto_trigger_requisition"),
        };
    }

    /// <summary>
    /// Reads the body that changes a reorder rule.
    /// </summary>
    /// <param name="body">The body.</param>
    /// <param name="reader">The field reader.</param>
    /// <param name="id">The rule.</param>
    /// <returns>The command.</returns>
    public static UpdateReorderRuleCommand Update(JsonElement body, JsonFieldReader reader, Guid id)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new UpdateReorderRuleCommand(id)
        {
            WarehouseId = reader.ReadGuid(body, "warehouse_id"),
            StockItemId = reader.ReadGuid(body, "stock_item_id"),
            MinStockLevel = reader.ReadDecimal(body, "min_stock_level"),
            ReorderPoint = reader.ReadDecimal(body, "reorder_point"),
            MaxStockLevel = reader.ReadDecimal(body, "max_stock_level"),
            EconomicOrderQuantity = reader.ReadDecimal(body, "economic_order_quantity"),
            LeadTimeDays = reader.ReadInt(body, "lead_time_days"),
            PreferredSupplierId = reader.ReadGuid(body, "preferred_supplier_id"),
            AutoTriggerRequisition = reader.ReadBoolean(body, "auto_trigger_requisition"),
        };
    }
}
