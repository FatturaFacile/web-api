// <copyright file="QuoteLinePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.Quotes;

namespace FatturaFacile.Api.Sales;

/// <summary>
/// Reads the "items" array of a quote request body; the fields of each line are reported as "items.{index}.{field}".
/// </summary>
public static class QuoteLinePayload
{
    /// <summary>
    /// Reads the lines of a request body.
    /// </summary>
    /// <param name="reader">The reader collecting the type errors.</param>
    /// <param name="body">The JSON body.</param>
    /// <returns>The optional lines.</returns>
    public static Optional<IReadOnlyList<QuoteLineInput>?> ReadItems(JsonFieldReader reader, JsonElement body)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return reader.ReadArray(body, "items").Select((item, index) => ReadLine(reader, item, index));
    }

    private static QuoteLineInput ReadLine(JsonFieldReader reader, JsonElement item, int index)
    {
        var key = "items." + index.ToString(CultureInfo.InvariantCulture);
        return new QuoteLineInput(
            reader.ReadGuid(item, "product_id", key + ".product_id").Value,
            reader.ReadString(item, "description", key + ".description").Value,
            reader.ReadDecimal(item, "quantity", key + ".quantity").Value,
            reader.ReadDecimal(item, "unit_price", key + ".unit_price").Value,
            reader.ReadDecimal(item, "tax_rate", key + ".tax_rate").Value,
            reader.ReadDecimal(item, "discount_percentage", key + ".discount_percentage").Value,
            reader.ReadDecimal(item, "cost_price", key + ".cost_price").Value,
            reader.ReadDecimal(item, "labor_cost", key + ".labor_cost").Value,
            reader.ReadStructure(item, "configuration_snapshot", key + ".configuration_snapshot").Value,
            reader.ReadBoolean(item, "is_optional", key + ".is_optional").Value,
            reader.ReadBoolean(item, "is_selected", key + ".is_selected").Value);
    }
}
