// <copyright file="SalesReturnsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class SalesReturnsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = SalesReturnsTestSupport.Root;

    [Fact]
    public async Task Create_FromAnIssuedDeliveryNote_RecordsARequestedReturn()
    {
        var world = await factory.SeedCatalogWorldAsync("ReturnsNote");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var note = await client.ShipNoteAsync(contact);
        var line = note.GetProperty("items")[0];

        using var response = await client.PostAsJsonAsync(Root, SalesReturnsTestSupport.NoteBody(note.Id(), line.Id(), 1m));
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        using var show = await client.GetAtAsync($"{Root}/{data.Id()}");
        var shown = (await show.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.StartsWith("RMA-", data.GetProperty("return_number").GetString(), StringComparison.Ordinal);
        Assert.Equal(("requested", note.Id(), contact.ToString()), (data.GetProperty("status").GetString(), data.GetProperty("delivery_note_id").GetString(), data.GetProperty("contact_id").GetString()));
        Assert.Equal(note.GetProperty("sales_order_id").GetString(), data.GetProperty("sales_order_id").GetString());
        var item = Assert.Single(data.GetProperty("items").EnumerateArray());
        Assert.Equal((1m, 0m, line.Id()), (item.GetProperty("quantity").AsDecimal(), item.GetProperty("quantity_received").AsDecimal(), item.GetProperty("delivery_note_item_id").GetString()));
        Assert.Equal(HttpStatusCode.OK, show.StatusCode);
        Assert.Equal(data.Id(), shown.Id());
        Assert.Equal("Acme", shown.GetProperty("contact").GetProperty("name").GetString());
    }

    [Fact]
    public async Task Create_FromAPostedInvoice_CopiesThePriceOfTheLine()
    {
        var world = await factory.SeedCatalogWorldAsync("ReturnsInvoice");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var (invoice, created) = await client.RequestFromInvoiceWithInvoiceAsync(contact, 2m);

        var item = Assert.Single(created.GetProperty("items").EnumerateArray());

        Assert.Equal(invoice.Id(), created.GetProperty("invoice_id").GetString());
        Assert.Equal(invoice.GetProperty("items")[0].Id(), item.GetProperty("invoice_item_id").GetString());
        Assert.Equal((2m, 50m, 22m), (item.GetProperty("quantity").AsDecimal(), item.GetProperty("unit_price").AsDecimal(), item.GetProperty("tax_rate").AsDecimal()));
    }

    [Fact]
    public async Task Create_WithInvalidInput_IsRefused()
    {
        var world = await factory.SeedCatalogWorldAsync("ReturnsInvalid");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var note = await client.ShipNoteAsync(contact);
        var noteLine = note.GetProperty("items")[0].Id();
        var invoice = await client.CreateInvoiceAsync(contact);
        var invoiceLine = invoice.GetProperty("items")[0].Id();

        using var empty = await client.PostAsJsonAsync(Root, new { });
        using var unknownNote = await client.PostAsJsonAsync(Root, SalesReturnsTestSupport.NoteBody(Guid.CreateVersion7().ToString(), noteLine));
        using var unknownInvoice = await client.PostAsJsonAsync(Root, SalesReturnsTestSupport.InvoiceBody(Guid.CreateVersion7().ToString(), invoiceLine));
        using var reason = await client.PostAsJsonAsync(Root, SalesReturnsTestSupport.NoteBody(note.Id(), noteLine, 1m, new string('r', 501)));
        using var noItems = await client.PostAsJsonAsync(Root, new { delivery_note_id = note.Id(), reason = "x", items = Array.Empty<object>() });
        using var zero = await client.PostAsJsonAsync(Root, SalesReturnsTestSupport.NoteBody(note.Id(), noteLine, 0m));
        using var exceeds = await client.PostAsJsonAsync(Root, SalesReturnsTestSupport.NoteBody(note.Id(), noteLine, 3m));
        using var foreignLine = await client.PostAsJsonAsync(Root, SalesReturnsTestSupport.NoteBody(note.Id(), Guid.CreateVersion7().ToString()));
        using var invoiceForeignLine = await client.PostAsJsonAsync(Root, SalesReturnsTestSupport.InvoiceBody(invoice.Id(), Guid.CreateVersion7().ToString()));
        using var warehouse = await client.PostAsJsonAsync(Root, new { delivery_note_id = note.Id(), warehouse_id = Guid.CreateVersion7(), reason = "x", items = new[] { new { delivery_note_item_id = noteLine, quantity = 1 } } });
        using var malformed = await client.PostAsJsonAsync(Root, new { delivery_note_id = "nope", reason = "x", items = new[] { new { delivery_note_item_id = noteLine, quantity = "many" } } });

        foreach (var response in new[] { empty, unknownNote, unknownInvoice, reason, noItems, zero, exceeds, foreignLine, invoiceForeignLine, warehouse, malformed })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }

        var emptyBody = await empty.ReadJsonAsync();
        Assert.True(emptyBody.HasError("delivery_note_id") && emptyBody.HasError("invoice_id") && emptyBody.HasError("reason") && emptyBody.HasError("items"));
        Assert.True((await unknownNote.ReadJsonAsync()).HasError("delivery_note_id"));
        Assert.True((await unknownInvoice.ReadJsonAsync()).HasError("invoice_id"));
        Assert.True((await reason.ReadJsonAsync()).HasError("reason"));
        Assert.True((await noItems.ReadJsonAsync()).HasError("items"));
        Assert.True((await zero.ReadJsonAsync()).HasError("items.0.quantity"));
        Assert.True((await exceeds.ReadJsonAsync()).HasError("items"));
        Assert.True((await foreignLine.ReadJsonAsync()).HasError("items.0.delivery_note_item_id"));
        Assert.True((await invoiceForeignLine.ReadJsonAsync()).HasError("items.0.invoice_item_id"));
        Assert.True((await warehouse.ReadJsonAsync()).HasError("warehouse_id"));
        Assert.True((await malformed.ReadJsonAsync()).HasError("items.0.quantity"));
    }

    [Fact]
    public async Task Create_FromADraftNoteOrAProformaInvoice_IsRefused()
    {
        var world = await factory.SeedCatalogWorldAsync("ReturnsSources");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var order = await client.CreateConfirmedOrderAsync(contact, 2m);
        var draft = await factory.SeedNoteAsync(world.Tenant, contact, order.Id(), order.GetProperty("items")[0].Id(), 1m);
        var draftLine = await factory.InGlobalScopeAsync(async ctx => (await ctx.DeliveryNoteItems.IgnoreQueryFilters().SingleAsync(i => i.DeliveryNoteId == draft)).Id);
        var proforma = await client.CreateInvoiceAsync(contact, "proforma");

        using var note = await client.PostAsJsonAsync(Root, SalesReturnsTestSupport.NoteBody(draft.ToString(), draftLine.ToString()));
        using var invoice = await client.PostAsJsonAsync(Root, SalesReturnsTestSupport.InvoiceBody(proforma.Id(), proforma.GetProperty("items")[0].Id()));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, note.StatusCode);
        Assert.True((await note.ReadJsonAsync()).HasError("delivery_note_id"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invoice.StatusCode);
        Assert.True((await invoice.ReadJsonAsync()).HasError("invoice_id"));
    }

    [Fact]
    public async Task Create_BeyondTheReturnableQuantity_IsRefused()
    {
        var world = await factory.SeedCatalogWorldAsync("ReturnsReturnable");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var invoice = await client.CreateInvoiceAsync(contact);
        var line = invoice.GetProperty("items")[0].Id();
        _ = await client.CreateReturnAsync(SalesReturnsTestSupport.InvoiceBody(invoice.Id(), line, 1.5m));

        using var beyond = await client.PostAsJsonAsync(Root, SalesReturnsTestSupport.InvoiceBody(invoice.Id(), line, 1m));
        using var within = await client.PostAsJsonAsync(Root, SalesReturnsTestSupport.InvoiceBody(invoice.Id(), line, 0.5m));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, beyond.StatusCode);
        Assert.True((await beyond.ReadJsonAsync()).HasError("items"));
        Assert.Equal(HttpStatusCode.Created, within.StatusCode);
    }

    [Fact]
    public async Task Create_FromDocumentsOfDifferentCustomers_IsRefused()
    {
        var world = await factory.SeedCatalogWorldAsync("ReturnsCustomers");
        var acme = await factory.AddContactAsync(world.Tenant, "Acme");
        var other = await factory.AddContactAsync(world.Tenant, "Other");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var note = await client.ShipNoteAsync(acme);
        var invoice = await client.CreateInvoiceAsync(other);

        using var response = await client.PostAsJsonAsync(Root, new
        {
            delivery_note_id = note.Id(),
            invoice_id = invoice.Id(),
            reason = "x",
            items = new[] { new { delivery_note_item_id = note.GetProperty("items")[0].Id(), quantity = 1 } },
        });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
    }

    [Fact]
    public async Task Index_FiltersPagesAndListsColumnValues()
    {
        var world = await factory.SeedCatalogWorldAsync("ReturnsGrid");
        var acme = await factory.AddContactAsync(world.Tenant, "Acme");
        var other = await factory.AddContactAsync(world.Tenant, "Other");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var first = await client.RequestFromInvoiceAsync(acme);
        _ = await client.RequestFromInvoiceAsync(acme);
        _ = await client.RequestFromInvoiceAsync(other);
        _ = await client.ActAsync(first.Id(), "approve");

        using var all = await client.GetAtAsync(Root);
        using var approved = await client.GetAtAsync($"{Root}?status=approved");
        using var byContact = await client.GetAtAsync($"{Root}?contact_id={other}");
        using var unknownContact = await client.GetAtAsync($"{Root}?contact_id={Guid.CreateVersion7()}");
        using var page = await client.GetAtAsync($"{Root}?per_page=2&page=2");
        using var values = await client.GetAtAsync($"{Root}?grid_values=status");
        var pageBody = await page.ReadJsonAsync();

        Assert.Equal(3, (await all.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal([first.Id()], (await approved.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(r => r.Id()));
        Assert.Equal(1, (await byContact.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal(0, (await unknownContact.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal((2, 3, 1), (pageBody.GetProperty("meta").GetProperty("current_page").GetInt32(), pageBody.GetProperty("meta").GetProperty("total").GetInt32(), pageBody.GetProperty("data").GetArrayLength()));
        Assert.Equal("status", (await values.ReadJsonAsync()).GetProperty("meta").GetProperty("column").GetString());
    }

    [Fact]
    public async Task Show_OfAnUnknownReturn_IsNotFound()
    {
        var world = await factory.SeedCatalogWorldAsync("ReturnsUnknown");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var show = await client.GetAtAsync($"{Root}/{Guid.CreateVersion7()}");

        Assert.Equal(HttpStatusCode.NotFound, show.StatusCode);
    }
}
