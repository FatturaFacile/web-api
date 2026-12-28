// <copyright file="RetailSyncPayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>Stores an offline sale as the till sent it.</summary>
public static class RetailSyncPayload
{
    private static readonly JsonSerializerOptions Storage = new(JsonSerializerDefaults.Web);

    /// <summary>Writes a sale.</summary>
    /// <param name="sale">The sale.</param>
    /// <returns>The JSON.</returns>
    public static string Write(RetailSaleInput sale) => JsonSerializer.Serialize(sale, Storage);

    /// <summary>Reads a sale back.</summary>
    /// <param name="json">The JSON.</param>
    /// <returns>The sale.</returns>
    public static RetailSaleInput Read(string json) => JsonSerializer.Deserialize<RetailSaleInput>(json, Storage)!;

    /// <summary>Reads the JSON as it is.</summary>
    /// <param name="json">The JSON.</param>
    /// <returns>The element.</returns>
    public static JsonElement Element(string json) => JsonSerializer.Deserialize<JsonElement>(json, Storage);
}
