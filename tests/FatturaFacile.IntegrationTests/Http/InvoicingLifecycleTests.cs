// <copyright file="InvoicingLifecycleTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class InvoicingLifecycleTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Approve_MovesADraftToApprovedAndANonDraftIsRefused()
    {
        var world = await factory.SeedInvoicingWorldAsync("Lifecycle");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var draft = (await factory.SeedDraftInvoiceAsync(world.Tenant, contact)).ToString();
        var issued = await client.CreateInvoiceAsync(contact);

        using var response = await client.ApproveAsync(draft);
        using var again = await client.ApproveAsync(draft);
        using var posted = await client.ApproveAsync(issued.Id());
        using var unknown = await client.ApproveAsync(Guid.CreateVersion7().ToString());
        var approved = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal((draft, "approved"), (approved.Id(), approved.GetProperty("status").GetString()));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.Equal("invoice_cannot_be_approved", (await again.ReadJsonAsync()).RuleCode());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, posted.StatusCode);
        Assert.Equal("invoice_cannot_be_approved", (await posted.ReadJsonAsync()).RuleCode());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Post_IssuesADraftAndFreezesItsExchangeRate()
    {
        var world = await factory.SeedInvoicingWorldAsync("Lifecycle");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var draft = (await factory.SeedDraftInvoiceAsync(world.Tenant, contact)).ToString();

        using var response = await client.PostInvoiceAsync(draft);
        var invoice = (await response.ReadJsonAsync()).GetProperty("data");
        var shown = await client.GetInvoiceAsync(draft);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(("posted", "122.00", "unpaid"), (invoice.GetProperty("status").GetString(), invoice.GetProperty("receivable_amount").GetString(), invoice.GetProperty("payment_status").GetString()));
        Assert.NotEqual(JsonValueKind.Null, invoice.GetProperty("posted_at").ValueKind);
        Assert.Equal(("1.000000", "accounting_currency", "2026-03-01"), (invoice.GetProperty("exchange_rate").GetString(), invoice.GetProperty("exchange_rate_source").GetString(), invoice.GetProperty("exchange_rate_date").GetString()));
        Assert.Equal("posted", shown.GetProperty("status").GetString());
    }

    [Fact]
    public async Task Post_BooksTheEntryOfTheInvoiceInTheLedger()
    {
        var world = await factory.SeedInvoicingWorldAsync("LifecycleLedger");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var draft = (await factory.SeedDraftInvoiceAsync(world.Tenant, contact)).ToString();

        using var response = await client.PostInvoiceAsync(draft);
        using var again = await client.PostInvoiceAsync(draft);
        var journals = await client.ReadDataAsync(LedgerTestSupport.JournalsRoot);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(HttpStatusCode.OK, again.StatusCode);
        var entry = Assert.Single(journals.EnumerateArray(), j => string.Equals(j.GetProperty("source_document_id").GetString(), draft, StringComparison.Ordinal));
        Assert.Equal(("sales_invoice", "posted"), (entry.GetProperty("source_document_type").GetString(), entry.GetProperty("status").GetString()));
    }

    [Fact]
    public async Task Post_WithoutTheReceivablesAccount_IsRefusedAndTheInvoiceStaysADraft()
    {
        var world = await factory.SeedInvoicingWorldAsync("LifecycleNoReceivables");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var draft = (await factory.SeedDraftInvoiceAsync(world.Tenant, contact)).ToString();
        using var cleared = await client.PutAsJsonAsync(new Uri(LedgerTestSupport.SettingsRoot, UriKind.Relative), new { posting_accounts = new { receivables = (string?)null } });

        using var response = await client.PostInvoiceAsync(draft);
        var shown = await client.GetInvoiceAsync(draft);
        var journals = await client.ReadDataAsync(LedgerTestSupport.JournalsRoot);

        Assert.Equal(HttpStatusCode.OK, cleared.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Contains("receivables", (await response.ReadJsonAsync()).GetProperty("errors").GetProperty("ledger")[0].GetString(), StringComparison.Ordinal);
        Assert.Equal("draft", shown.GetProperty("status").GetString());
        Assert.Equal(0, journals.GetArrayLength());
    }

    [Fact]
    public async Task Post_IssuesAnApprovedDraft()
    {
        var world = await factory.SeedInvoicingWorldAsync("Lifecycle");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var draft = (await factory.SeedDraftInvoiceAsync(world.Tenant, contact, approved: true)).ToString();

        using var response = await client.PostInvoiceAsync(draft);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("posted", (await response.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
    }

    [Fact]
    public async Task Post_AnIssuedInvoice_ReturnsItUnchanged()
    {
        var world = await factory.SeedInvoicingWorldAsync("Lifecycle");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var issued = await client.CreateInvoiceAsync(contact);

        using var response = await client.PostInvoiceAsync(issued.Id());
        var invoice = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal((issued.Id(), issued.GetProperty("invoice_number").GetString(), issued.GetProperty("posted_at").GetString()), (invoice.Id(), invoice.GetProperty("invoice_number").GetString(), invoice.GetProperty("posted_at").GetString()));
    }

    [Fact]
    public async Task Post_AProformaOrAnUnknownInvoice_IsRefused()
    {
        var world = await factory.SeedInvoicingWorldAsync("Lifecycle");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var proforma = await client.CreateInvoiceAsync(contact, "proforma");

        using var response = await client.PostInvoiceAsync(proforma.Id());
        using var unknown = await client.PostInvoiceAsync(Guid.CreateVersion7().ToString());

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.Equal("invoice_proforma_not_postable", (await response.ReadJsonAsync()).RuleCode());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
    }

    [Fact]
    public async Task Post_ADraftInAForeignCurrencyWithoutARate_IsRefusedAndStaysADraftUntilARateExists()
    {
        var world = await factory.SeedCatalogWorldAsync("LifecycleRate");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var draft = (await factory.SeedDraftInvoiceAsync(world.Tenant, contact, currency: "USD")).ToString();

        using var refused = await client.PostInvoiceAsync(draft);
        var stillDraft = await client.GetInvoiceAsync(draft);
        await factory.SeedExchangeRateAsync(world.Tenant, "USD", "CHF", new DateOnly(2026, 3, 1), 0.9m);
        using var posted = await client.PostInvoiceAsync(draft);
        var invoice = (await posted.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, refused.StatusCode);
        Assert.Equal("exchange_rate_missing", (await refused.ReadJsonAsync()).RuleCode());
        Assert.Equal("draft", stillDraft.GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.OK, posted.StatusCode);
        Assert.Equal(("posted", "0.900000", "exchange_rate_service", "2026-03-01"), (invoice.GetProperty("status").GetString(), invoice.GetProperty("exchange_rate").GetString(), invoice.GetProperty("exchange_rate_source").GetString(), invoice.GetProperty("exchange_rate_date").GetString()));
    }

    [Fact]
    public async Task Post_ConsumesTheDeclarationOfIntentAndRefusesADraftThatNoLongerFits()
    {
        var world = await factory.SeedInvoicingWorldAsync("LifecycleDeclaration");
        var contact = await factory.AddContactAsync(world.Tenant, "Exporter");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var declaration = await client.CreateAsync(DeclarationsTestSupport.Root, DeclarationsTestSupport.Body(contact, plafond: 150m));
        var first = (await factory.SeedDraftInvoiceAsync(world.Tenant, contact, declarationId: Guid.Parse(declaration.Id()))).ToString();
        var second = (await factory.SeedDraftInvoiceAsync(world.Tenant, contact, declarationId: Guid.Parse(declaration.Id()))).ToString();

        using var posted = await client.PostInvoiceAsync(first);
        using var refused = await client.PostInvoiceAsync(second);
        var current = await client.GetDeclarationAsync(declaration.Id());
        var stillDraft = await client.GetInvoiceAsync(second);

        Assert.Equal(HttpStatusCode.OK, posted.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, refused.StatusCode);
        Assert.True((await refused.ReadJsonAsync()).HasError("declaration_of_intent_id"));
        Assert.Equal(("100.00", "50.00"), (current.GetProperty("consumed_amount").GetString(), current.GetProperty("residual_amount").GetString()));
        Assert.Equal("draft", stillDraft.GetProperty("status").GetString());
    }

    [Fact]
    public async Task Post_FixesThePaymentScheduleOfTheDraft()
    {
        var world = await factory.SeedInvoicingWorldAsync("LifecycleSchedule");
        var contact = await factory.AddContactAsync(world.Tenant, "Acme");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var term = await client.CreatePaymentTermAsync(30, endOfMonth: false, (50m, 30), (50m, 60));
        var draft = (await factory.SeedDraftInvoiceAsync(world.Tenant, contact, paymentTermId: Guid.Parse(term))).ToString();

        var before = await client.InstallmentsOkAsync(draft);
        using var posted = await client.PostInvoiceAsync(draft);
        var after = await client.InstallmentsOkAsync(draft);
        var invoice = (await posted.ReadJsonAsync()).GetProperty("data");

        var single = Assert.Single(before.GetProperty("installments").EnumerateArray());
        Assert.Equal((1, "122.00", JsonValueKind.Null), (single.GetProperty("sequence").GetInt32(), single.GetProperty("amount").GetString(), single.GetProperty("due_date").ValueKind));
        Assert.Equal(["61.00", "61.00"], after.GetProperty("installments").EnumerateArray().Select(i => i.GetProperty("amount").GetString()));
        Assert.Equal(["2026-03-31", "2026-04-30"], after.GetProperty("installments").EnumerateArray().Select(i => i.GetProperty("due_date").GetString()));
        Assert.Equal("2026-04-30", invoice.GetProperty("due_date").GetString());
    }
}
