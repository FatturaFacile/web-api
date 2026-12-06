// <copyright file="InvoiceDeclarationsOfIntentTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InvoiceDeclarationsOfIntentTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = InvoicesTestSupport.Root;

    [Fact]
    public async Task Create_TakesTheNetTotalOfTheInvoiceFromTheCeilingOfTheDeclaration()
    {
        var world = await factory.SeedInvoicingWorldAsync("InvoiceDoi");
        var contact = await factory.AddContactAsync(world.Tenant, "Exporter");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var declaration = await client.CreateAsync(DeclarationsTestSupport.Root, DeclarationsTestSupport.Body(contact, plafond: 1000m));

        var first = await client.CreateInvoiceAsync(InvoiceBody(contact, declaration.Id()));
        var afterFirst = await client.GetDeclarationAsync(declaration.Id());
        _ = await client.CreateInvoiceAsync(InvoiceBody(contact, declaration.Id(), quantity: 5m));
        var afterSecond = await client.GetDeclarationAsync(declaration.Id());
        using var summary = await client.GetAtAsync($"{DeclarationsTestSupport.Root}/summary?year=2026");
        var received = (await summary.ReadJsonAsync()).GetProperty("data").GetProperty("received");

        Assert.Equal(declaration.Id(), first.GetProperty("declaration_of_intent_id").GetString());
        Assert.Equal(("100.00", "900.00"), (afterFirst.GetProperty("consumed_amount").GetString(), afterFirst.GetProperty("residual_amount").GetString()));
        Assert.Equal(("350.00", "650.00"), (afterSecond.GetProperty("consumed_amount").GetString(), afterSecond.GetProperty("residual_amount").GetString()));
        Assert.Equal((1, "1000.00", "350.00", "650.00"), (received.GetProperty("count").GetInt32(), received.GetProperty("plafond_amount").GetString(), received.GetProperty("consumed_amount").GetString(), received.GetProperty("residual_amount").GetString()));
    }

    [Fact]
    public async Task Create_UpToTheResidualIsAcceptedAndTheNextInvoiceIsRefused()
    {
        var world = await factory.SeedInvoicingWorldAsync("InvoiceDoi");
        var contact = await factory.AddContactAsync(world.Tenant, "Exporter");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var declaration = await client.CreateAsync(DeclarationsTestSupport.Root, DeclarationsTestSupport.Body(contact, plafond: 100m));

        _ = await client.CreateInvoiceAsync(InvoiceBody(contact, declaration.Id()));
        using var refused = await client.PostAsJsonAsync(Root, InvoiceBody(contact, declaration.Id(), quantity: 1m, unitPrice: 1m));
        var current = await client.GetDeclarationAsync(declaration.Id());

        Assert.Equal(HttpStatusCode.UnprocessableEntity, refused.StatusCode);
        Assert.Contains("0.00 left", (await refused.ReadJsonAsync()).ErrorText("declaration_of_intent_id"), StringComparison.Ordinal);
        Assert.Equal(("100.00", "0.00"), (current.GetProperty("consumed_amount").GetString(), current.GetProperty("residual_amount").GetString()));
    }

    [Fact]
    public async Task Create_ExceedingThePlafond_IsRefusedAndLeavesNothingBehind()
    {
        var world = await factory.SeedInvoicingWorldAsync("InvoiceDoi");
        var contact = await factory.AddContactAsync(world.Tenant, "Exporter");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var declaration = await client.CreateAsync(DeclarationsTestSupport.Root, DeclarationsTestSupport.Body(contact, plafond: 50m));

        using var response = await client.PostAsJsonAsync(Root, InvoiceBody(contact, declaration.Id()));
        var current = await client.GetDeclarationAsync(declaration.Id());
        using var list = await client.GetAtAsync(Root);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        var message = (await response.ReadJsonAsync()).ErrorText("declaration_of_intent_id");
        Assert.Contains("exceeds the plafond", message, StringComparison.Ordinal);
        Assert.Contains("50.00 left", message, StringComparison.Ordinal);
        Assert.Equal("0.00", current.GetProperty("consumed_amount").GetString());
        Assert.Equal(0, (await list.ReadJsonAsync()).GetProperty("meta").GetProperty("total").GetInt32());
    }

    [Fact]
    public async Task Create_WithTheDeclarationOfAnotherCustomerOrAnIssuedOne_IsRefused()
    {
        var world = await factory.SeedInvoicingWorldAsync("InvoiceDoi");
        var acme = await factory.AddContactAsync(world.Tenant, "Acme");
        var beta = await factory.AddContactAsync(world.Tenant, "Beta");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var ofBeta = await client.CreateAsync(DeclarationsTestSupport.Root, DeclarationsTestSupport.Body(beta, "12345678901234567-000001"));
        var issued = await client.CreateAsync(DeclarationsTestSupport.Root, DeclarationsTestSupport.Body(acme, "12345678901234567-000002", "issued"));

        using var otherCustomer = await client.PostAsJsonAsync(Root, InvoiceBody(acme, ofBeta.Id()));
        using var issuedDirection = await client.PostAsJsonAsync(Root, InvoiceBody(acme, issued.Id()));
        var untouched = await client.GetDeclarationAsync(ofBeta.Id());

        foreach (var response in new[] { otherCustomer, issuedDirection })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
            Assert.Contains("does not belong to this customer", (await response.ReadJsonAsync()).ErrorText("declaration_of_intent_id"), StringComparison.Ordinal);
        }

        Assert.Equal("0.00", untouched.GetProperty("consumed_amount").GetString());
    }

    [Fact]
    public async Task Create_WithARevokedDeclaration_IsRefused()
    {
        var world = await factory.SeedInvoicingWorldAsync("InvoiceDoi");
        var contact = await factory.AddContactAsync(world.Tenant, "Exporter");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var declaration = await client.CreateAsync(DeclarationsTestSupport.Root, DeclarationsTestSupport.Body(contact));
        await factory.RevokeDeclarationAsync(declaration.Id());

        using var response = await client.PostAsJsonAsync(Root, InvoiceBody(contact, declaration.Id()));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Contains("was revoked on 2026-02-01", (await response.ReadJsonAsync()).ErrorText("declaration_of_intent_id"), StringComparison.Ordinal);
    }

    [Fact]
    public async Task Create_WithADateTheDeclarationDoesNotCover_IsRefused()
    {
        var world = await factory.SeedInvoicingWorldAsync("InvoiceDoi");
        var contact = await factory.AddContactAsync(world.Tenant, "Exporter");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var declaration = await client.CreateAsync(DeclarationsTestSupport.Root, DeclarationsTestSupport.Body(contact));

        using var after = await client.PostAsJsonAsync(Root, InvoiceBody(contact, declaration.Id(), date: "2027-03-01"));
        using var before = await client.PostAsJsonAsync(Root, InvoiceBody(contact, declaration.Id(), date: "2025-12-31"));
        using var onTheLastDay = await client.PostAsJsonAsync(Root, InvoiceBody(contact, declaration.Id(), date: "2026-12-31"));

        foreach (var response in new[] { after, before })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
            Assert.Contains("does not cover the date", (await response.ReadJsonAsync()).ErrorText("declaration_of_intent_id"), StringComparison.Ordinal);
        }

        Assert.Equal(HttpStatusCode.Created, onTheLastDay.StatusCode);
    }

    [Fact]
    public async Task Create_WithAnUnknownDeclarationOfAnotherTenantOrOfAWrongType_IsRejected()
    {
        var world = await factory.SeedInvoicingWorldAsync("InvoiceDoi");
        var other = await factory.SeedInvoicingWorldAsync("InvoiceDoiOther");
        var contact = await factory.AddContactAsync(world.Tenant, "Exporter");
        var foreignContact = await factory.AddContactAsync(other.Tenant, "Foreign");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var intruder = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var foreign = await intruder.CreateAsync(DeclarationsTestSupport.Root, DeclarationsTestSupport.Body(foreignContact));

        using var unknown = await client.PostAsJsonAsync(Root, InvoiceBody(contact, Guid.CreateVersion7().ToString()));
        using var ofAnotherTenant = await client.PostAsJsonAsync(Root, InvoiceBody(contact, foreign.Id()));
        using var typed = await client.PostAsJsonAsync(Root, InvoiceBody(contact, "x"));
        var untouched = await intruder.GetDeclarationAsync(foreign.Id());

        foreach (var response in new[] { unknown, ofAnotherTenant, typed })
        {
            Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
            Assert.True((await response.ReadJsonAsync()).HasError("declaration_of_intent_id"));
        }

        Assert.Equal("0.00", untouched.GetProperty("consumed_amount").GetString());
    }

    [Fact]
    public async Task Create_OfAProformaNamingADeclaration_ConsumesNothing()
    {
        var world = await factory.SeedInvoicingWorldAsync("InvoiceDoi");
        var contact = await factory.AddContactAsync(world.Tenant, "Exporter");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var declaration = await client.CreateAsync(DeclarationsTestSupport.Root, DeclarationsTestSupport.Body(contact, plafond: 50m));

        var proforma = await client.CreateInvoiceAsync(InvoiceBody(contact, declaration.Id(), type: "proforma"));
        var current = await client.GetDeclarationAsync(declaration.Id());

        Assert.Equal(("draft", declaration.Id()), (proforma.GetProperty("status").GetString(), proforma.GetProperty("declaration_of_intent_id").GetString()));
        Assert.Equal("0.00", current.GetProperty("consumed_amount").GetString());
    }

    [Fact]
    public async Task CreditNote_GivesBackToTheDeclarationTheNetItCancels()
    {
        var world = await factory.SeedInvoicingWorldAsync("InvoiceDoi");
        var contact = await factory.AddContactAsync(world.Tenant, "Exporter");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var declaration = await client.CreateAsync(DeclarationsTestSupport.Root, DeclarationsTestSupport.Body(contact, plafond: 1000m));
        var invoice = await client.CreateInvoiceAsync(InvoiceBody(contact, declaration.Id()));
        object Credit() => new { original_invoice_id = invoice.Id(), date = "2026-04-01", items = new[] { new { description = "Return", quantity = 1, unit_price = 50, tax_rate = 0 } } };

        var consumed = await client.GetDeclarationAsync(declaration.Id());
        _ = await client.CreateAsync(InvoicingTestSupport.CreditNotesRoot, Credit());
        var afterFirst = await client.GetDeclarationAsync(declaration.Id());
        _ = await client.CreateAsync(InvoicingTestSupport.CreditNotesRoot, Credit());
        var afterSecond = await client.GetDeclarationAsync(declaration.Id());

        Assert.Equal("100.00", consumed.GetProperty("consumed_amount").GetString());
        Assert.Equal(("50.00", "950.00"), (afterFirst.GetProperty("consumed_amount").GetString(), afterFirst.GetProperty("residual_amount").GetString()));
        Assert.Equal(("0.00", "1000.00"), (afterSecond.GetProperty("consumed_amount").GetString(), afterSecond.GetProperty("residual_amount").GetString()));
    }

    private static object InvoiceBody(Guid contact, string declaration, string date = "2026-03-01", decimal quantity = 2m, decimal unitPrice = 50m, string type = "standard") => new
    {
        contact_id = contact,
        invoice_type = type,
        date,
        currency = "EUR",
        jurisdiction = "IT",
        declaration_of_intent_id = declaration,
        items = new[] { new { description = "Widget", quantity, unit_price = unitPrice, tax_rate = 0m } },
    };
}
