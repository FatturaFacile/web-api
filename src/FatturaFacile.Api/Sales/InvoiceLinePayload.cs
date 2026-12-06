// <copyright file="InvoiceLinePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.Invoices;

namespace FatturaFacile.Api.Sales;

/// <summary>
/// Reads the "items" array of an invoice request body; the fields of each line are reported as "items.{index}.{field}".
/// </summary>
public static class InvoiceLinePayload
{
    /// <summary>
    /// Reads the lines of a request body.
    /// </summary>
    /// <param name="reader">The reader collecting the type errors.</param>
    /// <param name="body">The JSON body.</param>
    /// <returns>The optional lines.</returns>
    public static Optional<IReadOnlyList<InvoiceLineInput>?> ReadItems(JsonFieldReader reader, JsonElement body)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return reader.ReadArray(body, "items").Select((item, index) => ReadLine(reader, item, index));
    }

    private static InvoiceLineInput ReadLine(JsonFieldReader reader, JsonElement item, int index)
    {
        var key = "items." + index.ToString(CultureInfo.InvariantCulture);
        return new InvoiceLineInput(
            reader.ReadGuid(item, "product_id", key + ".product_id").Value,
            reader.ReadString(item, "description", key + ".description").Value,
            reader.ReadDecimal(item, "quantity", key + ".quantity").Value,
            reader.ReadDecimal(item, "unit_price", key + ".unit_price").Value,
            reader.ReadDecimal(item, "tax_rate", key + ".tax_rate").Value,
            reader.ReadDecimal(item, "discount_percentage", key + ".discount_percentage").Value,
            reader.ReadString(item, "taric_code", key + ".taric_code").Value,
            reader.ReadString(item, "country_of_origin", key + ".country_of_origin").Value,
            reader.ReadString(item, "origin_type", key + ".origin_type").Value,
            reader.ReadString(item, "made_in_label", key + ".made_in_label").Value,
            reader.ReadDateOnly(item, "competence_start_date", key + ".competence_start_date").Value,
            reader.ReadDateOnly(item, "competence_end_date", key + ".competence_end_date").Value);
    }
}
