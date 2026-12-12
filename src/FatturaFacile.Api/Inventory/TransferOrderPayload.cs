// <copyright file="TransferOrderPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Inventory.Transfers;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Api.Inventory;

/// <summary>
/// Reads the bodies of the transfer order routes.
/// </summary>
public static class TransferOrderPayload
{
    /// <summary>
    /// Reads the body of a new transfer order.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="reader">The reader that collects the type errors.</param>
    /// <returns>The command.</returns>
    public static CreateTransferOrderCommand Create(JsonElement body, JsonFieldReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);
        var lines = reader.ReadArray(body, "lines");
        return new CreateTransferOrderCommand
        {
            SourceWarehouseId = reader.ReadGuid(body, "source_warehouse_id"),
            DestinationWarehouseId = reader.ReadGuid(body, "destination_warehouse_id"),
            RequestedDate = reader.ReadDateOnly(body, "requested_date"),
            Notes = reader.ReadString(body, "notes"),
            Lines = lines.HasValue && lines.Value is not null
                ? new Optional<IReadOnlyList<TransferOrderLineInput>?>([.. lines.Value.Select((line, index) => Line(line, index, reader))])
                : default,
        };
    }

    /// <summary>
    /// Reads the body of a receipt.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="reader">The reader that collects the type errors.</param>
    /// <param name="id">The order.</param>
    /// <returns>The command.</returns>
    public static ReceiveTransferOrderCommand Receive(JsonElement body, JsonFieldReader reader, Guid id)
    {
        ArgumentNullException.ThrowIfNull(reader);
        var lines = reader.ReadArray(body, "lines");
        return new ReceiveTransferOrderCommand(id)
        {
            Final = reader.ReadBoolean(body, "final"),
            Lines = lines.HasValue && lines.Value is not null
                ? new Optional<IReadOnlyList<TransferReceiptLineInput>?>([.. lines.Value.Select((line, index) => Receipt(line, index, reader))])
                : default,
        };
    }

    private static TransferOrderLineInput Line(JsonElement element, int index, JsonFieldReader reader)
    {
        var prefix = "lines." + index.ToString(CultureInfo.InvariantCulture) + ".";
        return new TransferOrderLineInput(
            reader.ReadGuid(element, "stock_item_id", prefix + "stock_item_id"),
            reader.ReadGuid(element, "lot_id", prefix + "lot_id"),
            reader.ReadDecimal(element, "quantity", prefix + "quantity"));
    }

    private static TransferReceiptLineInput Receipt(JsonElement element, int index, JsonFieldReader reader)
    {
        var prefix = "lines." + index.ToString(CultureInfo.InvariantCulture) + ".";
        return new TransferReceiptLineInput(
            reader.ReadGuid(element, "line_id", prefix + "line_id"),
            reader.ReadDecimal(element, "quantity", prefix + "quantity"),
            reader.ReadDecimal(element, "damaged_qty", prefix + "damaged_qty"),
            reader.ReadString(element, "discrepancy_reason", prefix + "discrepancy_reason"),
            reader.ReadGuid(element, "destination_bin_id", prefix + "destination_bin_id"));
    }
}
