// <copyright file="InvoicingTestSupport.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Sales;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Support;

/// <summary>
/// Shared helpers of the invoicing HTTP tests of the invoicing module: billing of orders and delivery notes, deferred invoicing and
/// the lifecycle and payment schedule of an invoice.
/// </summary>
public static class InvoicingTestSupport
{
    /// <summary>
    /// The route of the invoicing of the invoicing module.
    /// </summary>
    public const string InvoicesRoot = "/api/v1/invoicing/invoices";

    /// <summary>
    /// The route of the billing of the sales orders of the invoicing module.
    /// </summary>
    public const string OrdersRoot = "/api/v1/invoicing/orders";

    /// <summary>
    /// The route of the billing plans.
    /// </summary>
    public const string BillingPlansRoot = "/api/v1/invoicing/billing-plans";

    /// <summary>
    /// The route of the credit notes.
    /// </summary>
    public const string CreditNotesRoot = "/api/v1/invoicing/credit-notes";

    private const string DateFormat = "yyyy-MM-dd";

    /// <summary>
    /// Seeds a catalog world whose tenant accounts in euro, so euro documents need no exchange rate.
    /// </summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="label">The label of the world.</param>
    /// <returns>The world.</returns>
    public static Task<CatalogWorld> SeedInvoicingWorldAsync(this ApiFactory factory, string label)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return SeedInvoicingWorldCoreAsync(factory, label);
    }

    /// <summary>
    /// Sends the request that invoices an order.
    /// </summary>
    /// <param name="client">The HTTP client.</param>
    /// <param name="orderId">The order.</param>
    /// <param name="body">The body, or an empty object.</param>
    /// <returns>The response.</returns>
    public static Task<HttpResponseMessage> BillOrderAsync(this HttpClient client, string orderId, object? body = null)
    {
        ArgumentNullException.ThrowIfNull(client);
        return client.PostAsJsonAsync($"{InvoicesRoot}/from-order/{orderId}", body ?? new { });
    }

    /// <summary>
    /// Invoices an order and returns the issued invoice, expecting 201.
    /// </summary>
    /// <param name="client">The HTTP client.</param>
    /// <param name="orderId">The order.</param>
    /// <param name="body">The body, or an empty object.</param>
    /// <returns>The invoice.</returns>
    public static Task<JsonElement> BillOrderOkAsync(this HttpClient client, string orderId, object? body = null)
    {
        ArgumentNullException.ThrowIfNull(client);
        return CreatedAsync(() => client.BillOrderAsync(orderId, body));
    }

    /// <summary>
    /// Sends the request that invoices a delivery note.
    /// </summary>
    /// <param name="client">The HTTP client.</param>
    /// <param name="noteId">The delivery note.</param>
    /// <param name="body">The body, or an empty object.</param>
    /// <returns>The response.</returns>
    public static Task<HttpResponseMessage> BillNoteAsync(this HttpClient client, string noteId, object? body = null)
    {
        ArgumentNullException.ThrowIfNull(client);
        return client.PostAsJsonAsync($"{InvoicesRoot}/from-delivery/{noteId}", body ?? new { });
    }

    /// <summary>
    /// Invoices a delivery note and returns the issued invoice, expecting 201.
    /// </summary>
    /// <param name="client">The HTTP client.</param>
    /// <param name="noteId">The delivery note.</param>
    /// <param name="body">The body, or an empty object.</param>
    /// <returns>The invoice.</returns>
    public static Task<JsonElement> BillNoteOkAsync(this HttpClient client, string noteId, object? body = null)
    {
        ArgumentNullException.ThrowIfNull(client);
        return CreatedAsync(() => client.BillNoteAsync(noteId, body));
    }

    /// <summary>
    /// Sends the request that issues a down-payment invoice for an order.
    /// </summary>
    /// <param name="client">The HTTP client.</param>
    /// <param name="orderId">The order.</param>
    /// <param name="body">The percentage or amount, and the overrides.</param>
    /// <returns>The response.</returns>
    public static Task<HttpResponseMessage> DownPaymentAsync(this HttpClient client, string orderId, object body)
    {
        ArgumentNullException.ThrowIfNull(client);
        return client.PostAsJsonAsync($"{OrdersRoot}/{orderId}/down-payment-invoices", body);
    }

    /// <summary>
    /// Issues a down-payment invoice and returns it, expecting 201.
    /// </summary>
    /// <param name="client">The HTTP client.</param>
    /// <param name="orderId">The order.</param>
    /// <param name="body">The percentage or amount, and the overrides.</param>
    /// <returns>The invoice.</returns>
    public static Task<JsonElement> DownPaymentOkAsync(this HttpClient client, string orderId, object body)
    {
        ArgumentNullException.ThrowIfNull(client);
        return CreatedAsync(() => client.DownPaymentAsync(orderId, body));
    }

    /// <summary>
    /// Sends the request that issues a deferred invoice.
    /// </summary>
    /// <param name="client">The HTTP client.</param>
    /// <param name="body">The delivery notes and overrides.</param>
    /// <returns>The response.</returns>
    public static Task<HttpResponseMessage> DeferredAsync(this HttpClient client, object body)
    {
        ArgumentNullException.ThrowIfNull(client);
        return client.PostAsJsonAsync($"{InvoicesRoot}/deferred", body);
    }

    /// <summary>
    /// Issues a deferred invoice and returns it, expecting 201.
    /// </summary>
    /// <param name="client">The HTTP client.</param>
    /// <param name="body">The delivery notes and overrides.</param>
    /// <returns>The invoice.</returns>
    public static Task<JsonElement> DeferredOkAsync(this HttpClient client, object body)
    {
        ArgumentNullException.ThrowIfNull(client);
        return CreatedAsync(() => client.DeferredAsync(body));
    }

    /// <summary>
    /// Sends the request that runs the deferred billing.
    /// </summary>
    /// <param name="client">The HTTP client.</param>
    /// <param name="body">The up-to date and optional filters.</param>
    /// <returns>The response.</returns>
    public static Task<HttpResponseMessage> DeferredRunAsync(this HttpClient client, object body)
    {
        ArgumentNullException.ThrowIfNull(client);
        return client.PostAsJsonAsync($"{InvoicesRoot}/deferred-run", body);
    }

    /// <summary>
    /// Runs the deferred billing and returns its outcome ("invoices" and "errors"), expecting 200.
    /// </summary>
    /// <param name="client">The HTTP client.</param>
    /// <param name="body">The up-to date and optional filters.</param>
    /// <returns>The outcome.</returns>
    public static Task<JsonElement> DeferredRunOkAsync(this HttpClient client, object body)
    {
        ArgumentNullException.ThrowIfNull(client);
        return OkAsync(() => client.DeferredRunAsync(body));
    }

    /// <summary>
    /// Sends the request that approves an invoice.
    /// </summary>
    /// <param name="client">The HTTP client.</param>
    /// <param name="invoiceId">The invoice.</param>
    /// <returns>The response.</returns>
    public static Task<HttpResponseMessage> ApproveAsync(this HttpClient client, string invoiceId)
    {
        ArgumentNullException.ThrowIfNull(client);
        return client.PostAsJsonAsync($"{InvoicesRoot}/{invoiceId}/approve", new { });
    }

    /// <summary>
    /// Sends the request that posts an invoice.
    /// </summary>
    /// <param name="client">The HTTP client.</param>
    /// <param name="invoiceId">The invoice.</param>
    /// <returns>The response.</returns>
    public static Task<HttpResponseMessage> PostInvoiceAsync(this HttpClient client, string invoiceId)
    {
        ArgumentNullException.ThrowIfNull(client);
        return client.PostAsJsonAsync($"{InvoicesRoot}/{invoiceId}/post", new { });
    }

    /// <summary>
    /// Reads the payment schedule of an invoice.
    /// </summary>
    /// <param name="client">The HTTP client.</param>
    /// <param name="invoiceId">The invoice.</param>
    /// <returns>The response.</returns>
    public static Task<HttpResponseMessage> InstallmentsAsync(this HttpClient client, string invoiceId)
    {
        ArgumentNullException.ThrowIfNull(client);
        return client.GetAtAsync($"{InvoicesRoot}/{invoiceId}/installments");
    }

    /// <summary>
    /// Reads the payment schedule of an invoice, expecting 200.
    /// </summary>
    /// <param name="client">The HTTP client.</param>
    /// <param name="invoiceId">The invoice.</param>
    /// <returns>The schedule.</returns>
    public static Task<JsonElement> InstallmentsOkAsync(this HttpClient client, string invoiceId)
    {
        ArgumentNullException.ThrowIfNull(client);
        return OkAsync(() => client.InstallmentsAsync(invoiceId));
    }

    /// <summary>
    /// Creates a confirmed order of a customer in a currency, with one line of two units at 50 and 22% VAT.
    /// </summary>
    /// <param name="client">The HTTP client.</param>
    /// <param name="contact">The customer.</param>
    /// <param name="currency">The currency of the order.</param>
    /// <returns>The order.</returns>
    public static Task<JsonElement> CreateOrderInCurrencyAsync(this HttpClient client, Guid contact, string currency)
    {
        ArgumentNullException.ThrowIfNull(client);
        return CreateOrderInCurrencyCoreAsync(client, contact, currency);
    }

    /// <summary>
    /// Creates a confirmed order in euro and ships it entirely, giving the issued delivery note.
    /// </summary>
    /// <param name="client">The HTTP client.</param>
    /// <param name="contact">The customer.</param>
    /// <param name="quantities">The quantity of each line (one line of two units when omitted).</param>
    /// <returns>The order and its delivery note.</returns>
    public static Task<(JsonElement Order, JsonElement Note)> ShipNewOrderAsync(this HttpClient client, Guid contact, params decimal[] quantities)
    {
        ArgumentNullException.ThrowIfNull(client);
        return ShipNewOrderCoreAsync(client, contact, quantities);
    }

    /// <summary>
    /// Cancels an order, expecting 200.
    /// </summary>
    /// <param name="client">The HTTP client.</param>
    /// <param name="orderId">The order.</param>
    /// <returns>A task that completes when the order is cancelled.</returns>
    public static Task CancelOrderAsync(this HttpClient client, string orderId)
    {
        ArgumentNullException.ThrowIfNull(client);
        return CancelOrderCoreAsync(client, orderId);
    }

    /// <summary>
    /// Creates a payment term with installments and returns its identifier.
    /// </summary>
    /// <param name="client">The HTTP client.</param>
    /// <param name="days">The days of the term.</param>
    /// <param name="endOfMonth">Whether the due dates fall at the end of the month.</param>
    /// <param name="installments">The installments: percentage and days.</param>
    /// <returns>The identifier of the payment term.</returns>
    public static Task<string> CreatePaymentTermAsync(this HttpClient client, int days, bool endOfMonth, params (decimal Percent, int Days)[] installments)
    {
        ArgumentNullException.ThrowIfNull(client);
        return CreatePaymentTermCoreAsync(client, days, endOfMonth, installments);
    }

    /// <summary>
    /// Creates an active billing plan that bills the whole order in one milestone.
    /// </summary>
    /// <param name="client">The HTTP client.</param>
    /// <param name="orderId">The order.</param>
    /// <returns>A task that completes when the plan exists.</returns>
    public static Task CreateBillingPlanAsync(this HttpClient client, string orderId)
    {
        ArgumentNullException.ThrowIfNull(client);
        return CreateBillingPlanCoreAsync(client, orderId);
    }

    /// <summary>
    /// Gets a declaration of intent.
    /// </summary>
    /// <param name="client">The HTTP client.</param>
    /// <param name="declarationId">The declaration.</param>
    /// <returns>The declaration as the API returns it.</returns>
    public static Task<JsonElement> GetDeclarationAsync(this HttpClient client, string declarationId)
    {
        ArgumentNullException.ThrowIfNull(client);
        return OkAsync(() => client.GetAtAsync($"{DeclarationsTestSupport.Root}/{declarationId}"));
    }

    /// <summary>
    /// Stores a draft invoice that the API cannot create (every standard invoice it creates is issued at once): a euro (by default)
    /// invoice of 100 net and 122 gross dated 2026-03-01.
    /// </summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="tenantId">The tenant.</param>
    /// <param name="contactId">The customer.</param>
    /// <param name="currency">The currency of the draft.</param>
    /// <param name="declarationId">The declaration of intent the draft names, if any.</param>
    /// <param name="paymentTermId">The payment term the draft names, if any.</param>
    /// <param name="approved">Whether the draft is already approved.</param>
    /// <returns>The identifier of the draft.</returns>
    public static Task<Guid> SeedDraftInvoiceAsync(
        this ApiFactory factory,
        Guid tenantId,
        Guid contactId,
        string currency = "EUR",
        Guid? declarationId = null,
        Guid? paymentTermId = null,
        bool approved = false)
    {
        ArgumentNullException.ThrowIfNull(factory);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var invoice = new Invoice(contactId, "DRAFT-" + Guid.NewGuid().ToString("N")[..8], InvoiceTypes.Standard, new DateOnly(2026, 3, 1), currency);
            invoice.AssignTenant(tenantId);
            invoice.SetTotals(100m, 0m, 100m, 22m, 122m);
            invoice.SetPaymentDetails(paymentTermId, null, null);
            invoice.LinkDeclaration(declarationId);
            if (approved)
            {
                invoice.Approve();
            }

            ctx.Invoices.Add(invoice);
            _ = await ctx.SaveChangesAsync();
            return invoice.Id;
        });
    }

    /// <summary>
    /// Revokes a declaration of intent (no endpoint does).
    /// </summary>
    /// <param name="factory">The API factory.</param>
    /// <param name="declarationId">The declaration.</param>
    /// <returns>A task that completes when the declaration is revoked.</returns>
    public static Task RevokeDeclarationAsync(this ApiFactory factory, string declarationId)
    {
        ArgumentNullException.ThrowIfNull(factory);
        var id = Guid.Parse(declarationId);
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var declaration = await ctx.Set<DeclarationOfIntent>().IgnoreQueryFilters().SingleAsync(d => d.Id == id);
            declaration.Revoke(new DateTime(2026, 2, 1, 0, 0, 0, DateTimeKind.Utc), "Withdrawn by the customer");
            _ = await ctx.SaveChangesAsync();
            return true;
        });
    }

    /// <summary>
    /// Reads a date property of a JSON object.
    /// </summary>
    /// <param name="element">The JSON object.</param>
    /// <param name="property">The property name.</param>
    /// <returns>The date.</returns>
    public static DateOnly DateOf(this JsonElement element, string property) =>
        DateOnly.ParseExact(element.GetProperty(property).GetString()!, DateFormat, CultureInfo.InvariantCulture);

    /// <summary>
    /// Reads the first validation message reported for a field of a 422 response.
    /// </summary>
    /// <param name="body">The response body.</param>
    /// <param name="key">The error key of the field.</param>
    /// <returns>The first message of the field.</returns>
    public static string ErrorText(this JsonElement body, string key) =>
        body.GetProperty("errors").GetProperty(key)[0].GetString()!;

    /// <summary>
    /// Reads the stable code of a business rule refusal (a 422 Problem Details response).
    /// </summary>
    /// <param name="body">The response body.</param>
    /// <returns>The code of the refusal.</returns>
    public static string RuleCode(this JsonElement body) => body.GetProperty("code").GetString()!;

    /// <summary>
    /// Reads the lines of an order or invoice as the list of their descriptions.
    /// </summary>
    /// <param name="document">The order or invoice.</param>
    /// <returns>The descriptions of the lines, in order.</returns>
    public static string[] Descriptions(this JsonElement document) =>
        [.. document.GetProperty("items").EnumerateArray().Select(item => item.GetProperty("description").GetString()!)];

    /// <summary>
    /// Reads the identifier of a line of an order by its position.
    /// </summary>
    /// <param name="order">The order.</param>
    /// <param name="index">The position of the line.</param>
    /// <returns>The identifier of the line.</returns>
    public static string LineId(this JsonElement order, int index) => order.GetProperty("items")[index].Id();

    private static async Task<CatalogWorld> SeedInvoicingWorldCoreAsync(ApiFactory factory, string label)
    {
        var world = await factory.SeedCatalogWorldAsync(label);
        await factory.UseAccountingCurrencyAsync(world.Tenant, "EUR");
        return world;
    }

    private static async Task<JsonElement> CreatedAsync(Func<Task<HttpResponseMessage>> send)
    {
        using var response = await send();
        var json = await response.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return json.GetProperty("data").Clone();
    }

    private static async Task<JsonElement> OkAsync(Func<Task<HttpResponseMessage>> send)
    {
        using var response = await send();
        var json = await response.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return json.GetProperty("data").Clone();
    }

    private static async Task<JsonElement> CreateOrderInCurrencyCoreAsync(HttpClient client, Guid contact, string currency)
    {
        var items = new[] { new { description = "Line 0", quantity = 2m, unit_price = 50m, tax_rate = 22m } };
        using var response = await client.PostAsJsonAsync(
            SalesOrdersTestSupport.Root,
            new { contact_id = contact, date = "2026-03-01", currency, status = "confirmed", items });
        var json = await response.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return json.GetProperty("data").Clone();
    }

    private static async Task<(JsonElement Order, JsonElement Note)> ShipNewOrderCoreAsync(HttpClient client, Guid contact, decimal[] quantities)
    {
        var order = await client.CreateConfirmedOrderAsync(contact, quantities);
        var note = await client.ShipOkAsync(order.Id());
        return (order, note);
    }

    private static async Task CancelOrderCoreAsync(HttpClient client, string orderId)
    {
        using var response = await client.PostAsJsonAsync($"{SalesOrdersTestSupport.Root}/{orderId}/cancel", new { reason = "Cancelled by the customer" });
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }

    private static async Task<string> CreatePaymentTermCoreAsync(HttpClient client, int days, bool endOfMonth, (decimal Percent, int Days)[] installments)
    {
        var term = await client.CreateAsync(
            CatalogTestSupport.Root + "/payment-terms",
            new
            {
                code = "T" + Guid.NewGuid().ToString("N")[..10],
                name = "Test term",
                days,
                end_of_month = endOfMonth,
                installments = installments.Select(i => new { percent = i.Percent, days = i.Days }).ToArray(),
            });
        return term.Id();
    }

    private static async Task CreateBillingPlanCoreAsync(HttpClient client, string orderId)
    {
        _ = await client.CreateAsync(
            BillingPlansRoot,
            new { sales_order_id = orderId, items = new[] { new { name = "Milestone", percentage = 100m, target_date = "2030-06-01" } } });
    }
}
