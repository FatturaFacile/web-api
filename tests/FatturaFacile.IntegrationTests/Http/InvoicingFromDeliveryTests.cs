// <copyright file="InvoicingFromDeliveryTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Sales;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InvoicingFromDeliveryTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task FromDelivery_InvoicesTheNoteBillsTheOrderLinesAndMarksTheNoteInvoiced()
    {
        var world = await factory.SeedInvoicingWorldAsync("BillNote");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var (order, note) = await client.ShipNewOrderAsync(contact, 2m);

        using var response = await client.BillNoteAsync(note.Id());
        var invoice = (await response.ReadJsonAsync()).GetProperty("data");
        using var shownNote = await client.GetAtAsync($"{DeliveryNotesTestSupport.Root}/{note.Id()}");
        var billedOrder = await client.GetOrderAsync(order.Id());

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(("standard", "posted", note.Id(), order.Id(), "EUR"), (invoice.GetProperty("invoice_type").GetString(), invoice.GetProperty("status").GetString(), invoice.GetProperty("delivery_note_id").GetString(), invoice.GetProperty("sales_order_id").GetString(), invoice.GetProperty("currency").GetString()));
        Assert.Equal(("100.00", "22.00", "122.00"), (invoice.GetProperty("total_net").GetString(), invoice.GetProperty("total_tax").GetString(), invoice.GetProperty("total_gross").GetString()));
        Assert.Equal(("MP05", "TP02"), (invoice.GetProperty("payment_method").GetString(), invoice.GetProperty("payment_terms").GetString()));
        Assert.Equal($"Generated from Delivery Note {note.GetProperty("ddt_number").GetString()}", invoice.GetProperty("notes").GetString());
        Assert.Equal(30, invoice.DateOf("due_date").DayNumber - invoice.DateOf("date").DayNumber);
        var line = Assert.Single(invoice.GetProperty("items").EnumerateArray());
        Assert.Equal(note.GetProperty("items")[0].Id(), line.GetProperty("delivery_note_item_id").GetString());
        Assert.Equal(order.LineId(0), line.GetProperty("sales_order_item_id").GetString());
        Assert.Equal("invoiced", (await shownNote.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal("billed", billedOrder.GetProperty("billing_status").GetString());
    }

    [Fact]
    public async Task FromDelivery_TakesTheOverridesTheCallerStates()
    {
        var world = await factory.SeedInvoicingWorldAsync("BillNote");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var (_, note) = await client.ShipNewOrderAsync(contact);

        var invoice = await client.BillNoteOkAsync(note.Id(), new
        {
            date = "2026-03-01",
            due_date = "2026-05-01",
            notes = "Goods delivered",
            payment_method = "MP08",
            payment_terms = "TP01",
            bank_name = "Example Bank",
            bank_iban = "CH9300762011623852957",
        });

        Assert.Equal(("INV-2026-0001", "2026-03-01", "2026-05-01", "Goods delivered"), (invoice.GetProperty("invoice_number").GetString(), invoice.GetProperty("date").GetString(), invoice.GetProperty("due_date").GetString(), invoice.GetProperty("notes").GetString()));
        Assert.Equal(("MP08", "TP01", "Example Bank", "CH9300762011623852957"), (invoice.GetProperty("payment_method").GetString(), invoice.GetProperty("payment_terms").GetString(), invoice.GetProperty("bank_name").GetString(), invoice.GetProperty("bank_iban").GetString()));
    }

    [Fact]
    public async Task FromDelivery_OfANoteWithoutAnOrder_InvoicesItInEuro()
    {
        var world = await factory.SeedInvoicingWorldAsync("BillNote");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var noteId = await factory.SeedNoteAsync(world.Tenant, contact, orderId: null, orderItemId: null, 3m);

        var invoice = await client.BillNoteOkAsync(noteId.ToString());

        Assert.Equal(("EUR", "150.00", noteId.ToString()), (invoice.GetProperty("currency").GetString(), invoice.GetProperty("total_net").GetString(), invoice.GetProperty("delivery_note_id").GetString()));
        Assert.Equal(JsonValueKind.Null, invoice.GetProperty("sales_order_id").ValueKind);
        Assert.Equal(["Seeded line"], invoice.Descriptions());
    }

    [Fact]
    public async Task FromDelivery_OfTheNotesOfAPartiallyShippedOrder_ClosesTheOrderOnTheLastOne()
    {
        var world = await factory.SeedInvoicingWorldAsync("BillNotes");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var order = await client.CreateConfirmedOrderAsync(contact, 5m, 1m);
        var first = await client.ShipOkAsync(order.Id(), new { lines = new Dictionary<string, decimal> { [order.LineId(0)] = 2m } });
        var second = await client.ShipOkAsync(order.Id());

        _ = await client.BillNoteOkAsync(first.Id());
        var partial = await client.GetOrderAsync(order.Id());
        var rest = await client.BillNoteOkAsync(second.Id());
        var closed = await client.GetOrderAsync(order.Id());

        Assert.Equal("partially_billed", partial.GetProperty("billing_status").GetString());
        Assert.Equal("200.00", rest.GetProperty("total_net").GetString());
        Assert.Equal("billed", closed.GetProperty("billing_status").GetString());
    }

    [Fact]
    public async Task FromDelivery_OfANoteAlreadyInvoicedOrUnknown_IsRefused()
    {
        var world = await factory.SeedInvoicingWorldAsync("BillNoteRefused");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var (_, note) = await client.ShipNewOrderAsync(contact);
        var invoicedNote = await factory.SeedNoteAsync(world.Tenant, contact, orderId: null, orderItemId: null, 1m, DeliveryNoteStatus.Invoiced);
        _ = await client.BillNoteOkAsync(note.Id());

        using var again = await client.BillNoteAsync(note.Id());
        using var invoiced = await client.BillNoteAsync(invoicedNote.ToString());
        using var unknown = await client.BillNoteAsync(Guid.CreateVersion7().ToString());

        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.True((await again.ReadJsonAsync()).HasError("delivery_note"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invoiced.StatusCode);
        Assert.True((await invoiced.ReadJsonAsync()).HasError("delivery_note"));
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }
}
