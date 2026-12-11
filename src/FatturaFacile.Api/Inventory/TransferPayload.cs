// <copyright file="TransferPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Inventory.Movements;

namespace FatturaFacile.Api.Inventory;

/// <summary>
/// Reads the body of a stock transfer.
/// </summary>
public static class TransferPayload
{
    /// <summary>
    /// Reads the body of a transfer.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="reader">The reader that collects the type errors.</param>
    /// <returns>The command.</returns>
    public static TransferStockCommand Create(JsonElement body, JsonFieldReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new TransferStockCommand
        {
            StockItemId = reader.ReadGuid(body, "stock_item_id"),
            WarehouseId = reader.ReadGuid(body, "warehouse_id"),
            Quantity = reader.ReadDecimal(body, "quantity"),
            MovementType = reader.ReadString(body, "movement_type"),
            SourceBinId = reader.ReadGuid(body, "source_bin_id"),
            DestinationBinId = reader.ReadGuid(body, "destination_bin_id"),
            StockLotId = reader.ReadGuid(body, "stock_lot_id"),
            StockSerialNumberId = reader.ReadGuid(body, "stock_serial_number_id"),
            UnitCost = reader.ReadDecimal(body, "unit_cost"),
            ReferenceType = reader.ReadString(body, "reference_type"),
            ReferenceId = reader.ReadGuid(body, "reference_id"),
            Notes = reader.ReadString(body, "notes"),
        };
    }
}
