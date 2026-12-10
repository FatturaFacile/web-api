// <copyright file="BookPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Inventory.Book;

namespace FatturaFacile.Api.Inventory;

/// <summary>
/// Builds the inventory book commands from the query string and the request bodies.
/// </summary>
public static class BookPayload
{
    /// <summary>
    /// Reads the query of the inventory book.
    /// </summary>
    /// <param name="query">The query string as a JSON object.</param>
    /// <param name="reader">The reader that collects the type errors.</param>
    /// <returns>The query.</returns>
    public static GetInventoryBookQuery Show(JsonElement query, JsonFieldReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new GetInventoryBookQuery
        {
            Year = reader.ReadInt(query, "year"),
            AsOf = reader.ReadDateOnly(query, "as_of"),
            WarehouseId = reader.ReadGuid(query, "warehouse_id"),
            Format = reader.ReadString(query, "format"),
            RequireClosed = reader.ReadBoolean(query, "require_closed"),
        };
    }

    /// <summary>
    /// Reads the body of an inventory book export.
    /// </summary>
    /// <param name="body">The JSON body.</param>
    /// <param name="reader">The reader that collects the type errors.</param>
    /// <returns>The command.</returns>
    public static CreateInventoryBookExportCommand Export(JsonElement body, JsonFieldReader reader)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new CreateInventoryBookExportCommand
        {
            Year = reader.ReadInt(body, "year"),
            AsOf = reader.ReadDateOnly(body, "as_of"),
            WarehouseId = reader.ReadGuid(body, "warehouse_id"),
            Format = reader.ReadString(body, "format"),
            RequireClosed = reader.ReadBoolean(body, "require_closed"),
        };
    }
}
