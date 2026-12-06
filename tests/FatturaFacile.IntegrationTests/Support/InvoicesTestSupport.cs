// <copyright file="InvoicesTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Shared helpers of the invoice HTTP tests.
/// </summary>
public static class InvoicesTestSupport
{
    public const string Root = "/api/v1/sales/invoices";

    public static object Body(
        Guid contact,
        string type = "standard",
        string date = "2026-03-01",
        string description = "Widget",
        string? dueDate = null) => new
        {
            contact_id = contact,
            invoice_type = type,
            date,
            due_date = dueDate,
            currency = "EUR",
            exchange_rate = 1m,
            jurisdiction = "IT",
            notes = "Thanks",
            items = new[] { new { description, quantity = 2m, unit_price = 50m, tax_rate = 22m } },
        };

    public static Task<JsonElement> CreateInvoiceAsync(this HttpClient client, Guid contact, string type = "standard", string date = "2026-03-01", string? dueDate = null)
    {
        ArgumentNullException.ThrowIfNull(client);
        return CreateInvoiceCoreAsync(client, Body(contact, type, date, dueDate: dueDate));
    }

    public static Task<JsonElement> CreateInvoiceAsync(this HttpClient client, object body)
    {
        ArgumentNullException.ThrowIfNull(client);
        return CreateInvoiceCoreAsync(client, body);
    }

    public static Task<HttpResponseMessage> PayAsync(this HttpClient client, string invoiceId, decimal amount, string paidAt = "2026-03-10")
    {
        ArgumentNullException.ThrowIfNull(client);
        return client.PostAsJsonAsync($"{Root}/{invoiceId}/payments", new { amount, paid_at = paidAt });
    }

    public static Task<JsonElement> PayOkAsync(this HttpClient client, string invoiceId, decimal amount)
    {
        ArgumentNullException.ThrowIfNull(client);
        return PayOkCoreAsync(client, invoiceId, amount);
    }

    public static Task<JsonElement> GetInvoiceAsync(this HttpClient client, string invoiceId)
    {
        ArgumentNullException.ThrowIfNull(client);
        return GetInvoiceCoreAsync(client, invoiceId);
    }

    public static Task<HttpResponseMessage> InvoiceOrderAsync(this HttpClient client, string orderId)
    {
        ArgumentNullException.ThrowIfNull(client);
        return client.PostAsJsonAsync($"{SalesOrdersTestSupport.Root}/{orderId}/invoice", new { });
    }

    public static Task<HttpResponseMessage> DepositAsync(this HttpClient client, string orderId, object body)
    {
        ArgumentNullException.ThrowIfNull(client);
        return client.PostAsJsonAsync($"{SalesOrdersTestSupport.Root}/{orderId}/deposit-invoice", body);
    }

    public static Task<HttpResponseMessage> InvoiceNoteAsync(this HttpClient client, string noteId)
    {
        ArgumentNullException.ThrowIfNull(client);
        return client.PostAsJsonAsync($"{DeliveryNotesTestSupport.Root}/{noteId}/invoice", new { });
    }

    public static Task<JsonElement> CreateOrderWithRatesAsync(this HttpClient client, Guid contact, string status = "confirmed")
    {
        ArgumentNullException.ThrowIfNull(client);
        return CreateOrderWithRatesCoreAsync(client, contact, status);
    }

    private static async Task<JsonElement> CreateInvoiceCoreAsync(HttpClient client, object body)
    {
        using var response = await client.PostAsJsonAsync(Root, body);
        var json = await response.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return json.GetProperty("data").Clone();
    }

    private static async Task<JsonElement> PayOkCoreAsync(HttpClient client, string invoiceId, decimal amount)
    {
        using var response = await client.PayAsync(invoiceId, amount);
        var json = await response.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return json.GetProperty("data").Clone();
    }

    private static async Task<JsonElement> GetInvoiceCoreAsync(HttpClient client, string invoiceId)
    {
        using var response = await client.GetAtAsync($"{Root}/{invoiceId}");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Clone();
    }

    private static async Task<JsonElement> CreateOrderWithRatesCoreAsync(HttpClient client, Guid contact, string status)
    {
        var items = new[]
        {
            new { description = "Standard rate", quantity = 2m, unit_price = 50m, tax_rate = 22m },
            new { description = "Reduced rate", quantity = 1m, unit_price = 100m, tax_rate = 10m },
        };
        using var response = await client.PostAsJsonAsync(
            SalesOrdersTestSupport.Root,
            new { contact_id = contact, date = "2026-03-01", currency = "EUR", status, items });
        var json = await response.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return json.GetProperty("data").Clone();
    }
}
