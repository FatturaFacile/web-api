// <copyright file="InvoicingDocumentsTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Shared helpers of the HTTP tests of the document routes of the invoicing module.
/// </summary>
public static class InvoicingDocumentsTestSupport
{
    public const string QuotesRoot = "/api/v1/invoicing/quotes";

    public const string OrdersRoot = "/api/v1/invoicing/orders";

    public const string DeliveryNotesRoot = "/api/v1/invoicing/delivery-notes";

    public const string InvoicesRoot = "/api/v1/invoicing/invoices";

    /// <summary>
    /// Creates a quote and puts it up for approval.
    /// </summary>
    /// <param name="client">The authenticated client.</param>
    /// <param name="contact">The customer contact.</param>
    /// <returns>The identifier of the quote, pending approval.</returns>
    public static Task<string> SubmittedQuoteAsync(this HttpClient client, Guid contact)
    {
        ArgumentNullException.ThrowIfNull(client);
        return SubmittedQuoteCoreAsync(client, contact);
    }

    /// <summary>
    /// Creates a draft delivery note that ships every line of an order.
    /// </summary>
    /// <param name="client">The authenticated client.</param>
    /// <param name="order">The order, as returned by the API.</param>
    /// <returns>The identifier of the draft note.</returns>
    public static Task<string> DraftNoteAsync(this HttpClient client, System.Text.Json.JsonElement order)
    {
        ArgumentNullException.ThrowIfNull(client);
        return DraftNoteCoreAsync(client, order);
    }

    private static async Task<string> DraftNoteCoreAsync(HttpClient client, System.Text.Json.JsonElement order)
    {
        var items = order.GetProperty("items").EnumerateArray()
            .Select(line => new { sales_order_item_id = line.Id(), quantity = line.GetProperty("quantity").AsDecimal() })
            .ToArray();
        using var response = await client.PostAsJsonAsync(DeliveryNotesRoot, new { sales_order_id = order.Id(), items });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Id();
    }

    private static async Task<string> SubmittedQuoteCoreAsync(HttpClient client, Guid contact)
    {
        var id = (await client.CreateQuoteAsync(contact)).Id();
        using var response = await client.PostAsJsonAsync($"{QuotesRoot}/{id}/submit-for-approval", new { });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return id;
    }
}
