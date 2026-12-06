// <copyright file="CpqQuoteLineReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.BoundedContext.Quotes;

namespace FatturaFacile.Api.SalesBoundedContext;

/// <summary>
/// Reads the "lines" of a CPQ quote: every line is read field by field, with the errors keyed "lines.0.unit_price".
/// </summary>
public static class CpqQuoteLineReader
{
    /// <summary>
    /// Reads the lines of a body.
    /// </summary>
    /// <param name="reader">The field reader that collects the type errors.</param>
    /// <param name="body">The JSON body.</param>
    /// <param name="name">The field name.</param>
    /// <returns>The optional lines.</returns>
    public static Optional<IReadOnlyList<CpqQuoteLineInput>?> Read(JsonFieldReader reader, JsonElement body, string name)
    {
        ArgumentNullException.ThrowIfNull(reader);
        var array = reader.ReadArray(body, name);
        if (!array.HasValue)
        {
            return default;
        }

        if (array.Value is null)
        {
            return new Optional<IReadOnlyList<CpqQuoteLineInput>?>(value: null);
        }

        var lines = new List<CpqQuoteLineInput>(array.Value.Count);
        for (var index = 0; index < array.Value.Count; index++)
        {
            var prefix = name + "." + index.ToString(CultureInfo.InvariantCulture) + ".";
            var line = array.Value[index];
            lines.Add(new CpqQuoteLineInput
            {
                Description = reader.ReadString(line, "description", prefix + "description"),
                Quantity = reader.ReadDecimal(line, "quantity", prefix + "quantity"),
                UnitPrice = reader.ReadDecimal(line, "unit_price", prefix + "unit_price"),
                DiscountPct = reader.ReadDecimal(line, "discount_pct", prefix + "discount_pct"),
                TaxRate = reader.ReadDecimal(line, "tax_rate", prefix + "tax_rate"),
                IsOptional = reader.ReadBoolean(line, "is_optional", prefix + "is_optional"),
                IsSelected = reader.ReadBoolean(line, "is_selected", prefix + "is_selected"),
                IsBundle = reader.ReadBoolean(line, "is_bundle", prefix + "is_bundle"),
            });
        }

        return new Optional<IReadOnlyList<CpqQuoteLineInput>?>(lines);
    }
}
