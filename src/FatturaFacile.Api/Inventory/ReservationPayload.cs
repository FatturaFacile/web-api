// <copyright file="ReservationPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Inventory.Outbound;
using FatturaFacile.Application.Inventory.Reservations;

namespace FatturaFacile.Api.Inventory;

/// <summary>
/// Reads the JSON bodies of the stock reservation and sales order reservation endpoints.
/// </summary>
public static class ReservationPayload
{
    /// <summary>
    /// Reads the body that reserves stock.
    /// </summary>
    /// <param name="body">The body.</param>
    /// <param name="reader">The field reader.</param>
    /// <returns>The command.</returns>
    public static AllocateStockReservationCommand Allocate(JsonElement body, JsonFieldReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new AllocateStockReservationCommand
        {
            StockItemId = reader.ReadGuid(body, "stock_item_id"),
            WarehouseId = reader.ReadGuid(body, "warehouse_id"),
            Quantity = reader.ReadDecimal(body, "quantity"),
            SourceType = reader.ReadString(body, "source_type"),
            SourceId = reader.ReadGuid(body, "source_id"),
            WarehouseBinId = reader.ReadGuid(body, "warehouse_bin_id"),
            LotId = reader.ReadGuid(body, "lot_id"),
            ExpiresAt = reader.ReadDate(body, "expires_at"),
        };
    }

    /// <summary>
    /// Reads the body that reserves the stock of a sales order.
    /// </summary>
    /// <param name="body">The body.</param>
    /// <param name="reader">The field reader.</param>
    /// <param name="id">The sales order.</param>
    /// <returns>The command.</returns>
    public static ReserveSalesOrderCommand ReserveOrder(JsonElement body, JsonFieldReader reader, Guid id)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new ReserveSalesOrderCommand(id)
        {
            WarehouseId = reader.ReadGuid(body, "warehouse_id"),
            ExpiresAt = reader.ReadDate(body, "expires_at"),
        };
    }
}
