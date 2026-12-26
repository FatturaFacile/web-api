// <copyright file="OaiPayloadFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json.Nodes;
using FatturaFacile.Domain.OpenApiInvoice;

namespace FatturaFacile.Application.OpenApiInvoice;

/// <summary>The members of a configuration payload the service accepts per country.</summary>
public static class OaiPayloadFields
{
    private static readonly string[] ItalianCreate = ["fiscal_id", "name", "email", "receipts", "customer_invoice", "supplier_invoice", "e_receipts", "legal_storage", "merchant_address", "stores", "receipts_authentication", "api_configurations"];
    private static readonly string[] VatCreate = ["fiscal_id", "vat_id", "name", "email", "customer_invoice", "supplier_invoice", "address", "api_configurations"];
    private static readonly string[] GermanCreate = ["fiscal_id", "name", "email", "customer_invoice", "supplier_invoice", "address", "api_configurations"];
    private static readonly string[] ItalianUpdate = ["receipts", "merchant_address", "stores", "receipts_authentication", "customer_invoice", "supplier_invoice", "e_receipts", "legal_storage", "api_configurations"];
    private static readonly string[] ForeignUpdate = ["customer_invoice", "supplier_invoice", "address", "api_configurations"];

    private static readonly string[] InactivityCommunication = ["datetime", "documents_count", "cash_payment_amount", "electronic_payment_amount", "discount", "ticket_restaurant_payment_amount", "ticket_restaurant_quantity", "entries"];
    private static readonly string[] Ereport = ["fiscal_id", "vat_id", "type_code", "document_id", "issue_date", "issue_time", "time_zone", "transaction_report", "payment_report"];

    /// <summary>Copies the members of a registration.</summary>
    /// <param name="country">The country.</param>
    /// <param name="body">The request body.</param>
    /// <returns>The payload.</returns>
    public static JsonObject ForCreate(string country, JsonObject body) => Pick(body, country switch
    {
        OaiCountries.Italy => ItalianCreate,
        OaiCountries.Germany => GermanCreate,
        _ => VatCreate,
    });

    /// <summary>Copies the members of a change.</summary>
    /// <param name="country">The country.</param>
    /// <param name="body">The request body.</param>
    /// <returns>The payload.</returns>
    public static JsonObject ForUpdate(string country, JsonObject body) =>
        Pick(body, string.Equals(country, OaiCountries.Italy, StringComparison.Ordinal) ? ItalianUpdate : ForeignUpdate);

    /// <summary>Copies the members of a store action.</summary>
    /// <param name="action">The action.</param>
    /// <param name="body">The request body.</param>
    /// <returns>The payload.</returns>
    public static JsonObject ForStoreAction(string action, JsonObject body) => Pick(body, action switch
    {
        OaiStoreActions.EmergencyReport => ["outage_started_at", "reason", "notes"],
        OaiStoreActions.OfflineCommunication => ["start_at", "end_at"],
        OaiStoreActions.InactivityCommunication => InactivityCommunication,
        _ => [],
    });

    /// <summary>Copies the members of a French report.</summary>
    /// <param name="body">The request body.</param>
    /// <returns>The payload.</returns>
    public static JsonObject ForEreport(JsonObject body) => Pick(body, Ereport);

    private static JsonObject Pick(JsonObject body, string[] names)
    {
        ArgumentNullException.ThrowIfNull(body);
        return new JsonObject(names.Where(body.ContainsKey).Select(n => KeyValuePair.Create(n, body[n]?.DeepClone())));
    }
}
