// <copyright file="InvoicingFromOrderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InvoicingFromOrderTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task FromOrder_BillsEveryOpenLineWithTheDefaultsOfAGeneratedInvoice()
    {
        var world = await factory.SeedInvoicingWorldAsync("BillOrder");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var order = await client.CreateOrderWithRatesAsync(contact);

        using var response = await client.BillOrderAsync(order.Id());
        var invoice = (await response.ReadJsonAsync()).GetProperty("data");
        var billed = await client.GetOrderAsync(order.Id());

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(("standard", "posted", order.Id(), "EUR"), (invoice.GetProperty("invoice_type").GetString(), invoice.GetProperty("status").GetString(), invoice.GetProperty("sales_order_id").GetString(), invoice.GetProperty("currency").GetString()));
        Assert.Equal(("200.00", "32.00", "232.00"), (invoice.GetProperty("total_net").GetString(), invoice.GetProperty("total_tax").GetString(), invoice.GetProperty("total_gross").GetString()));
        Assert.Equal(("MP05", "TP02", "unpaid"), (invoice.GetProperty("payment_method").GetString(), invoice.GetProperty("payment_terms").GetString(), invoice.GetProperty("payment_status").GetString()));
        Assert.Equal($"Generated from Sales Order {order.GetProperty("order_number").GetString()}", invoice.GetProperty("notes").GetString());
        Assert.Equal(30, invoice.DateOf("due_date").DayNumber - invoice.DateOf("date").DayNumber);
        Assert.Equal(("1.000000", "accounting_currency"), (invoice.GetProperty("exchange_rate").GetString(), invoice.GetProperty("exchange_rate_source").GetString()));
        Assert.Equal(["Reduced rate", "Standard rate"], invoice.Descriptions().Order(StringComparer.Ordinal));
        Assert.All(invoice.GetProperty("items").EnumerateArray(), item => Assert.NotEqual(JsonValueKind.Null, item.GetProperty("sales_order_item_id").ValueKind));
        Assert.Equal("billed", billed.GetProperty("billing_status").GetString());
        Assert.All(billed.GetProperty("items").EnumerateArray(), item => Assert.Equal(item.GetProperty("quantity").GetString(), item.GetProperty("quantity_invoiced").GetString()));
    }

    [Fact]
    public async Task FromOrder_TakesTheOverridesTheCallerStates()
    {
        var world = await factory.SeedInvoicingWorldAsync("BillOrder");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var order = await client.CreateOrderWithRatesAsync(contact);

        var invoice = await client.BillOrderOkAsync(order.Id(), new
        {
            date = "2026-03-01",
            due_date = "2026-04-15",
            notes = "Custom notes",
            payment_method = "MP08",
            payment_terms = "TP01",
            bank_name = "Example Bank",
            bank_iban = "CH9300762011623852957",
        });

        Assert.Equal("INV-2026-0001", invoice.GetProperty("invoice_number").GetString());
        Assert.Equal(("2026-03-01", "2026-04-15", "Custom notes"), (invoice.GetProperty("date").GetString(), invoice.GetProperty("due_date").GetString(), invoice.GetProperty("notes").GetString()));
        Assert.Equal(("MP08", "TP01", "Example Bank", "CH9300762011623852957"), (invoice.GetProperty("payment_method").GetString(), invoice.GetProperty("payment_terms").GetString(), invoice.GetProperty("bank_name").GetString(), invoice.GetProperty("bank_iban").GetString()));
    }

    [Fact]
    public async Task FromOrder_WithNullOverridesOrNoBody_FallsBackToTheDefaults()
    {
        var world = await factory.SeedInvoicingWorldAsync("BillOrder");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var nullable = await client.CreateOrderWithRatesAsync(contact);
        var bare = await client.CreateOrderWithRatesAsync(contact);

        var withNulls = await client.BillOrderOkAsync(nullable.Id(), new { date = (string?)null, due_date = (string?)null, notes = (string?)null, payment_method = (string?)null, payment_terms = (string?)null, bank_name = (string?)null, bank_iban = (string?)null });
        using var empty = new StringContent(string.Empty, Encoding.UTF8, "application/json");
        using var withoutBody = await client.PostAsync(new Uri($"{InvoicingTestSupport.InvoicesRoot}/from-order/{bare.Id()}", UriKind.Relative), empty);

        Assert.Equal(("MP05", "TP02"), (withNulls.GetProperty("payment_method").GetString(), withNulls.GetProperty("payment_terms").GetString()));
        Assert.Equal($"Generated from Sales Order {nullable.GetProperty("order_number").GetString()}", withNulls.GetProperty("notes").GetString());
        Assert.Equal(JsonValueKind.Null, withNulls.GetProperty("bank_name").ValueKind);
        Assert.Equal(HttpStatusCode.Created, withoutBody.StatusCode);
        Assert.Equal("posted", (await withoutBody.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
    }

    [Fact]
    public async Task FromOrder_UsesTheNotesOfTheOrderWhenTheCallerStatesNone()
    {
        var world = await factory.SeedInvoicingWorldAsync("BillOrder");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var order = await client.CreateOrderAsync(contact);

        var invoice = await client.BillOrderOkAsync(order.Id());

        Assert.Equal("Thanks", invoice.GetProperty("notes").GetString());
        Assert.Equal(("DAP", "Zurich"), (invoice.GetProperty("incoterm").GetString(), invoice.GetProperty("incoterm_place").GetString()));
    }

    [Fact]
    public async Task FromOrder_WithPartialLines_BillsOnlyTheQuantitiesRequestedAndKeepsTheOrderOpen()
    {
        var world = await factory.SeedInvoicingWorldAsync("BillPartial");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var order = await client.CreateOrderWithRatesAsync(contact);

        var partial = await client.BillOrderOkAsync(order.Id(), new { lines = new[] { new { sales_order_item_id = order.LineId(0), quantity = 1m } } });
        var open = await client.GetOrderAsync(order.Id());
        var rest = await client.BillOrderOkAsync(order.Id());
        var closed = await client.GetOrderAsync(order.Id());

        Assert.Equal(("50.00", "11.00", "61.00"), (partial.GetProperty("total_net").GetString(), partial.GetProperty("total_tax").GetString(), partial.GetProperty("total_gross").GetString()));
        Assert.Equal("1.0000", Assert.Single(partial.GetProperty("items").EnumerateArray()).GetProperty("quantity").GetString());
        Assert.Equal("partially_billed", open.GetProperty("billing_status").GetString());
        Assert.Equal(["1.0000", "0.0000"], open.GetProperty("items").EnumerateArray().Select(i => i.GetProperty("quantity_invoiced").GetString()));
        Assert.Equal(("150.00", 2), (rest.GetProperty("total_net").GetString(), rest.GetProperty("items").GetArrayLength()));
        Assert.Equal("billed", closed.GetProperty("billing_status").GetString());
    }

    [Fact]
    public async Task FromOrder_DeductsTheDownPaymentsOnlyWhenTheInvoiceClosesTheOrder()
    {
        var world = await factory.SeedInvoicingWorldAsync("BillDeduct");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var order = await client.CreateOrderWithRatesAsync(contact);
        var deposit = await client.DownPaymentOkAsync(order.Id(), new { percentage = 50m });

        var partial = await client.BillOrderOkAsync(order.Id(), new { lines = new[] { new { sales_order_item_id = order.LineId(0), quantity = 1m } } });
        var final = await client.BillOrderOkAsync(order.Id());

        Assert.Equal("100.00", deposit.GetProperty("total_net").GetString());
        Assert.Equal(("50.00", 1), (partial.GetProperty("total_net").GetString(), partial.GetProperty("items").GetArrayLength()));
        Assert.Equal(("50.00", "5.00", "55.00"), (final.GetProperty("total_net").GetString(), final.GetProperty("total_tax").GetString(), final.GetProperty("total_gross").GetString()));
        var deductions = final.GetProperty("items").EnumerateArray().Where(i => i.GetProperty("deducted_invoice_item_id").ValueKind != JsonValueKind.Null).ToList();
        Assert.Equal(2, deductions.Count);
        Assert.All(deductions, line => Assert.StartsWith("Less: deposit invoice ", line.GetProperty("description").GetString(), StringComparison.Ordinal));
        Assert.All(deductions, line => Assert.Equal("-50.00", line.GetProperty("line_total").GetString()));
    }

    [Fact]
    public async Task FromOrder_WithAllTheLinesRequested_ClosesTheOrderAndDeductsTheDownPayments()
    {
        var world = await factory.SeedInvoicingWorldAsync("BillDeduct");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var order = await client.CreateOrderWithRatesAsync(contact);
        _ = await client.DownPaymentOkAsync(order.Id(), new { percentage = 50m });

        var final = await client.BillOrderOkAsync(order.Id(), new { lines = new[] { new { sales_order_item_id = order.LineId(0), quantity = 2m }, new { sales_order_item_id = order.LineId(1), quantity = 1m } } });
        var closed = await client.GetOrderAsync(order.Id());

        Assert.Equal("100.00", final.GetProperty("total_net").GetString());
        Assert.Equal(2, final.GetProperty("items").EnumerateArray().Count(i => i.GetProperty("deducted_invoice_item_id").ValueKind != JsonValueKind.Null));
        Assert.Equal("billed", closed.GetProperty("billing_status").GetString());
    }

    [Fact]
    public async Task FromOrder_AfterADeliveryNoteWasInvoiced_BillsOnlyWhatIsStillOpen()
    {
        var world = await factory.SeedInvoicingWorldAsync("BillRest");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var order = await client.CreateConfirmedOrderAsync(contact, 5m, 1m);
        var note = await client.ShipOkAsync(order.Id(), new { lines = new Dictionary<string, decimal> { [order.LineId(0)] = 2m } });
        _ = await client.BillNoteOkAsync(note.Id());

        var rest = await client.BillOrderOkAsync(order.Id());

        Assert.Equal(["1.0000", "3.0000"], rest.GetProperty("items").EnumerateArray().Select(i => i.GetProperty("quantity").GetString()).Order(StringComparer.Ordinal));
        Assert.Equal("200.00", rest.GetProperty("total_net").GetString());
    }

    [Fact]
    public async Task FromOrder_WithInvalidPartialLines_IsRefusedAndBillsNothing()
    {
        var world = await factory.SeedInvoicingWorldAsync("BillPartial");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var order = await client.CreateOrderWithRatesAsync(contact);
        var other = await client.CreateOrderWithRatesAsync(contact);

        using var tooMuch = await client.BillOrderAsync(order.Id(), new { lines = new[] { new { sales_order_item_id = order.LineId(0), quantity = 3m } } });
        using var foreign = await client.BillOrderAsync(order.Id(), new { lines = new[] { new { sales_order_item_id = other.LineId(0), quantity = 1m } } });
        using var twice = await client.BillOrderAsync(order.Id(), new { lines = new[] { new { sales_order_item_id = order.LineId(0), quantity = 1.5m }, new { sales_order_item_id = order.LineId(0), quantity = 1m } } });
        var untouched = await client.GetOrderAsync(order.Id());

        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooMuch.StatusCode);
        Assert.True((await tooMuch.ReadJsonAsync()).HasError("lines.0.quantity"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreign.StatusCode);
        Assert.True((await foreign.ReadJsonAsync()).HasError("lines.0.sales_order_item_id"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, twice.StatusCode);
        Assert.True((await twice.ReadJsonAsync()).HasError("lines.1.quantity"));
        Assert.Equal("unbilled", untouched.GetProperty("billing_status").GetString());
    }

    [Fact]
    public async Task FromOrder_OfAnOrderAlreadyBilledOrCancelledOrUnknown_IsRefused()
    {
        var world = await factory.SeedInvoicingWorldAsync("BillRefused");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var billed = await client.CreateOrderWithRatesAsync(contact);
        var cancelled = await client.CreateOrderWithRatesAsync(contact);
        _ = await client.BillOrderOkAsync(billed.Id());
        await client.CancelOrderAsync(cancelled.Id());

        using var again = await client.BillOrderAsync(billed.Id());
        using var cancelledOrder = await client.BillOrderAsync(cancelled.Id());
        using var unknown = await client.BillOrderAsync(Guid.CreateVersion7().ToString());

        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.True((await again.ReadJsonAsync()).HasError("sales_order"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, cancelledOrder.StatusCode);
        Assert.True((await cancelledOrder.ReadJsonAsync()).HasError("sales_order"));
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task FromOrder_OfAnOrderWithAnActiveBillingPlan_IsRefused()
    {
        var world = await factory.SeedInvoicingWorldAsync("BillPlan");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var order = await client.CreateOrderWithRatesAsync(contact);
        await client.CreateBillingPlanAsync(order.Id());

        using var response = await client.BillOrderAsync(order.Id());
        using var partial = await client.BillOrderAsync(order.Id(), new { lines = new[] { new { sales_order_item_id = order.LineId(0), quantity = 1m } } });
        var untouched = await client.GetOrderAsync(order.Id());

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.True((await response.ReadJsonAsync()).HasError("sales_order"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, partial.StatusCode);
        Assert.Equal("unbilled", untouched.GetProperty("billing_status").GetString());
    }
}
