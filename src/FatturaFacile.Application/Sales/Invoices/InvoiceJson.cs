// <copyright file="InvoiceJson.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// Serializes an invoice the way the API of the invoices exposes it (snake_case names), for the callers that hand the
/// invoice over as a JSON document (the quote conversion gateway).
/// </summary>
public static class InvoiceJson
{
    private static readonly JsonSerializerOptions Options = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        DictionaryKeyPolicy = null,
    };

    /// <summary>
    /// Serializes an invoice to a JSON document.
    /// </summary>
    /// <param name="invoice">The invoice.</param>
    /// <returns>The JSON document.</returns>
    public static JsonElement ToElement(InvoiceDto invoice)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        return JsonSerializer.SerializeToElement(invoice, Options);
    }
}
