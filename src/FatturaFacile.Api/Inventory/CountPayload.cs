// <copyright file="CountPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Inventory.Counts;

namespace FatturaFacile.Api.Inventory;

/// <summary>
/// Builds the count session commands from request bodies.
/// </summary>
public static class CountPayload
{
    /// <summary>
    /// Reads the body of a new count session.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="reader">The reader that collects the type errors.</param>
    /// <returns>The command.</returns>
    public static CreateInventoryCountCommand Create(JsonElement body, JsonFieldReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new CreateInventoryCountCommand
        {
            WarehouseId = reader.ReadGuid(body, "warehouse_id"),
            CountType = reader.ReadString(body, "count_type"),
            ScheduledDate = reader.ReadDate(body, "scheduled_date"),
            WarehouseZoneId = reader.ReadGuid(body, "warehouse_zone_id"),
            FreezesStock = reader.ReadBoolean(body, "freezes_stock"),
            BinIds = reader.ReadStringList(body, "bin_ids"),
            IsBlind = reader.ReadBoolean(body, "is_blind"),
            AssignedTo = reader.ReadGuid(body, "assigned_to"),
            Notes = reader.ReadString(body, "notes"),
            EffectiveAt = reader.ReadDate(body, "effective_at"),
        };
    }
}
