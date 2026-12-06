// <copyright file="CreditNotesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class CreditNotesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/invoicing/credit-notes";

    [Fact]
    public async Task Store_IssuesAPostedCreditNoteOnTheOriginalInvoice()
    {
        var world = await factory.SeedCatalogWorldAsync("CreditStore");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var original = await client.CreateInvoiceAsync(contact);

        using var response = await client.PostAsJsonAsync(Root, new
        {
            original_invoice_id = original.Id(),
            date = "2026-04-01",
            notes = "Returned goods",
            items = new[] { new { description = "Widget", quantity = 1, unit_price = 50, tax_rate = 22 } },
        });
        var note = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(("credit_note", "posted", original.Id(), contact.ToString(), "2026-04-01"), (note.GetProperty("invoice_type").GetString(), note.GetProperty("status").GetString(), note.GetProperty("related_invoice_id").GetString(), note.GetProperty("contact_id").GetString(), note.GetProperty("date").GetString()));
        Assert.Equal(61m, note.GetProperty("total_gross").AsDecimal());
        Assert.StartsWith("CN-2026-", note.GetProperty("invoice_number").GetString(), StringComparison.Ordinal);
        Assert.Equal("Returned goods", note.GetProperty("notes").GetString());
        Assert.Equal("paid", note.GetProperty("payment_status").GetString());
        Assert.Single(note.GetProperty("items").EnumerateArray());
    }

    [Fact]
    public async Task Store_RefusesCreditingMoreThanTheInvoiceTotal()
    {
        var world = await factory.SeedCatalogWorldAsync("CreditOver");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var original = await client.CreateInvoiceAsync(contact);

        using var tooMuch = await client.PostAsJsonAsync(Root, Note(original.Id(), 200m));
        using var half = await client.PostAsJsonAsync(Root, Note(original.Id(), 50m));
        using var secondHalf = await client.PostAsJsonAsync(Root, Note(original.Id(), 60m));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooMuch.StatusCode);
        Assert.True((await tooMuch.ReadJsonAsync()).HasError("items"));
        Assert.Equal(HttpStatusCode.Created, half.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, secondHalf.StatusCode);
    }

    [Fact]
    public async Task Store_WithInvalidInput_IsRefused()
    {
        var world = await factory.SeedCatalogWorldAsync("CreditInvalid");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var original = await client.CreateInvoiceAsync(contact);
        var proforma = await client.CreateInvoiceAsync(contact, type: "proforma");

        using var empty = await client.PostAsJsonAsync(Root, new { });
        using var unknown = await client.PostAsJsonAsync(Root, Note(Guid.CreateVersion7().ToString(), 10m));
        using var noItems = await client.PostAsJsonAsync(Root, new { original_invoice_id = original.Id(), items = Array.Empty<object>() });
        using var badLine = await client.PostAsJsonAsync(Root, new { original_invoice_id = original.Id(), items = new[] { new { description = string.Empty, quantity = 0, unit_price = -1, tax_rate = 101 } } });
        using var onProforma = await client.PostAsJsonAsync(Root, Note(proforma.Id(), 10m));
        using var malformed = await client.PostAsJsonAsync(Root, new { original_invoice_id = original.Id(), date = "nope", items = new[] { new { description = "x", quantity = "abc", unit_price = 1, tax_rate = 0 } } });

        foreach (var response in new[] { empty, unknown, noItems, badLine, onProforma, malformed })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }

        var emptyBody = await empty.ReadJsonAsync();
        Assert.True(emptyBody.HasError("original_invoice_id") && emptyBody.HasError("items"));
        Assert.True((await unknown.ReadJsonAsync()).HasError("original_invoice_id"));
        Assert.True((await noItems.ReadJsonAsync()).HasError("items"));
        var badBody = await badLine.ReadJsonAsync();
        Assert.True(badBody.HasError("items.0.description") && badBody.HasError("items.0.quantity") && badBody.HasError("items.0.unit_price") && badBody.HasError("items.0.tax_rate"));
        Assert.True((await onProforma.ReadJsonAsync()).HasError("original_invoice_id"));
        var malformedBody = await malformed.ReadJsonAsync();
        Assert.True(malformedBody.HasError("date") && malformedBody.HasError("items.0.quantity"));
    }

    [Fact]
    public async Task Apply_CountsTheCreditAsCollectedOnTheTargetInvoice()
    {
        var world = await factory.SeedCatalogWorldAsync("CreditApply");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var original = await client.CreateInvoiceAsync(contact);
        var target = await client.CreateInvoiceAsync(contact);
        var note = await CreateNoteAsync(client, original.Id(), 50m);

        using var apply = await client.PostAsJsonAsync($"{Root}/{note.Id()}/apply", new { target_invoice_id = target.Id(), amount = 30 });
        var applied = (await apply.ReadJsonAsync()).GetProperty("data");
        var afterApply = await client.GetInvoiceAsync(target.Id());
        using var tooMuch = await client.PayAsync(target.Id(), 93m);
        using var rest = await client.PayAsync(target.Id(), 92m);
        var settled = await client.GetInvoiceAsync(target.Id());
        using var overCredit = await client.PostAsJsonAsync($"{Root}/{note.Id()}/apply", new { target_invoice_id = original.Id(), amount = 32 });

        Assert.Equal(HttpStatusCode.OK, apply.StatusCode);
        Assert.Equal(("30.00", "partially_paid", note.Id(), target.Id()), (applied.GetProperty("applied_amount").GetString(), applied.GetProperty("target_invoice_status").GetString(), applied.GetProperty("credit_note_id").GetString(), applied.GetProperty("target_invoice_id").GetString()));
        Assert.NotEqual(Guid.Empty, Guid.Parse(applied.GetProperty("application_id").GetString()!));
        Assert.Equal(30m, afterApply.GetProperty("total_paid").AsDecimal());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooMuch.StatusCode);
        Assert.Equal(HttpStatusCode.Created, rest.StatusCode);
        Assert.Equal("paid", settled.GetProperty("payment_status").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, overCredit.StatusCode);
        Assert.True((await overCredit.ReadJsonAsync()).HasError("amount"));
    }

    [Fact]
    public async Task Apply_WithInvalidInput_IsRefused()
    {
        var world = await factory.SeedCatalogWorldAsync("CreditApplyInvalid");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        var other = await factory.AddContactAsync(world.Tenant, "Other");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var original = await client.CreateInvoiceAsync(contact);
        var note = await CreateNoteAsync(client, original.Id(), 50m);
        var target = await client.CreateInvoiceAsync(contact);
        var foreignCustomer = await client.CreateInvoiceAsync(other);
        var proforma = await client.CreateInvoiceAsync(contact, type: "proforma");

        using var empty = await client.PostAsJsonAsync($"{Root}/{note.Id()}/apply", new { });
        using var unknownTarget = await client.PostAsJsonAsync($"{Root}/{note.Id()}/apply", new { target_invoice_id = Guid.CreateVersion7(), amount = 1 });
        using var zero = await client.PostAsJsonAsync($"{Root}/{note.Id()}/apply", new { target_invoice_id = target.Id(), amount = 0 });
        using var precision = await client.PostAsJsonAsync($"{Root}/{note.Id()}/apply", new { target_invoice_id = target.Id(), amount = 1.005 });
        using var otherCustomer = await client.PostAsJsonAsync($"{Root}/{note.Id()}/apply", new { target_invoice_id = foreignCustomer.Id(), amount = 1 });
        using var onProforma = await client.PostAsJsonAsync($"{Root}/{note.Id()}/apply", new { target_invoice_id = proforma.Id(), amount = 1 });
        using var notACreditNote = await client.PostAsJsonAsync($"{Root}/{target.Id()}/apply", new { target_invoice_id = original.Id(), amount = 1 });
        using var tooBig = await client.PostAsJsonAsync($"{Root}/{note.Id()}/apply", new { target_invoice_id = target.Id(), amount = 62 });
        using var malformed = await client.PostAsJsonAsync($"{Root}/{note.Id()}/apply", new { target_invoice_id = target.Id(), amount = "abc" });

        foreach (var response in new[] { empty, unknownTarget, zero, precision, otherCustomer, onProforma, notACreditNote, tooBig, malformed })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        }

        var emptyBody = await empty.ReadJsonAsync();
        Assert.True(emptyBody.HasError("target_invoice_id") && emptyBody.HasError("amount"));
        Assert.True((await unknownTarget.ReadJsonAsync()).HasError("target_invoice_id"));
        Assert.True((await zero.ReadJsonAsync()).HasError("amount"));
        Assert.True((await precision.ReadJsonAsync()).HasError("amount"));
        Assert.True((await otherCustomer.ReadJsonAsync()).HasError("target_invoice_id"));
        Assert.True((await onProforma.ReadJsonAsync()).HasError("target_invoice_id"));
        Assert.True((await notACreditNote.ReadJsonAsync()).HasError("credit_note_id"));
        Assert.True((await tooBig.ReadJsonAsync()).HasError("amount"));
        Assert.True((await malformed.ReadJsonAsync()).HasError("amount"));
    }

    [Fact]
    public async Task UnknownCreditNote_IsNotFound_AndAnotherTenantsInvoicesAreHidden()
    {
        var world = await factory.SeedCatalogWorldAsync("CreditTenancy");
        var other = await factory.SeedCatalogWorldAsync("CreditTenancyOther");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        var foreignContact = await factory.AddContactAsync(other.Tenant, "Foreign");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var otherClient = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var own = await client.CreateInvoiceAsync(contact);
        var foreign = await otherClient.CreateInvoiceAsync(foreignContact);
        var foreignNote = await CreateNoteAsync(otherClient, foreign.Id(), 10m);

        using var unknown = await client.PostAsJsonAsync($"{Root}/{Guid.CreateVersion7()}/apply", new { target_invoice_id = own.Id(), amount = 1 });
        using var foreignCredit = await client.PostAsJsonAsync($"{Root}/{foreignNote.Id()}/apply", new { target_invoice_id = own.Id(), amount = 1 });
        using var foreignOriginal = await client.PostAsJsonAsync(Root, Note(foreign.Id(), 10m));
        using var foreignTarget = await otherClient.PostAsJsonAsync($"{Root}/{foreignNote.Id()}/apply", new { target_invoice_id = own.Id(), amount = 1 });

        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, foreignCredit.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreignOriginal.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreignTarget.StatusCode);
    }

    private static object Note(string original, decimal price) => new
    {
        original_invoice_id = original,
        items = new[] { new { description = "Widget", quantity = 1, unit_price = price, tax_rate = 22 } },
    };

    private static async Task<System.Text.Json.JsonElement> CreateNoteAsync(HttpClient client, string original, decimal price)
    {
        using var response = await client.PostAsJsonAsync(Root, Note(original, price));
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").Clone();
    }
}
