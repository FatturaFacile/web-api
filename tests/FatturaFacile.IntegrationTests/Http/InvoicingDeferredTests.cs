// <copyright file="InvoicingDeferredTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Sales;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InvoicingDeferredTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Deferred_IssuesOneInvoiceForSeveralNotesAndMarksThemInvoiced()
    {
        var world = await factory.SeedInvoicingWorldAsync("Deferred");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var (firstOrder, firstNote) = await client.ShipNewOrderAsync(contact, 2m);
        var (secondOrder, secondNote) = await client.ShipNewOrderAsync(contact, 3m);

        using var response = await client.DeferredAsync(new { delivery_note_ids = new[] { firstNote.Id(), secondNote.Id() } });
        var invoice = (await response.ReadJsonAsync()).GetProperty("data");
        using var shownFirst = await client.GetAtAsync($"{DeliveryNotesTestSupport.Root}/{firstNote.Id()}");
        using var shownSecond = await client.GetAtAsync($"{DeliveryNotesTestSupport.Root}/{secondNote.Id()}");
        var billedFirst = await client.GetOrderAsync(firstOrder.Id());
        var billedSecond = await client.GetOrderAsync(secondOrder.Id());

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(("standard", "posted", "EUR"), (invoice.GetProperty("invoice_type").GetString(), invoice.GetProperty("status").GetString(), invoice.GetProperty("currency").GetString()));
        Assert.Equal(("250.00", "55.00", "305.00"), (invoice.GetProperty("total_net").GetString(), invoice.GetProperty("total_tax").GetString(), invoice.GetProperty("total_gross").GetString()));
        Assert.Equal(JsonValueKind.Null, invoice.GetProperty("sales_order_id").ValueKind);
        Assert.Equal(JsonValueKind.Null, invoice.GetProperty("delivery_note_id").ValueKind);
        var notes = invoice.GetProperty("notes").GetString()!;
        Assert.StartsWith("Deferred invoice of delivery notes ", notes, StringComparison.Ordinal);
        Assert.Contains(firstNote.GetProperty("ddt_number").GetString()!, notes, StringComparison.Ordinal);
        Assert.Contains(secondNote.GetProperty("ddt_number").GetString()!, notes, StringComparison.Ordinal);
        Assert.Equal(2, invoice.GetProperty("items").GetArrayLength());
        Assert.All(invoice.GetProperty("items").EnumerateArray(), item => Assert.NotEqual(JsonValueKind.Null, item.GetProperty("delivery_note_item_id").ValueKind));
        Assert.Equal("invoiced", (await shownFirst.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal("invoiced", (await shownSecond.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal("billed", billedFirst.GetProperty("billing_status").GetString());
        Assert.Equal("billed", billedSecond.GetProperty("billing_status").GetString());
    }

    [Fact]
    public async Task Deferred_ForASingleNote_KeepsTheLinksToTheOrderAndTheNote()
    {
        var world = await factory.SeedInvoicingWorldAsync("Deferred");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var (order, note) = await client.ShipNewOrderAsync(contact);

        var invoice = await client.DeferredOkAsync(new { delivery_note_ids = new[] { note.Id() } });

        Assert.Equal((order.Id(), note.Id()), (invoice.GetProperty("sales_order_id").GetString(), invoice.GetProperty("delivery_note_id").GetString()));
    }

    [Fact]
    public async Task Deferred_TakesTheOverridesTheCallerStates()
    {
        var world = await factory.SeedInvoicingWorldAsync("Deferred");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var (_, note) = await client.ShipNewOrderAsync(contact);

        var invoice = await client.DeferredOkAsync(new
        {
            delivery_note_ids = new[] { note.Id() },
            date = "2026-03-31",
            due_date = "2026-04-30",
            notes = "Monthly invoice",
            payment_method = "MP08",
            payment_terms = "TP01",
            bank_name = "Example Bank",
            bank_iban = "CH9300762011623852957",
        });

        Assert.Equal(("2026-03-31", "2026-04-30", "Monthly invoice"), (invoice.GetProperty("date").GetString(), invoice.GetProperty("due_date").GetString(), invoice.GetProperty("notes").GetString()));
        Assert.Equal(("MP08", "TP01", "Example Bank", "CH9300762011623852957"), (invoice.GetProperty("payment_method").GetString(), invoice.GetProperty("payment_terms").GetString(), invoice.GetProperty("bank_name").GetString(), invoice.GetProperty("bank_iban").GetString()));
    }

    [Fact]
    public async Task Deferred_RefusesNotesOfDifferentCustomersNotDispatchedOrInDifferentCurrencies()
    {
        var world = await factory.SeedInvoicingWorldAsync("DeferredRefused");
        var acme = await factory.AddContactAsync(world.Tenant, "Acme");
        var beta = await factory.AddContactAsync(world.Tenant, "Beta");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var (_, acmeNote) = await client.ShipNewOrderAsync(acme);
        var (_, betaNote) = await client.ShipNewOrderAsync(beta);
        var francOrder = await client.CreateOrderInCurrencyAsync(acme, "CHF");
        var francNote = await client.ShipOkAsync(francOrder.Id());
        var draftNote = await factory.SeedNoteAsync(world.Tenant, acme, orderId: null, orderItemId: null, 1m);

        using var customers = await client.DeferredAsync(new { delivery_note_ids = new[] { acmeNote.Id(), betaNote.Id() } });
        using var draft = await client.DeferredAsync(new { delivery_note_ids = new[] { acmeNote.Id(), draftNote.ToString() } });
        using var currencies = await client.DeferredAsync(new { delivery_note_ids = new[] { acmeNote.Id(), francNote.Id() } });
        using var shown = await client.GetAtAsync($"{DeliveryNotesTestSupport.Root}/{acmeNote.Id()}");

        foreach (var response in new[] { customers, draft, currencies })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
            Assert.True((await response.ReadJsonAsync()).HasError("delivery_note_ids"));
        }

        Assert.Equal("issued", (await shown.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
    }

    [Fact]
    public async Task Deferred_OfANoteAlreadyInvoiced_IsRefused()
    {
        var world = await factory.SeedInvoicingWorldAsync("DeferredRefused");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var (_, note) = await client.ShipNewOrderAsync(contact);
        _ = await client.BillNoteOkAsync(note.Id());

        using var response = await client.DeferredAsync(new { delivery_note_ids = new[] { note.Id() } });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.True((await response.ReadJsonAsync()).HasError("delivery_note_ids"));
    }

    [Fact]
    public async Task DeferredRun_IssuesOneInvoicePerCustomerForTheNotesDispatchedUpToTheDate()
    {
        var world = await factory.SeedInvoicingWorldAsync("DeferredRun");
        var acme = await factory.AddContactAsync(world.Tenant, "Acme");
        var beta = await factory.AddContactAsync(world.Tenant, "Beta");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await factory.SeedNoteAsync(world.Tenant, acme, orderId: null, orderItemId: null, 1m, DeliveryNoteStatus.Issued);
        _ = await factory.SeedNoteAsync(world.Tenant, acme, orderId: null, orderItemId: null, 1m, DeliveryNoteStatus.Issued);
        _ = await factory.SeedNoteAsync(world.Tenant, beta, orderId: null, orderItemId: null, 1m, DeliveryNoteStatus.Issued);
        _ = await factory.SeedNoteAsync(world.Tenant, beta, orderId: null, orderItemId: null, 1m);
        var (_, late) = await client.ShipNewOrderAsync(acme);

        var run = await client.DeferredRunOkAsync(new { up_to_date = "2026-03-31" });
        var rerun = await client.DeferredRunOkAsync(new { up_to_date = "2026-03-31" });
        var rest = await client.DeferredRunOkAsync(new { up_to_date = "2030-06-30" });

        var invoices = run.GetProperty("invoices").EnumerateArray().ToList();
        Assert.Empty(run.GetProperty("errors").EnumerateArray());
        Assert.Equal(2, invoices.Count);
        var acmeInvoice = Assert.Single(invoices, i => string.Equals(i.GetProperty("contact_id").GetString(), acme.ToString(), StringComparison.Ordinal));
        var betaInvoice = Assert.Single(invoices, i => string.Equals(i.GetProperty("contact_id").GetString(), beta.ToString(), StringComparison.Ordinal));
        Assert.Equal((2, "100.00"), (acmeInvoice.GetProperty("items").GetArrayLength(), acmeInvoice.GetProperty("total_net").GetString()));
        Assert.Equal((1, "50.00"), (betaInvoice.GetProperty("items").GetArrayLength(), betaInvoice.GetProperty("total_net").GetString()));
        Assert.All(invoices, invoice => Assert.Equal("posted", invoice.GetProperty("status").GetString()));
        Assert.Empty(rerun.GetProperty("invoices").EnumerateArray());
        var lateInvoice = Assert.Single(rest.GetProperty("invoices").EnumerateArray());
        Assert.Equal(late.Id(), lateInvoice.GetProperty("delivery_note_id").GetString());
    }

    [Fact]
    public async Task DeferredRun_CanBeRestrictedToOneCustomer()
    {
        var world = await factory.SeedInvoicingWorldAsync("DeferredRun");
        var acme = await factory.AddContactAsync(world.Tenant, "Acme");
        var beta = await factory.AddContactAsync(world.Tenant, "Beta");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await factory.SeedNoteAsync(world.Tenant, acme, orderId: null, orderItemId: null, 1m, DeliveryNoteStatus.Issued);
        _ = await factory.SeedNoteAsync(world.Tenant, beta, orderId: null, orderItemId: null, 1m, DeliveryNoteStatus.Issued);

        var onlyBeta = await client.DeferredRunOkAsync(new { up_to_date = "2026-03-31", contact_id = beta });
        var others = await client.DeferredRunOkAsync(new { up_to_date = "2026-03-31" });

        Assert.Equal(beta.ToString(), Assert.Single(onlyBeta.GetProperty("invoices").EnumerateArray()).GetProperty("contact_id").GetString());
        Assert.Equal(acme.ToString(), Assert.Single(others.GetProperty("invoices").EnumerateArray()).GetProperty("contact_id").GetString());
    }

    [Fact]
    public async Task DeferredRun_WithNothingToBill_ReturnsEmptyLists()
    {
        var world = await factory.SeedInvoicingWorldAsync("DeferredRunEmpty");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await factory.SeedNoteAsync(world.Tenant, contact, orderId: null, orderItemId: null, 1m, DeliveryNoteStatus.Issued);

        var before = await client.DeferredRunOkAsync(new { up_to_date = "2026-02-28" });

        Assert.Empty(before.GetProperty("invoices").EnumerateArray());
        Assert.Empty(before.GetProperty("errors").EnumerateArray());
    }

    [Fact]
    public async Task DeferredRun_IssuesTheInvoicesWithTheDateAndTheDueDateGiven()
    {
        var world = await factory.SeedInvoicingWorldAsync("DeferredRunDates");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await factory.SeedNoteAsync(world.Tenant, contact, orderId: null, orderItemId: null, 1m, DeliveryNoteStatus.Issued);

        var run = await client.DeferredRunOkAsync(new { up_to_date = "2026-03-31", date = "2026-03-31", due_date = "2026-04-30" });

        var invoice = Assert.Single(run.GetProperty("invoices").EnumerateArray());
        Assert.Equal(("2026-03-31", "2026-04-30"), (invoice.GetProperty("date").GetString(), invoice.GetProperty("due_date").GetString()));
    }

    [Fact]
    public async Task DeferredRun_ReportsTheGroupItCannotInvoiceAndBillsTheOthers()
    {
        var world = await factory.SeedCatalogWorldAsync("DeferredRunRates");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var euroOrder = await client.CreateOrderInCurrencyAsync(contact, "EUR");
        var euroNote = await client.ShipOkAsync(euroOrder.Id());
        var francOrder = await client.CreateOrderInCurrencyAsync(contact, "CHF");
        var francNote = await client.ShipOkAsync(francOrder.Id());

        var run = await client.DeferredRunOkAsync(new { up_to_date = "2030-06-30" });
        // The ledger of the world is open up to two years ahead, so the later date stays inside it
        await factory.SeedExchangeRateAsync(world.Tenant, "EUR", "CHF", new DateOnly(2028, 6, 28), 0.95m);
        var retry = await client.DeferredRunOkAsync(new { up_to_date = "2028-06-30", date = "2028-06-30" });

        var issued = Assert.Single(run.GetProperty("invoices").EnumerateArray());
        Assert.Equal((francNote.Id(), "CHF"), (issued.GetProperty("delivery_note_id").GetString(), issued.GetProperty("currency").GetString()));
        var error = Assert.Single(run.GetProperty("errors").EnumerateArray());
        Assert.Equal(contact.ToString(), error.GetProperty("contact_id").GetString());
        Assert.Equal([euroNote.Id()], error.GetProperty("delivery_note_ids").EnumerateArray().Select(id => id.GetString()));
        Assert.Contains("EUR/CHF", error.GetProperty("message").GetString(), StringComparison.Ordinal);
        var recovered = Assert.Single(retry.GetProperty("invoices").EnumerateArray());
        Assert.Equal((euroNote.Id(), "0.950000", "exchange_rate_service"), (recovered.GetProperty("delivery_note_id").GetString(), recovered.GetProperty("exchange_rate").GetString(), recovered.GetProperty("exchange_rate_source").GetString()));
        Assert.Empty(retry.GetProperty("errors").EnumerateArray());
    }
}
