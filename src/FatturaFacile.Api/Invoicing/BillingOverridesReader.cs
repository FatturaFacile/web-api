// <copyright file="BillingOverridesReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Api.Operations;
using FatturaFacile.Application.Sales.Invoices;

namespace FatturaFacile.Api.Invoicing;

/// <summary>
/// Reads the fields a caller may state when an invoice is generated from another document (Laravel "BillingOverrideRules").
/// </summary>
public static class BillingOverridesReader
{
    /// <summary>
    /// Reads the overrides of a request body.
    /// </summary>
    /// <param name="reader">The reader that collects the type errors.</param>
    /// <param name="body">The JSON body.</param>
    /// <returns>What the caller stated.</returns>
    public static BillingOverrides Read(JsonFieldReader reader, JsonElement body)
    {
        ArgumentNullException.ThrowIfNull(reader);
        return new BillingOverrides
        {
            Date = reader.ReadDateOnly(body, "date"),
            DueDate = reader.ReadDateOnly(body, "due_date"),
            Notes = reader.ReadString(body, "notes"),
            PaymentMethod = reader.ReadString(body, "payment_method"),
            PaymentTerms = reader.ReadString(body, "payment_terms"),
            BankName = reader.ReadString(body, "bank_name"),
            BankIban = reader.ReadString(body, "bank_iban"),
        };
    }
}
