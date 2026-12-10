// <copyright file="AdjustmentPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Inventory.Adjustments;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Api.Inventory;

/// <summary>
/// Builds the inventory adjustment commands from request bodies.
/// </summary>
public static class AdjustmentPayload
{
    /// <summary>
    /// Reads the body of an adjustment creation.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="reader">The reader that collects the type errors.</param>
    /// <returns>The command.</returns>
    public static CreateInventoryAdjustmentCommand Create(JsonElement body, JsonFieldReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);
        var lines = reader.ReadArray(body, "lines");
        return new CreateInventoryAdjustmentCommand
        {
            WarehouseId = reader.ReadGuid(body, "warehouse_id"),
            Reason = reader.ReadString(body, "reason"),
            Notes = reader.ReadString(body, "notes"),
            Lines = lines.HasValue && lines.Value is not null
                ? new Optional<IReadOnlyList<AdjustmentLineInput>?>([.. lines.Value.Select((line, index) => Line(line, index, reader))])
                : default,
        };
    }

    /// <summary>
    /// Reads the body of an approval.
    /// </summary>
    /// <param name="body">The JSON body (may be empty).</param>
    /// <param name="reader">The reader that collects the type errors.</param>
    /// <param name="id">The adjustment.</param>
    /// <returns>The command.</returns>
    public static ApproveInventoryAdjustmentCommand Approve(JsonElement body, JsonFieldReader reader, Guid id)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new ApproveInventoryAdjustmentCommand(id)
        {
            Reason = reader.ReadString(body, "reason"),
            Notes = reader.ReadString(body, "notes"),
            DelegateToUserId = reader.ReadGuid(body, "delegate_to_user_id"),
        };
    }

    /// <summary>
    /// Reads the body of a rejection.
    /// </summary>
    /// <param name="body">The JSON body (may be empty).</param>
    /// <param name="reader">The reader that collects the type errors.</param>
    /// <param name="id">The adjustment.</param>
    /// <returns>The command.</returns>
    public static RejectInventoryAdjustmentCommand Reject(JsonElement body, JsonFieldReader reader, Guid id)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new RejectInventoryAdjustmentCommand(id)
        {
            Reason = reader.ReadString(body, "reason"),
            Notes = reader.ReadString(body, "notes"),
            DelegateToUserId = reader.ReadGuid(body, "delegate_to_user_id"),
        };
    }

    private static AdjustmentLineInput Line(JsonElement element, int index, JsonFieldReader reader)
    {
        var prefix = "lines." + index.ToString(CultureInfo.InvariantCulture) + ".";
        return new AdjustmentLineInput(
            reader.ReadGuid(element, "stock_item_id", prefix + "stock_item_id"),
            reader.ReadGuid(element, "warehouse_bin_id", prefix + "warehouse_bin_id"),
            reader.ReadDecimal(element, "quantity_delta", prefix + "quantity_delta"),
            reader.ReadDecimal(element, "unit_cost", prefix + "unit_cost"),
            reader.ReadGuid(element, "lot_id", prefix + "lot_id"));
    }
}
