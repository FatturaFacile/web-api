// <copyright file="SalesOrderJson.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Sales.Orders;

/// <summary>
/// Serializes a sales order the way the API of the orders exposes it (snake_case names), for the callers that hand the
/// order over as a JSON document.
/// </summary>
public static class SalesOrderJson
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        DictionaryKeyPolicy = null,
    };

    /// <summary>
    /// Serializes an order to a JSON document.
    /// </summary>
    /// <param name="order">The order.</param>
    /// <returns>The JSON document.</returns>
    public static JsonElement ToElement(SalesOrderDto order)
    {
        ArgumentNullException.ThrowIfNull(order);
        return JsonSerializer.SerializeToElement(order, Options);
    }
}
