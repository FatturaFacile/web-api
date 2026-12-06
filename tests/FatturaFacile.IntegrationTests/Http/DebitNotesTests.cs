// <copyright file="DebitNotesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class DebitNotesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/invoicing/debit-notes";

    [Fact]
    public async Task Store_IssuesAPostedStandardInvoiceLinkedToTheOriginal()
    {
        var world = await factory.SeedCatalogWorldAsync("DebitStore");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var original = await client.CreateInvoiceAsync(contact);

        using var response = await client.PostAsJsonAsync(Root, new
        {
            original_invoice_id = original.Id(),
            date = "2026-04-01",
            notes = "Late fee",
            items = new[] { new { description = "Late fee", quantity = 1, unit_price = 10, tax_rate = 22 } },
        });
        var note = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(("standard", "posted", original.Id(), "2026-04-01", "2026-05-01"), (note.GetProperty("invoice_type").GetString(), note.GetProperty("status").GetString(), note.GetProperty("related_invoice_id").GetString(), note.GetProperty("date").GetString(), note.GetProperty("due_date").GetString()));
        Assert.Equal(12.2m, note.GetProperty("total_gross").AsDecimal());
        Assert.Equal("unpaid", note.GetProperty("payment_status").GetString());
    }

    [Fact]
    public async Task Store_UsesTheDueDateSent()
    {
        var world = await factory.SeedCatalogWorldAsync("DebitDue");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var original = await client.CreateInvoiceAsync(contact);

        using var response = await client.PostAsJsonAsync(Root, new
        {
            original_invoice_id = original.Id(),
            date = "2026-04-01",
            due_date = "2026-04-15",
            items = new[] { new { description = "Fee", quantity = 1, unit_price = 10, tax_rate = 0 } },
        });

        Assert.Equal("2026-04-15", (await response.ReadJsonAsync()).GetProperty("data").GetProperty("due_date").GetString());
    }

    [Fact]
    public async Task Store_WithInvalidInput_IsRefused()
    {
        var world = await factory.SeedCatalogWorldAsync("DebitInvalid");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var original = await client.CreateInvoiceAsync(contact);
        var proforma = await client.CreateInvoiceAsync(contact, type: "proforma");
        var line = new[] { new { description = "Fee", quantity = 1, unit_price = 10, tax_rate = 0 } };

        using var empty = await client.PostAsJsonAsync(Root, new { });
        using var unknown = await client.PostAsJsonAsync(Root, new { original_invoice_id = Guid.CreateVersion7(), items = line });
        using var dueBeforeDate = await client.PostAsJsonAsync(Root, new { original_invoice_id = original.Id(), date = "2026-04-10", due_date = "2026-04-01", items = line });
        using var longNotes = await client.PostAsJsonAsync(Root, new { original_invoice_id = original.Id(), notes = new string('n', 2001), items = line });
        using var free = await client.PostAsJsonAsync(Root, new { original_invoice_id = original.Id(), items = new[] { new { description = "Fee", quantity = 1, unit_price = 0, tax_rate = 0, discount_percentage = 100 } } });
        using var onProforma = await client.PostAsJsonAsync(Root, new { original_invoice_id = proforma.Id(), items = line });

        foreach (var response in new[] { empty, unknown, dueBeforeDate, longNotes, free, onProforma })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }

        var emptyBody = await empty.ReadJsonAsync();
        Assert.True(emptyBody.HasError("original_invoice_id") && emptyBody.HasError("items"));
        Assert.True((await unknown.ReadJsonAsync()).HasError("original_invoice_id"));
        Assert.True((await dueBeforeDate.ReadJsonAsync()).HasError("due_date"));
        Assert.True((await longNotes.ReadJsonAsync()).HasError("notes"));
        var freeBody = await free.ReadJsonAsync();
        Assert.True(freeBody.HasError("items.0.unit_price") && freeBody.HasError("items.0.discount_percentage"));
        Assert.True((await onProforma.ReadJsonAsync()).HasError("original_invoice_id"));
    }

    [Fact]
    public async Task AnotherTenantsInvoice_IsHidden()
    {
        var world = await factory.SeedCatalogWorldAsync("DebitTenancy");
        var other = await factory.SeedCatalogWorldAsync("DebitTenancyOther");
        var foreignContact = await factory.AddContactAsync(other.Tenant, "Foreign");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var otherClient = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var foreign = await otherClient.CreateInvoiceAsync(foreignContact);

        using var response = await client.PostAsJsonAsync(Root, new { original_invoice_id = foreign.Id(), items = new[] { new { description = "Fee", quantity = 1, unit_price = 10, tax_rate = 0 } } });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.True((await response.ReadJsonAsync()).HasError("original_invoice_id"));
    }
}
