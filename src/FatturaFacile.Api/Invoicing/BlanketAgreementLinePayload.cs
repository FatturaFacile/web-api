// <copyright file="BlanketAgreementLinePayload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.BlanketAgreements;

namespace FatturaFacile.Api.Invoicing;

/// <summary>
/// Reads the "lines" array of a blanket agreement request body; the fields of each line are reported as "lines.{index}.{field}".
/// </summary>
public static class BlanketAgreementLinePayload
{
    /// <summary>
    /// Reads the lines of a request body.
    /// </summary>
    /// <param name="reader">The reader collecting the type errors.</param>
    /// <param name="body">The JSON body.</param>
    /// <returns>The optional lines.</returns>
    public static Optional<IReadOnlyList<BlanketAgreementLineInput>?> ReadLines(JsonFieldReader reader, JsonElement body)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return reader.ReadArray(body, "lines").Select((line, index) => ReadLine(reader, line, index));
    }

    private static BlanketAgreementLineInput ReadLine(JsonFieldReader reader, JsonElement line, int index)
    {
        var key = "lines." + index.ToString(CultureInfo.InvariantCulture);
        var schedule = reader.ReadStructure(line, "delivery_schedule", key + ".delivery_schedule").Value;
        return new BlanketAgreementLineInput(
            reader.ReadGuid(line, "product_id", key + ".product_id").Value,
            reader.ReadString(line, "description", key + ".description").Value,
            reader.ReadString(line, "unit_of_measure", key + ".unit_of_measure").Value,
            reader.ReadDecimal(line, "target_quantity", key + ".target_quantity").Value,
            reader.ReadDecimal(line, "unit_price", key + ".unit_price").Value,
            reader.ReadDecimal(line, "discount_percent", key + ".discount_percent").Value,
            reader.ReadDecimal(line, "tax_rate", key + ".tax_rate").Value,
            reader.ReadDecimal(line, "target_amount", key + ".target_amount").Value,
            schedule?.GetRawText());
    }
}
