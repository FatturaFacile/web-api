// <copyright file="PurchaseOrderLinePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Purchases.Orders;

namespace FatturaFacile.Api.Purchases;

/// <summary>
/// Reads the "items" array of a purchase order request body; the fields of each line are reported as
/// "items.{index}.{field}".
/// </summary>
public static class PurchaseOrderLinePayload
{
    /// <summary>
    /// Reads the lines of a request body.
    /// </summary>
    /// <param name="reader">The reader collecting the type errors.</param>
    /// <param name="body">The JSON body.</param>
    /// <returns>The optional lines.</returns>
    public static Optional<IReadOnlyList<PurchaseOrderLineInput>?> ReadItems(JsonFieldReader reader, JsonElement body)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return reader.ReadArray(body, "items").Select((item, index) => ReadLine(reader, item, index));
    }

    private static PurchaseOrderLineInput ReadLine(JsonFieldReader reader, JsonElement item, int index)
    {
        var key = "items." + index.ToString(CultureInfo.InvariantCulture);
        return new PurchaseOrderLineInput(
            reader.ReadGuid(item, "product_id", key + ".product_id").Value,
            reader.ReadString(item, "description", key + ".description").Value,
            reader.ReadDecimal(item, "quantity", key + ".quantity").Value,
            reader.ReadDecimal(item, "unit_price", key + ".unit_price").Value,
            reader.ReadDecimal(item, "tax_rate", key + ".tax_rate").Value);
    }
}
