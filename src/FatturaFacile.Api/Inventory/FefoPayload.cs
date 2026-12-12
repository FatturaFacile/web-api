// <copyright file="FefoPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Inventory.ShelfLife;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Api.Inventory;

/// <summary>
/// Reads the body of the first-expired-first-out allocation.
/// </summary>
public static class FefoPayload
{
    /// <summary>
    /// Reads the body of an allocation.
    /// </summary>
    /// <param name="body">The body.</param>
    /// <param name="reader">The reader that collects the type errors.</param>
    /// <returns>The command.</returns>
    public static AllocateFefoCommand Allocate(JsonElement body, JsonFieldReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);
        var items = reader.ReadArray(body, "items");
        return new AllocateFefoCommand
        {
            WarehouseId = reader.ReadGuid(body, "warehouse_id"),
            Mode = reader.ReadString(body, "mode"),
            SalesOrderId = reader.ReadGuid(body, "sales_order_id"),
            PickListId = reader.ReadGuid(body, "pick_list_id"),
            CustomerId = reader.ReadGuid(body, "customer_id"),
            SalesChannel = reader.ReadString(body, "sales_channel"),
            ReferenceDate = reader.ReadDateOnly(body, "reference_date"),
            AssignedPickerUserId = reader.ReadGuid(body, "assigned_picker_user_id"),
            Items = items.Value is null
                ? default
                : new Optional<IReadOnlyList<FefoItemInput>?>([.. items.Value.Select((item, index) => Item(item, index, reader))]),
        };
    }

    private static FefoItemInput Item(JsonElement element, int index, JsonFieldReader reader)
    {
        var prefix = "items." + index.ToString(CultureInfo.InvariantCulture) + ".";
        return new FefoItemInput(
            reader.ReadGuid(element, "stock_item_id", prefix + "stock_item_id"),
            reader.ReadDecimal(element, "quantity", prefix + "quantity"));
    }
}
