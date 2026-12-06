// <copyright file="InvoiceConversionsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InvoiceConversionsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task OrderInvoice_BillsEveryOpenLineAndRefusesASecondInvoice()
    {
        var world = await factory.SeedCatalogWorldAsync("InvoiceOrders");
        await factory.UseAccountingCurrencyAsync(world.Tenant, "EUR");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var order = await client.CreateOrderWithRatesAsync(contact);

        using var response = await client.InvoiceOrderAsync(order.Id());
        using var again = await client.InvoiceOrderAsync(order.Id());
        var invoice = (await response.ReadJsonAsync()).GetProperty("data");
        using var show = await client.GetAtAsync($"{SalesOrdersTestSupport.Root}/{order.Id()}");
        var billed = (await show.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(("posted", order.Id(), "200.00", "32.00", "232.00"), (invoice.GetProperty("status").GetString(), invoice.GetProperty("sales_order_id").GetString(), invoice.GetProperty("total_net").GetString(), invoice.GetProperty("total_tax").GetString(), invoice.GetProperty("total_gross").GetString()));
        Assert.Equal(2, invoice.GetProperty("items").GetArrayLength());
        Assert.Equal("billed", billed.GetProperty("billing_status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
    }

    [Fact]
    public async Task OrderInvoice_OfACancelledOrAnUnknownOrder_IsRefused()
    {
        var world = await factory.SeedCatalogWorldAsync("InvoiceOrders");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var order = await client.CreateOrderWithRatesAsync(contact);
        using var cancel = await client.PostAsJsonAsync($"{SalesOrdersTestSupport.Root}/{order.Id()}/cancel", new { reason = "x" });
        Assert.Equal(HttpStatusCode.OK, cancel.StatusCode);

        using var cancelled = await client.InvoiceOrderAsync(order.Id());
        using var unknown = await client.InvoiceOrderAsync(Guid.CreateVersion7().ToString());

        Assert.Equal(HttpStatusCode.UnprocessableEntity, cancelled.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task DepositInvoice_SplitsByVatRateAndIsDeductedFromTheFinalInvoice()
    {
        var world = await factory.SeedCatalogWorldAsync("InvoiceDeposit");
        await factory.UseAccountingCurrencyAsync(world.Tenant, "EUR");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var order = await client.CreateOrderWithRatesAsync(contact);

        using var deposit = await client.DepositAsync(order.Id(), new { percentage = 50 });
        var depositBody = (await deposit.ReadJsonAsync()).GetProperty("data");
        using var final = await client.InvoiceOrderAsync(order.Id());
        var finalBody = (await final.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, deposit.StatusCode);
        Assert.True(depositBody.GetProperty("is_deposit").GetBoolean());
        Assert.Equal(("100.00", "16.00"), (depositBody.GetProperty("total_net").GetString(), depositBody.GetProperty("total_tax").GetString()));
        Assert.Equal(2, depositBody.GetProperty("items").GetArrayLength());
        Assert.Equal(HttpStatusCode.Created, final.StatusCode);
        Assert.Equal("100.00", finalBody.GetProperty("total_net").GetString());
        Assert.Contains(finalBody.GetProperty("items").EnumerateArray(), item => item.GetProperty("deducted_invoice_item_id").ValueKind != JsonValueKind.Null);
    }

    [Fact]
    public async Task DepositInvoice_WithInvalidInput_IsRefused()
    {
        var world = await factory.SeedCatalogWorldAsync("InvoiceDeposit");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var order = await client.CreateOrderWithRatesAsync(contact);

        using var missing = await client.DepositAsync(order.Id(), new { });
        using var zero = await client.DepositAsync(order.Id(), new { percentage = 0 });
        using var tooMuch = await client.DepositAsync(order.Id(), new { percentage = 101 });
        using var typed = await client.DepositAsync(order.Id(), new { percentage = "x" });
        using var unknown = await client.DepositAsync(Guid.CreateVersion7().ToString(), new { percentage = 10 });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, zero.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooMuch.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task DepositInvoice_ThatExceedsTheOrderTotalIsRefused()
    {
        var world = await factory.SeedCatalogWorldAsync("InvoiceDeposit");
        await factory.UseAccountingCurrencyAsync(world.Tenant, "EUR");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var order = await client.CreateOrderWithRatesAsync(contact);

        using var first = await client.DepositAsync(order.Id(), new { percentage = 60 });
        using var second = await client.DepositAsync(order.Id(), new { percentage = 60 });

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, second.StatusCode);
    }

    [Fact]
    public async Task QuoteInvoice_CreatesAnIssuedInvoiceLinkedToTheQuote()
    {
        var world = await factory.SeedCatalogWorldAsync("InvoiceQuotes");
        await factory.UseAccountingCurrencyAsync(world.Tenant, "EUR");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var quote = await client.CreateQuoteAsync(contact);

        using var response = await client.PostAsJsonAsync($"{QuotesTestSupport.Root}/{quote.Id()}/invoice", new { });
        var invoice = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(("posted", quote.Id(), "100.00"), (invoice.GetProperty("status").GetString(), invoice.GetProperty("quote_id").GetString(), invoice.GetProperty("total_net").GetString()));
    }

    [Fact]
    public async Task DeliveryNoteInvoice_RefusesAnUnknownNote()
    {
        var world = await factory.SeedCatalogWorldAsync("InvoiceNotes");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var unknown = await client.InvoiceNoteAsync(Guid.CreateVersion7().ToString());

        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }
}
