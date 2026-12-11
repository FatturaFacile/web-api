// <copyright file="PeriodPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Inventory.Periods;

namespace FatturaFacile.Api.Inventory;

/// <summary>
/// Reads the JSON bodies of the inventory period closing endpoints.
/// </summary>
public static class PeriodPayload
{
    /// <summary>
    /// Reads the body that closes a period.
    /// </summary>
    /// <param name="body">The body.</param>
    /// <param name="reader">The field reader.</param>
    /// <returns>The command.</returns>
    public static ClosePeriodCommand Close(JsonElement body, JsonFieldReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new ClosePeriodCommand
        {
            Period = reader.ReadString(body, "period"),
            WarehouseId = reader.ReadGuid(body, "warehouse_id"),
        };
    }

    /// <summary>
    /// Reads the body that reopens a period.
    /// </summary>
    /// <param name="body">The body.</param>
    /// <param name="reader">The field reader.</param>
    /// <param name="id">The closing to reopen.</param>
    /// <returns>The command.</returns>
    public static ReopenInventoryPeriodCommand Reopen(JsonElement body, JsonFieldReader reader, Guid id)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new ReopenInventoryPeriodCommand(id) { Reason = reader.ReadString(body, "reason") };
    }
}
