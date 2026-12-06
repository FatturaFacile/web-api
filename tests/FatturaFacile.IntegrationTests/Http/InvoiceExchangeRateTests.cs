// <copyright file="InvoiceExchangeRateTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InvoiceExchangeRateTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = InvoicesTestSupport.Root;

    [Fact]
    public async Task Create_KeepsTheRateTheRequestStatesEvenWhenARateRowExists()
    {
        var world = await factory.SeedCatalogWorldAsync("InvoiceRates");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        await factory.SeedExchangeRateAsync(world.Tenant, "EUR", "CHF", new DateOnly(2026, 3, 1), 0.5m);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var invoice = await client.CreateInvoiceAsync(InvoiceBody(contact, "EUR", "2026-03-01", 0.97m));

        Assert.Equal(("0.970000", "document"), (invoice.GetProperty("exchange_rate").GetString(), invoice.GetProperty("exchange_rate_source").GetString()));
        Assert.Equal(JsonValueKind.Null, invoice.GetProperty("exchange_rate_date").ValueKind);
    }

    [Fact]
    public async Task Create_LooksTheRateUpOnTheDateOrTheLatestEarlierOneWithinFiveDays()
    {
        var world = await factory.SeedCatalogWorldAsync("InvoiceRates");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        await factory.SeedExchangeRateAsync(world.Tenant, "EUR", "CHF", new DateOnly(2026, 3, 1), 0.95m);
        await factory.SeedExchangeRateAsync(world.Tenant, "EUR", "CHF", new DateOnly(2026, 3, 3), 0.96m);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var beforeTheNewerRate = await client.CreateInvoiceAsync(InvoiceBody(contact, "EUR", "2026-03-02"));
        var onTheNewerRate = await client.CreateInvoiceAsync(InvoiceBody(contact, "EUR", "2026-03-03"));
        var afterTheNewerRate = await client.CreateInvoiceAsync(InvoiceBody(contact, "EUR", "2026-03-04"));
        var onTheLastDayOfTheWindow = await client.CreateInvoiceAsync(InvoiceBody(contact, "EUR", "2026-03-08"));

        Assert.Equal(("0.950000", "exchange_rate_service", "2026-03-01"), Frozen(beforeTheNewerRate));
        Assert.Equal(("0.960000", "exchange_rate_service", "2026-03-03"), Frozen(onTheNewerRate));
        Assert.Equal(("0.960000", "exchange_rate_service", "2026-03-03"), Frozen(afterTheNewerRate));
        Assert.Equal(("0.960000", "exchange_rate_service", "2026-03-03"), Frozen(onTheLastDayOfTheWindow));
    }

    [Fact]
    public async Task Create_WithoutARateInTheWindow_IsRefusedWithExchangeRateMissing()
    {
        var world = await factory.SeedCatalogWorldAsync("InvoiceRates");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        await factory.SeedExchangeRateAsync(world.Tenant, "EUR", "CHF", new DateOnly(2026, 3, 3), 0.96m);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var tooLate = await client.PostAsJsonAsync(Root, InvoiceBody(contact, "EUR", "2026-03-09"));
        using var beforeTheRate = await client.PostAsJsonAsync(Root, InvoiceBody(contact, "EUR", "2026-03-02"));
        using var otherCurrency = await client.PostAsJsonAsync(Root, InvoiceBody(contact, "USD", "2026-03-03"));
        using var list = await client.GetAtAsync(Root);

        foreach (var response in new[] { tooLate, beforeTheRate, otherCurrency })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
            Assert.Equal("exchange_rate_missing", (await response.ReadJsonAsync()).RuleCode());
        }

        Assert.Equal(0, (await list.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
    }

    [Fact]
    public async Task Create_WithTheInvertedRateRow_InvertsIt()
    {
        var world = await factory.SeedCatalogWorldAsync("InvoiceRates");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        await factory.SeedExchangeRateAsync(world.Tenant, "CHF", "EUR", new DateOnly(2026, 3, 1), 1.25m);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var invoice = await client.CreateInvoiceAsync(InvoiceBody(contact, "EUR", "2026-03-02"));

        Assert.Equal(("0.800000", "exchange_rate_service", "2026-03-01"), Frozen(invoice));
    }

    [Fact]
    public async Task Create_CrossesTheRatesThroughTheEuro()
    {
        var world = await factory.SeedCatalogWorldAsync("InvoiceRates");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        await factory.SeedExchangeRateAsync(world.Tenant, "USD", "EUR", new DateOnly(2026, 3, 1), 0.9m);
        await factory.SeedExchangeRateAsync(world.Tenant, "EUR", "CHF", new DateOnly(2026, 3, 2), 0.95m);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var invoice = await client.CreateInvoiceAsync(InvoiceBody(contact, "USD", "2026-03-03"));

        Assert.Equal(("0.855000", "exchange_rate_service", "2026-03-01"), Frozen(invoice));
    }

    [Fact]
    public async Task Create_InTheAccountingCurrency_TakesTheRateOne()
    {
        var world = await factory.SeedCatalogWorldAsync("InvoiceRates");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var invoice = await client.CreateInvoiceAsync(InvoiceBody(contact, "CHF", "2026-03-01"));

        Assert.Equal(("1.000000", "accounting_currency", "2026-03-01"), Frozen(invoice));
    }

    [Fact]
    public async Task Create_OfAProformaNeedsNoRateButItsConversionDoes()
    {
        var world = await factory.SeedCatalogWorldAsync("InvoiceRates");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var withoutRate = await client.CreateInvoiceAsync(InvoiceBody(contact, "EUR", "2026-03-01", type: "proforma"));
        var withRate = await client.CreateInvoiceAsync(InvoiceBody(contact, "EUR", "2026-03-01", 0.93m, "proforma"));

        using var refused = await client.PostAsJsonAsync($"{Root}/{withoutRate.Id()}/convert-proforma", new { });
        using var converted = await client.PostAsJsonAsync($"{Root}/{withRate.Id()}/convert-proforma", new { });
        var invoice = (await converted.ReadJsonAsync()).GetProperty("data");

        Assert.Equal("draft", withoutRate.GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, refused.StatusCode);
        Assert.Equal("exchange_rate_missing", (await refused.ReadJsonAsync()).RuleCode());
        Assert.Equal(HttpStatusCode.Created, converted.StatusCode);
        Assert.Equal(("0.930000", "document"), (invoice.GetProperty("exchange_rate").GetString(), invoice.GetProperty("exchange_rate_source").GetString()));
    }

    [Fact]
    public async Task CreditNote_InheritsTheFrozenRateOfTheInvoice()
    {
        var world = await factory.SeedCatalogWorldAsync("InvoiceRates");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        await factory.SeedExchangeRateAsync(world.Tenant, "EUR", "CHF", new DateOnly(2026, 3, 1), 0.95m);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var original = await client.CreateInvoiceAsync(InvoiceBody(contact, "EUR", "2026-03-01"));

        var note = await client.CreateAsync(InvoicingTestSupport.CreditNotesRoot, new { original_invoice_id = original.Id(), date = "2026-04-01", items = new[] { new { description = "Return", quantity = 1, unit_price = 50, tax_rate = 22 } } });

        Assert.Equal(("0.950000", "exchange_rate_service", "2026-03-01"), Frozen(note));
    }

    [Fact]
    public async Task IssuedInvoice_KeepsItsFrozenRateWhenNewerRatesAppear()
    {
        var world = await factory.SeedCatalogWorldAsync("InvoiceRates");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        await factory.SeedExchangeRateAsync(world.Tenant, "EUR", "CHF", new DateOnly(2026, 3, 1), 0.95m);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var invoice = await client.CreateInvoiceAsync(InvoiceBody(contact, "EUR", "2026-03-01"));

        await factory.SeedExchangeRateAsync(world.Tenant, "EUR", "CHF", new DateOnly(2026, 3, 2), 0.5m);
        using var posted = await client.PostInvoiceAsync(invoice.Id());
        var shown = await client.GetInvoiceAsync(invoice.Id());

        Assert.Equal(HttpStatusCode.OK, posted.StatusCode);
        Assert.Equal(("0.950000", "exchange_rate_service", "2026-03-01"), Frozen((await posted.ReadJsonAsync()).GetProperty("data")));
        Assert.Equal(("0.950000", "exchange_rate_service", "2026-03-01"), Frozen(shown));
    }

    [Fact]
    public async Task Billing_OfAnOrderInAForeignCurrencyWithoutARate_IsRefusedAndLeavesTheOrderUnbilled()
    {
        var world = await factory.SeedCatalogWorldAsync("BillRates");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var order = await client.CreateOrderInCurrencyAsync(contact, "EUR");
        var other = await client.CreateOrderInCurrencyAsync(contact, "EUR");

        using var invoice = await client.BillOrderAsync(order.Id(), new { date = "2026-03-10" });
        using var deposit = await client.DownPaymentAsync(other.Id(), new { percentage = 10m, date = "2026-03-10" });
        var untouched = await client.GetOrderAsync(order.Id());
        await factory.SeedExchangeRateAsync(world.Tenant, "EUR", "CHF", new DateOnly(2026, 3, 5), 0.95m);
        var billed = await client.BillOrderOkAsync(order.Id(), new { date = "2026-03-10" });
        var advance = await client.DownPaymentOkAsync(other.Id(), new { percentage = 10m, date = "2026-03-10" });

        foreach (var response in new[] { invoice, deposit })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
            Assert.Equal("exchange_rate_missing", (await response.ReadJsonAsync()).RuleCode());
        }

        Assert.Equal("unbilled", untouched.GetProperty("billing_status").GetString());
        Assert.Equal(("0.950000", "exchange_rate_service", "2026-03-05"), Frozen(billed));
        Assert.Equal(("0.950000", "exchange_rate_service", "2026-03-05"), Frozen(advance));
    }

    [Fact]
    public async Task Billing_OfADeliveryNoteInAForeignCurrencyWithoutARate_IsRefusedAndLeavesTheNoteIssued()
    {
        var world = await factory.SeedCatalogWorldAsync("BillRates");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var (_, note) = await client.ShipNewOrderAsync(contact);
        var (_, deferredNote) = await client.ShipNewOrderAsync(contact);

        using var invoice = await client.BillNoteAsync(note.Id(), new { date = "2026-03-10" });
        using var deferred = await client.DeferredAsync(new { delivery_note_ids = new[] { deferredNote.Id() }, date = "2026-03-10" });
        using var shown = await client.GetAtAsync($"{DeliveryNotesTestSupport.Root}/{note.Id()}");
        await factory.SeedExchangeRateAsync(world.Tenant, "EUR", "CHF", new DateOnly(2026, 3, 10), 0.95m);
        var billed = await client.BillNoteOkAsync(note.Id(), new { date = "2026-03-10" });
        var deferredInvoice = await client.DeferredOkAsync(new { delivery_note_ids = new[] { deferredNote.Id() }, date = "2026-03-10" });

        foreach (var response in new[] { invoice, deferred })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
            Assert.Equal("exchange_rate_missing", (await response.ReadJsonAsync()).RuleCode());
        }

        Assert.Equal("issued", (await shown.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(("0.950000", "exchange_rate_service", "2026-03-10"), Frozen(billed));
        Assert.Equal(("0.950000", "exchange_rate_service", "2026-03-10"), Frozen(deferredInvoice));
    }

    private static (string Rate, string Source, string? Date) Frozen(JsonElement invoice) =>
        (invoice.GetProperty("exchange_rate").GetString()!, invoice.GetProperty("exchange_rate_source").GetString()!, invoice.GetProperty("exchange_rate_date").GetString());

    private static Dictionary<string, object?> InvoiceBody(Guid contact, string currency, string date, decimal? exchangeRate = null, string type = "standard")
    {
        var body = new Dictionary<string, object?>(StringComparer.Ordinal)
        {
            ["contact_id"] = contact,
            ["invoice_type"] = type,
            ["date"] = date,
            ["currency"] = currency,
            ["jurisdiction"] = "IT",
            ["items"] = new[] { new { description = "Widget", quantity = 2m, unit_price = 50m, tax_rate = 22m } },
        };
        if (exchangeRate is { } rate)
        {
            body["exchange_rate"] = rate;
        }

        return body;
    }
}
