// <copyright file="OaiPayloadFields.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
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

    private static readonly string[] Receipt = ["fiscal_id", "items", "cash_payment_amount", "electronic_payment_amount", "ticket_restaurant_payment_amount", "ticket_restaurant_quantity", "goods_uncollected_amount", "services_uncollected_amount", "invoice_issuing", "linked_receipt", "discount", "lottery_code", "tags"];
    private static readonly string[] EReceipt = ["fiscal_id", "cashier_id", "store_id", "cr_id", "type", "items", "document_date", "proof", "cash_payment_amount", "electronic_payment_amount", "ticket_restaurant_payment_amount", "ticket_restaurant_quantity", "services_uncollected_amount", "goods_uncollected_amount", "rounding_up", "rounding_down", "invoice_issuing", "uncollected_dcr_to_ssn", "discount", "additional_text", "customer_tax_code", "lottery_code"];
    private static readonly string[] ReturnOrigin = ["cashier_id", "store_id", "cr_id"];
    private static readonly string[] ForeignInvoice = ["document_number", "issue_date", "currency", "type", "amount_including_tax", "total_amount_including_tax", "billing_reference", "prepaid_amount", "total_payable_amount", "delivery_date", "invoice_period", "amount_excluding_tax", "total_amount_excluding_tax", "tax_amount", "total_tax_amount", "sender", "recipient", "invoice_lines", "payment_means", "tax_subtotals", "attachments", "order_reference", "contract_reference", "notes"];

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

    /// <summary>Copies the members of a receipt or e-receipt.</summary>
    /// <param name="kind">The kind.</param>
    /// <param name="body">The request body.</param>
    /// <returns>The payload.</returns>
    public static JsonObject ForReceipt(string kind, JsonObject body) =>
        Pick(body, string.Equals(kind, OaiReceiptKinds.EReceipt, StringComparison.Ordinal) ? EReceipt : Receipt);

    /// <summary>Builds the payload of a return: identifiers are texts on a receipt and numbers on an e-receipt.</summary>
    /// <param name="kind">The kind.</param>
    /// <param name="body">The request body, already validated.</param>
    /// <returns>The payload.</returns>
    public static JsonObject ForReturn(string kind, JsonObject body)
    {
        ArgumentNullException.ThrowIfNull(body);
        var electronic = string.Equals(kind, OaiReceiptKinds.EReceipt, StringComparison.Ordinal);
        var items = new JsonArray();
        foreach (var item in (body["items"] as JsonArray ?? []).OfType<JsonObject>())
        {
            var id = OaiText.Read(item, "id") ?? string.Empty;
            var quantity = OaiText.Read(item, "quantity") ?? "0";
            items.Add((JsonNode)(electronic
                ? new JsonObject { ["id"] = long.Parse(id, CultureInfo.InvariantCulture), ["quantity"] = quantity }
                : new JsonObject { ["id"] = id, ["quantity"] = decimal.Parse(quantity, NumberStyles.Float, CultureInfo.InvariantCulture) }));
        }

        var payload = new JsonObject { ["items"] = items };
        if (electronic)
        {
            foreach (var name in ReturnOrigin)
            {
                if (!string.IsNullOrEmpty(OaiText.Read(body, name)))
                {
                    payload[name] = body[name]!.DeepClone();
                }
            }
        }

        return payload;
    }

    /// <summary>Copies the members of an invoice of a foreign country.</summary>
    /// <param name="body">The request body.</param>
    /// <returns>The payload.</returns>
    public static JsonObject ForForeignInvoice(JsonObject body) => Pick(body, ForeignInvoice);

    /// <summary>Copies the members of an import.</summary>
    /// <param name="body">The request body.</param>
    /// <returns>The payload.</returns>
    public static JsonObject ForImport(JsonObject body) => Pick(body, ["invoice", "details"]);

    /// <summary>Copies the filled members of a lifecycle response.</summary>
    /// <param name="body">The request body.</param>
    /// <returns>The payload.</returns>
    public static JsonObject ForInvoiceResponse(JsonObject body)
    {
        var picked = Pick(body, ["status", "reason_code", "reason", "effective_date"]);
        foreach (var name in picked.Where(p => p.Value is null || p.Value.ToString().Length == 0).Select(p => p.Key).ToList())
        {
            _ = picked.Remove(name);
        }

        return picked;
    }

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
