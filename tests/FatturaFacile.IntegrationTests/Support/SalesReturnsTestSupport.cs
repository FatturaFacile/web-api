// <copyright file="SalesReturnsTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Shared helpers of the sales return HTTP tests.
/// </summary>
public static class SalesReturnsTestSupport
{
    public const string Root = "/api/v1/sales/returns";

    public static object NoteBody(string noteId, string noteItemId, decimal quantity = 1m, string reason = "Damaged in transit") => new
    {
        delivery_note_id = noteId,
        reason,
        items = new[] { new { delivery_note_item_id = noteItemId, quantity } },
    };

    public static object InvoiceBody(string invoiceId, string invoiceItemId, decimal quantity = 1m, string reason = "Wrong size") => new
    {
        invoice_id = invoiceId,
        reason,
        items = new[] { new { invoice_item_id = invoiceItemId, quantity, condition = "resellable", restock = true } },
    };

    public static Task<HttpResponseMessage> PostAtAsync(this HttpClient client, string path, object? body = null)
    {
        ArgumentNullException.ThrowIfNull(client);
        return client.PostAsJsonAsync(path, body ?? new { });
    }

    public static Task<JsonElement> CreateReturnAsync(this HttpClient client, object body)
    {
        ArgumentNullException.ThrowIfNull(client);
        return CreateReturnCoreAsync(client, body);
    }

    public static Task<JsonElement> ActAsync(this HttpClient client, string id, string action, object? body = null)
    {
        ArgumentNullException.ThrowIfNull(client);
        return ActCoreAsync(client, id, action, body);
    }

    /// <summary>
    /// Ships a confirmed order of two units and returns the delivery note (issued, with one line).
    /// </summary>
    /// <param name="client">The client.</param>
    /// <param name="contact">The customer.</param>
    /// <returns>The delivery note.</returns>
    public static Task<JsonElement> ShipNoteAsync(this HttpClient client, Guid contact)
    {
        ArgumentNullException.ThrowIfNull(client);
        return ShipNoteCoreAsync(client, contact);
    }

    public static Task<JsonElement> RequestFromInvoiceAsync(this HttpClient client, Guid contact, decimal quantity = 1m)
    {
        ArgumentNullException.ThrowIfNull(client);
        return RequestFromInvoiceCoreAsync(client, contact, quantity);
    }

    public static Task<(JsonElement Invoice, JsonElement Return)> RequestFromInvoiceWithInvoiceAsync(this HttpClient client, Guid contact, decimal quantity = 1m)
    {
        ArgumentNullException.ThrowIfNull(client);
        return RequestFromInvoiceWithInvoiceCoreAsync(client, contact, quantity);
    }

    private static async Task<(JsonElement Invoice, JsonElement Return)> RequestFromInvoiceWithInvoiceCoreAsync(HttpClient client, Guid contact, decimal quantity)
    {
        var invoice = await client.CreateInvoiceAsync(contact);
        var created = await client.CreateReturnAsync(InvoiceBody(invoice.Id(), invoice.GetProperty("items")[0].Id(), quantity));
        return (invoice, created);
    }

    private static async Task<JsonElement> CreateReturnCoreAsync(HttpClient client, object body)
    {
        using var response = await client.PostAsJsonAsync(Root, body);
        var json = await response.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return json.GetProperty("data").Clone();
    }

    private static async Task<JsonElement> ActCoreAsync(HttpClient client, string id, string action, object? body)
    {
        using var response = await client.PostAtAsync($"{Root}/{id}/{action}", body);
        var json = await response.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return json.GetProperty("data").Clone();
    }

    private static async Task<JsonElement> ShipNoteCoreAsync(HttpClient client, Guid contact)
    {
        var order = await client.CreateConfirmedOrderAsync(contact, 2m);
        return await client.ShipOkAsync(order.Id());
    }

    private static async Task<JsonElement> RequestFromInvoiceCoreAsync(HttpClient client, Guid contact, decimal quantity)
    {
        var (_, created) = await client.RequestFromInvoiceWithInvoiceAsync(contact, quantity);
        return created;
    }
}
