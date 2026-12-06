// <copyright file="InvoicingDownPaymentTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InvoicingDownPaymentTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task DownPayment_ByPercentage_BillsThatShareOfTheNetSplitOverTheVatRates()
    {
        var world = await factory.SeedInvoicingWorldAsync("DownPayment");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var order = await client.CreateOrderWithRatesAsync(contact);

        using var response = await client.DownPaymentAsync(order.Id(), new { percentage = 25m });
        var invoice = (await response.ReadJsonAsync()).GetProperty("data");
        var shown = await client.GetOrderAsync(order.Id());

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(("50.00", "8.00", "58.00"), (invoice.GetProperty("total_net").GetString(), invoice.GetProperty("total_tax").GetString(), invoice.GetProperty("total_gross").GetString()));
        Assert.Equal((true, "posted", order.Id()), (invoice.GetProperty("is_deposit").GetBoolean(), invoice.GetProperty("status").GetString(), invoice.GetProperty("sales_order_id").GetString()));
        var description = $"Deposit for order {order.GetProperty("order_number").GetString()} (25%)";
        Assert.Equal([description, description], invoice.Descriptions());
        Assert.Equal(["22.00", "10.00"], invoice.GetProperty("items").EnumerateArray().Select(i => i.GetProperty("tax_rate").GetString()));
        Assert.Equal(("MP05", "TP02"), (invoice.GetProperty("payment_method").GetString(), invoice.GetProperty("payment_terms").GetString()));
        Assert.Equal("unbilled", shown.GetProperty("billing_status").GetString());
    }

    [Fact]
    public async Task DownPayment_ByAmount_BillsThatNetAmountAndTakesTheOverrides()
    {
        var world = await factory.SeedInvoicingWorldAsync("DownPayment");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var order = await client.CreateOrderWithRatesAsync(contact);

        var invoice = await client.DownPaymentOkAsync(order.Id(), new
        {
            amount = 80m,
            date = "2026-03-01",
            due_date = "2026-03-20",
            notes = "Advance",
            payment_method = "MP08",
            payment_terms = "TP01",
            bank_name = "Example Bank",
            bank_iban = "CH9300762011623852957",
        });

        Assert.Equal(("80.00", "12.80", "92.80"), (invoice.GetProperty("total_net").GetString(), invoice.GetProperty("total_tax").GetString(), invoice.GetProperty("total_gross").GetString()));
        Assert.Equal($"Down payment for order {order.GetProperty("order_number").GetString()}", invoice.Descriptions()[0]);
        Assert.Equal(("2026-03-01", "2026-03-20", "Advance", "MP08", "TP01"), (invoice.GetProperty("date").GetString(), invoice.GetProperty("due_date").GetString(), invoice.GetProperty("notes").GetString(), invoice.GetProperty("payment_method").GetString(), invoice.GetProperty("payment_terms").GetString()));
        Assert.Equal(("Example Bank", "CH9300762011623852957"), (invoice.GetProperty("bank_name").GetString(), invoice.GetProperty("bank_iban").GetString()));
    }

    [Fact]
    public async Task DownPayment_OfTheWholeOrderTotal_IsAcceptedOnceAndNoMoreCanFollow()
    {
        var world = await factory.SeedInvoicingWorldAsync("DownPaymentLimit");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var order = await client.CreateOrderWithRatesAsync(contact);

        _ = await client.DownPaymentOkAsync(order.Id(), new { percentage = 60m });
        _ = await client.DownPaymentOkAsync(order.Id(), new { percentage = 40m });
        using var byPercentage = await client.DownPaymentAsync(order.Id(), new { percentage = 1m });
        using var byAmount = await client.DownPaymentAsync(order.Id(), new { amount = 0.01m });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, byPercentage.StatusCode);
        Assert.True((await byPercentage.ReadJsonAsync()).HasError("percentage"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, byAmount.StatusCode);
        Assert.True((await byAmount.ReadJsonAsync()).HasError("amount"));
    }

    [Fact]
    public async Task DownPayment_ByAmountAboveTheOrderNet_IsRefused()
    {
        var world = await factory.SeedInvoicingWorldAsync("DownPaymentLimit");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var order = await client.CreateOrderWithRatesAsync(contact);

        using var tooMuch = await client.DownPaymentAsync(order.Id(), new { amount = 200.01m });
        using var exact = await client.DownPaymentAsync(order.Id(), new { amount = 200m });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooMuch.StatusCode);
        Assert.True((await tooMuch.ReadJsonAsync()).HasError("amount"));
        Assert.Equal(HttpStatusCode.Created, exact.StatusCode);
    }

    [Fact]
    public async Task DownPayment_OfAnOrderBilledCancelledOrUnknown_IsRefused()
    {
        var world = await factory.SeedInvoicingWorldAsync("DownPaymentRefused");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var billed = await client.CreateOrderWithRatesAsync(contact);
        var cancelled = await client.CreateOrderWithRatesAsync(contact);
        _ = await client.BillOrderOkAsync(billed.Id());
        await client.CancelOrderAsync(cancelled.Id());

        using var billedOrder = await client.DownPaymentAsync(billed.Id(), new { percentage = 10m });
        using var cancelledOrder = await client.DownPaymentAsync(cancelled.Id(), new { percentage = 10m });
        using var unknown = await client.DownPaymentAsync(Guid.CreateVersion7().ToString(), new { percentage = 10m });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, billedOrder.StatusCode);
        Assert.True((await billedOrder.ReadJsonAsync()).HasError("sales_order"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, cancelledOrder.StatusCode);
        Assert.True((await cancelledOrder.ReadJsonAsync()).HasError("sales_order"));
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }
}
