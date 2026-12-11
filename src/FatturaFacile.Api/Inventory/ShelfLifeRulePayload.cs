// <copyright file="ShelfLifeRulePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Inventory.ShelfLife;

namespace FatturaFacile.Api.Inventory;

/// <summary>
/// Reads the JSON bodies of the shelf-life rule endpoints.
/// </summary>
public static class ShelfLifeRulePayload
{
    /// <summary>
    /// Reads the body that creates a shelf-life rule.
    /// </summary>
    /// <param name="body">The body.</param>
    /// <param name="reader">The field reader.</param>
    /// <returns>The command.</returns>
    public static CreateShelfLifeRuleCommand Create(JsonElement body, JsonFieldReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new CreateShelfLifeRuleCommand
        {
            CustomerId = reader.ReadGuid(body, "customer_id"),
            SalesChannel = reader.ReadString(body, "sales_channel"),
            StockItemId = reader.ReadGuid(body, "stock_item_id"),
            StockItemCategoryId = reader.ReadGuid(body, "stock_item_category_id"),
            MinResidualDays = reader.ReadInt(body, "min_residual_days"),
            MinResidualPercent = reader.ReadDecimal(body, "min_residual_percent"),
            EnforcementMode = reader.ReadString(body, "enforcement_mode"),
            ReferenceDateType = reader.ReadString(body, "reference_date_type"),
            Priority = reader.ReadInt(body, "priority"),
            IsActive = reader.ReadBoolean(body, "is_active"),
            Notes = reader.ReadString(body, "notes"),
        };
    }

    /// <summary>
    /// Reads the body that changes a shelf-life rule.
    /// </summary>
    /// <param name="body">The body.</param>
    /// <param name="reader">The field reader.</param>
    /// <param name="id">The rule.</param>
    /// <returns>The command.</returns>
    public static UpdateShelfLifeRuleCommand Update(JsonElement body, JsonFieldReader reader, Guid id)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new UpdateShelfLifeRuleCommand(id)
        {
            CustomerId = reader.ReadGuid(body, "customer_id"),
            SalesChannel = reader.ReadString(body, "sales_channel"),
            StockItemId = reader.ReadGuid(body, "stock_item_id"),
            StockItemCategoryId = reader.ReadGuid(body, "stock_item_category_id"),
            MinResidualDays = reader.ReadInt(body, "min_residual_days"),
            MinResidualPercent = reader.ReadDecimal(body, "min_residual_percent"),
            EnforcementMode = reader.ReadString(body, "enforcement_mode"),
            ReferenceDateType = reader.ReadString(body, "reference_date_type"),
            Priority = reader.ReadInt(body, "priority"),
            IsActive = reader.ReadBoolean(body, "is_active"),
            Notes = reader.ReadString(body, "notes"),
        };
    }
}
