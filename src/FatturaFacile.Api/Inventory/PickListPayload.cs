// <copyright file="PickListPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Inventory.Picking;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Api.Inventory;

/// <summary>
/// Reads the JSON bodies of the pick list endpoints.
/// </summary>
public static class PickListPayload
{
    /// <summary>
    /// Reads the body that generates a pick list.
    /// </summary>
    /// <param name="body">The body.</param>
    /// <param name="reader">The field reader.</param>
    /// <returns>The command.</returns>
    public static GeneratePickListCommand Generate(JsonElement body, JsonFieldReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);
        var items = reader.ReadArray(body, "items");
        return new GeneratePickListCommand
        {
            WarehouseId = reader.ReadGuid(body, "warehouse_id"),
            AssignedPickerUserId = reader.ReadGuid(body, "assigned_picker_user_id"),
            OriginDocumentType = reader.ReadString(body, "origin_document_type"),
            OriginDocumentId = reader.ReadGuid(body, "origin_document_id"),
            Items = items.HasValue && items.Value is not null
                ? new Optional<IReadOnlyList<PickRequestInput>?>([.. items.Value.Select((item, index) => Request(item, index, reader))])
                : default,
        };
    }

    /// <summary>
    /// Reads the body that confirms a pick line.
    /// </summary>
    /// <param name="body">The body.</param>
    /// <param name="reader">The field reader.</param>
    /// <param name="listId">The pick list.</param>
    /// <param name="lineId">The line.</param>
    /// <returns>The command.</returns>
    public static ConfirmPickLineCommand Confirm(JsonElement body, JsonFieldReader reader, Guid listId, Guid lineId)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new ConfirmPickLineCommand(listId, lineId)
        {
            Quantity = reader.ReadDecimal(body, "quantity"),
            DestinationBinId = reader.ReadGuid(body, "destination_bin_id"),
        };
    }

    private static PickRequestInput Request(JsonElement element, int index, JsonFieldReader reader)
    {
        var prefix = "items." + index.ToString(CultureInfo.InvariantCulture) + ".";
        return new PickRequestInput(
            reader.ReadGuid(element, "stock_item_id", prefix + "stock_item_id"),
            reader.ReadDecimal(element, "quantity", prefix + "quantity"),
            reader.ReadGuid(element, "lot_id", prefix + "lot_id"),
            reader.ReadGuid(element, "reservation_id", prefix + "reservation_id"));
    }
}
