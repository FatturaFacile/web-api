// <copyright file="DebtCollectionLegalTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.IO.Compression;
using System.Net;
using System.Text;
using System.Text.Json;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Sales;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.DunningTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The legal side of the dunning module: the Swiss enforcement dossiers, the Italian messa in mora, the dashboard and the customer history.</summary>
/// <param name="factory">The API host.</param>
public sealed class DebtCollectionLegalTests(DunningFactory factory) : IClassFixture<DunningFactory>
{
    [Fact]
    public async Task Dossier_IsGenerated_Read_Downloaded_AndSubmittedOnce()
    {
        var (world, client, customer) = await SeedSwissAsync("DcDossier", "debitore@example.test", "8003");
        var office = await AddOfficeAsync(client, "Betreibungsamt Zürich 3", "8000", "8099");
        var item = await factory.AddOverdueItemAsync(world.Tenant, customer);
        var notice = await GenerateNoticeAsync(client, customer, item);
        using var sentNotice = await client.PostAsync($"{Root}/notices/{notice}/send", content: null);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var created = await client.PostAsJsonAsync($"{Root}/dossiers", new { customer_id = customer, receivable_item_ids = new[] { item }, locale = "fr", as_of = AsOf });
        var dossier = (await created.ReadJsonAsync()).GetProperty("data");
        var id = dossier.GetProperty("id").GetGuid();
        using var show = await reader.GetAtAsync($"{Root}/dossiers/{id}");
        using var index = await reader.GetAtAsync($"{Root}/dossiers?customer_id={customer}");
        using var pdf = await reader.GetAtAsync($"{Root}/dossiers/{id}/pdf");
        using var bundle = await reader.GetAtAsync($"{Root}/dossiers/{id}/bundle");
        using var denied = await member.GetAtAsync($"{Root}/dossiers");
        using var forbidden = await reader.PostAsync($"{Root}/dossiers/{id}/submit", content: null);
        using var submitted = await client.PostAsync($"{Root}/dossiers/{id}/submit", content: null);
        using var again = await client.PostAsync($"{Root}/dossiers/{id}/submit", content: null);

        Assert.Equal(HttpStatusCode.OK, sentNotice.StatusCode);
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal("generated", dossier.GetProperty("status").GetString());
        Assert.StartsWith("BB-", dossier.GetProperty("number").GetString(), StringComparison.Ordinal);
        Assert.Equal("Betreibungsamt Zürich 3", dossier.GetProperty("office").GetProperty("name").GetString());
        Assert.Equal(500m, dossier.GetProperty("principal").GetDecimal());
        Assert.True(dossier.GetProperty("interest").GetDecimal() > 0m);
        Assert.Equal(item, dossier.GetProperty("receivable_item_ids").EnumerateArray().Single().GetGuid());
        Assert.Equal(HttpStatusCode.OK, show.StatusCode);
        Assert.Single((await index.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.OK, pdf.StatusCode);
        Assert.Equal("%PDF", Encoding.ASCII.GetString(await pdf.Content.ReadAsByteArrayAsync(), 0, 4));
        Assert.Equal(HttpStatusCode.OK, bundle.StatusCode);
        await using var zip = new ZipArchive(new MemoryStream(await bundle.Content.ReadAsByteArrayAsync()));
        Assert.Contains(zip.Entries, e => e.Name.StartsWith("01-betreibungsbegehren-", StringComparison.Ordinal));
        Assert.Contains(zip.Entries, e => string.Equals(e.Name, "manifest.json", StringComparison.Ordinal));
        Assert.Contains(zip.Entries, e => e.FullName.StartsWith("notices/", StringComparison.Ordinal));
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.OK, submitted.StatusCode);
        var closed = (await submitted.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("submitted", closed.GetProperty("status").GetString());
        Assert.Equal("PROT-" + dossier.GetProperty("number").GetString(), closed.GetProperty("submission_reference").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, again.StatusCode);
        Assert.NotEqual(office, Guid.Empty);
    }

    [Fact]
    public async Task Dossier_WithoutAnOfficeForThePostalCode_OrWithAChosenOne_KeepsTheRequestedOffice()
    {
        var (world, client, customer) = await SeedSwissAsync("DcDossierOffice", "ufficio@example.test", "9999");
        var chosen = await AddOfficeAsync(client, "Betreibungsamt Gewählt", "1000", "1999");
        var item = await factory.AddOverdueItemAsync(world.Tenant, customer);
        var second = await factory.AddOverdueItemAsync(world.Tenant, customer);

        using var none = await client.PostAsJsonAsync($"{Root}/dossiers", new { customer_id = customer, receivable_item_ids = new[] { item }, as_of = AsOf });
        using var explicitOffice = await client.PostAsJsonAsync($"{Root}/dossiers", new { customer_id = customer, receivable_item_ids = new[] { second }, office_id = chosen, as_of = AsOf });
        using var unknownOffice = await client.PostAsJsonAsync($"{Root}/dossiers", new { customer_id = customer, receivable_item_ids = new[] { second }, office_id = Guid.NewGuid(), as_of = AsOf });

        Assert.Equal(HttpStatusCode.Created, none.StatusCode);
        var withoutOffice = (await none.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(JsonValueKind.Null, withoutOffice.GetProperty("office").ValueKind);
        Assert.Equal("de", withoutOffice.GetProperty("locale").GetString());
        Assert.Equal(HttpStatusCode.Created, explicitOffice.StatusCode);
        Assert.Equal("Betreibungsamt Gewählt", (await explicitOffice.ReadJsonAsync()).GetProperty("data").GetProperty("office").GetProperty("name").GetString());
        Assert.Equal(HttpStatusCode.NotFound, unknownOffice.StatusCode);
    }

    [Fact]
    public async Task Dossier_RefusedByTheEnforcementChannel_StaysGenerated()
    {
        var (world, client, customer) = await SeedSwissAsync("DcDossierRefused", "rifiuto@example.test", "8040");
        _ = await AddOfficeAsync(client, "Betreibungsamt Refuse", "8000", "8099");
        var item = await factory.AddOverdueItemAsync(world.Tenant, customer);
        using var created = await client.PostAsJsonAsync($"{Root}/dossiers", new { customer_id = customer, receivable_item_ids = new[] { item }, as_of = AsOf });
        var id = (await created.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetGuid();

        using var refused = await client.PostAsync($"{Root}/dossiers/{id}/submit", content: null);
        using var shown = await client.GetAtAsync($"{Root}/dossiers/{id}");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, refused.StatusCode);
        Assert.Equal("debt_collection_dossier_submission_failed", (await refused.ReadJsonAsync()).RuleCode());
        Assert.Equal("generated", (await shown.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
    }

    [Fact]
    public async Task Dossier_RejectsInvalidRequests_AndUnknownRecords()
    {
        var (world, client, customer) = await SeedSwissAsync("DcDossierInvalid", "invalido@example.test", "8001");
        var italian = await factory.AddContactAsync(world.Tenant, "Cliente Italiano", country: "IT");
        var italianItem = await factory.AddOverdueItemAsync(world.Tenant, italian);
        var swissItem = await factory.AddOverdueItemAsync(world.Tenant, customer);
        var chfItem = await AddItemAsync(world.Tenant, customer, "CHF");

        using var empty = await client.PostAsJsonAsync($"{Root}/dossiers", new { });
        using var emptyList = await client.PostAsJsonAsync($"{Root}/dossiers", new { customer_id = customer, receivable_item_ids = Array.Empty<Guid>(), locale = "xx" });
        using var wrongCountry = await client.PostAsJsonAsync($"{Root}/dossiers", new { customer_id = italian, receivable_item_ids = new[] { italianItem }, as_of = AsOf });
        using var notOverdue = await client.PostAsJsonAsync($"{Root}/dossiers", new { customer_id = customer, receivable_item_ids = new[] { swissItem }, as_of = "2024-12-01" });
        using var foreign = await client.PostAsJsonAsync($"{Root}/dossiers", new { customer_id = customer, receivable_item_ids = new[] { italianItem }, as_of = AsOf });
        using var mixed = await client.PostAsJsonAsync($"{Root}/dossiers", new { customer_id = customer, receivable_item_ids = new[] { swissItem, chfItem }, as_of = AsOf });
        using var unknownCustomer = await client.PostAsJsonAsync($"{Root}/dossiers", new { customer_id = Guid.NewGuid(), receivable_item_ids = new[] { swissItem }, as_of = AsOf });
        using var missing = await client.GetAtAsync($"{Root}/dossiers/{Guid.NewGuid()}");
        using var missingPdf = await client.GetAtAsync($"{Root}/dossiers/{Guid.NewGuid()}/pdf");
        using var missingBundle = await client.GetAtAsync($"{Root}/dossiers/{Guid.NewGuid()}/bundle");
        using var missingSubmit = await client.PostAsync($"{Root}/dossiers/{Guid.NewGuid()}/submit", content: null);
        using var badFilter = await client.GetAtAsync($"{Root}/dossiers?customer_id=nope");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        (await empty.ReadJsonAsync()).AssertErrors("customer_id", "receivable_item_ids");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, emptyList.StatusCode);
        (await emptyList.ReadJsonAsync()).AssertErrors("receivable_item_ids", "locale");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongCountry.StatusCode);
        Assert.Equal("debt_collection_not_swiss_debtor", (await wrongCountry.ReadJsonAsync()).RuleCode());
        Assert.Equal("debt_collection_item_not_overdue", (await notOverdue.ReadJsonAsync()).RuleCode());
        Assert.Equal("debt_collection_item_not_overdue", (await foreign.ReadJsonAsync()).RuleCode());
        Assert.Equal("debt_collection_mixed_currency", (await mixed.ReadJsonAsync()).RuleCode());
        Assert.Equal(HttpStatusCode.NotFound, unknownCustomer.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingPdf.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingBundle.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missingSubmit.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badFilter.StatusCode);
    }

    [Fact]
    public async Task MessaInMora_IsGenerated_ForAnItalianCustomer_AndSentByPecWhenAsked()
    {
        var (world, client, customer) = await SeedItalianAsync("DcMora");
        var pec = await factory.AddContactAsync(world.Tenant, "Cliente Pec", country: "IT", configure: c => c.SetInvoicing(null, "cliente@pec.example.test", null));
        var noPec = await factory.AddContactAsync(world.Tenant, "Cliente Senza Pec", country: "IT");
        var plain = await factory.AddOverdueItemAsync(world.Tenant, customer);
        var viaPec = await factory.AddOverdueItemAsync(world.Tenant, pec);
        var unreachable = await factory.AddOverdueItemAsync(world.Tenant, noPec);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var draft = await client.PostAsJsonAsync($"{Root}/messa-in-mora", new { customer_id = customer, receivable_item_ids = new[] { plain }, as_of = AsOf });
        using var sent = await client.PostAsJsonAsync($"{Root}/messa-in-mora", new { customer_id = pec, receivable_item_ids = new[] { viaPec }, send_pec = true, locale = "en", as_of = AsOf });
        using var failed = await client.PostAsJsonAsync($"{Root}/messa-in-mora", new { customer_id = noPec, receivable_item_ids = new[] { unreachable }, send_pec = true, as_of = AsOf });
        using var forbidden = await reader.PostAsJsonAsync($"{Root}/messa-in-mora", new { customer_id = customer, receivable_item_ids = new[] { plain } });
        using var listed = await reader.GetAtAsync($"{Root}/notices?kind=messa_in_mora");

        Assert.Equal(HttpStatusCode.Created, draft.StatusCode);
        var notice = (await draft.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("messa_in_mora", notice.GetProperty("kind").GetString());
        Assert.Equal(3, notice.GetProperty("level").GetInt32());
        Assert.Equal("pec", notice.GetProperty("channel").GetString());
        Assert.Equal("draft", notice.GetProperty("status").GetString());
        Assert.NotEqual(JsonValueKind.Null, notice.GetProperty("charge_receivable_item_id").ValueKind);
        Assert.Equal(HttpStatusCode.Created, sent.StatusCode);
        Assert.Equal("sent", (await sent.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.Created, failed.StatusCode);
        Assert.Equal("failed", (await failed.ReadJsonAsync()).GetProperty("data").GetProperty("status").GetString());
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(3, (await listed.ReadJsonAsync()).GetProperty("data").GetArrayLength());
    }

    [Fact]
    public async Task MessaInMora_RejectsInvalidRequests()
    {
        var (world, client, customer) = await SeedItalianAsync("DcMoraInvalid");
        var swiss = await factory.AddContactAsync(world.Tenant, "Debitore Svizzero", country: "CH");
        var swissItem = await factory.AddOverdueItemAsync(world.Tenant, swiss);
        var item = await factory.AddOverdueItemAsync(world.Tenant, customer);

        using var empty = await client.PostAsJsonAsync($"{Root}/messa-in-mora", new { });
        using var badLocale = await client.PostAsJsonAsync($"{Root}/messa-in-mora", new { customer_id = customer, receivable_item_ids = Array.Empty<Guid>(), locale = "xx" });
        using var wrongCountry = await client.PostAsJsonAsync($"{Root}/messa-in-mora", new { customer_id = swiss, receivable_item_ids = new[] { swissItem }, as_of = AsOf });
        using var notOverdue = await client.PostAsJsonAsync($"{Root}/messa-in-mora", new { customer_id = customer, receivable_item_ids = new[] { item }, as_of = "2024-12-01" });
        using var unknownCustomer = await client.PostAsJsonAsync($"{Root}/messa-in-mora", new { customer_id = Guid.NewGuid(), receivable_item_ids = new[] { item }, as_of = AsOf });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        (await empty.ReadJsonAsync()).AssertErrors("customer_id", "receivable_item_ids");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badLocale.StatusCode);
        (await badLocale.ReadJsonAsync()).AssertErrors("receivable_item_ids", "locale");
        Assert.Equal("debt_collection_not_italian_debtor", (await wrongCountry.ReadJsonAsync()).RuleCode());
        Assert.Equal("debt_collection_item_not_overdue", (await notOverdue.ReadJsonAsync()).RuleCode());
        Assert.Equal(HttpStatusCode.NotFound, unknownCustomer.StatusCode);
    }

    [Fact]
    public async Task DashboardAndHistory_SummariseTheDunningOfTheCompanyAndOfACustomer()
    {
        var (world, client, customer) = await SeedItalianAsync("DcDashboard");
        var item = await factory.AddOverdueItemAsync(world.Tenant, customer);
        var notice = await GenerateNoticeAsync(client, customer, item);
        _ = await client.PostAsync($"{Root}/notices/{notice}/send", content: null);
        _ = await client.PostAsJsonAsync($"{Root}/exclusions", new { customer_id = customer, type = "manual", reason = "Friend of the owner" });
        _ = await client.PostAsJsonAsync($"{Root}/payment-plans", new { customer_id = customer, currency = "EUR", total_amount = 100, start_date = "2025-02-01", end_date = "2025-03-01" });
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var dashboard = await reader.GetAtAsync($"{Root}/dashboard?as_of={AsOf}");
        using var today = await reader.GetAtAsync($"{Root}/dashboard");
        using var badDay = await reader.GetAtAsync($"{Root}/dashboard?as_of=tomorrow");
        using var history = await reader.GetAtAsync($"{Root}/customers/{customer}/history");
        using var unknown = await reader.GetAtAsync($"{Root}/customers/{Guid.NewGuid()}/history");
        using var deniedDashboard = await member.GetAtAsync($"{Root}/dashboard");
        using var deniedHistory = await member.GetAtAsync($"{Root}/customers/{customer}/history");

        Assert.Equal(HttpStatusCode.OK, dashboard.StatusCode);
        var figures = (await dashboard.ReadJsonAsync()).GetProperty("data");
        Assert.NotEmpty(figures.GetProperty("overdue").EnumerateArray());
        Assert.True(figures.GetProperty("proposals").TryGetProperty("by_level", out _));
        Assert.True(figures.GetProperty("excluded").GetInt32() >= 1);
        Assert.True(figures.TryGetProperty("notices_30d", out _));
        Assert.True(figures.TryGetProperty("enforcement_open", out _));
        Assert.True(figures.TryGetProperty("pec_awaiting_receipts", out _));
        Assert.True(figures.TryGetProperty("interest_accrued", out _));
        Assert.True(figures.TryGetProperty("batches_running", out _));
        Assert.Equal(HttpStatusCode.OK, today.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badDay.StatusCode);
        Assert.Equal(HttpStatusCode.OK, history.StatusCode);
        var record = (await history.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(customer, record.GetProperty("customer").GetProperty("id").GetGuid());
        Assert.Equal(1, record.GetProperty("summary").GetProperty("active_exclusions").GetInt32());
        Assert.Equal(1, record.GetProperty("summary").GetProperty("active_plans").GetInt32());
        Assert.Single(record.GetProperty("notices").EnumerateArray());
        Assert.Single(record.GetProperty("exclusions").EnumerateArray());
        Assert.Single(record.GetProperty("plans").EnumerateArray());
        Assert.Empty(record.GetProperty("dossiers").EnumerateArray());
        Assert.NotEmpty(record.GetProperty("timeline").EnumerateArray());
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedDashboard.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedHistory.StatusCode);
    }

    private static async Task<Guid> AddOfficeAsync(HttpClient client, string name, string from, string to)
    {
        using var response = await client.PostAsJsonAsync($"{Root}/enforcement-offices", new { name, postal_code_from = from, postal_code_to = to, address = "Bahnhofstrasse 1", postal_code = from, city = "Zürich", canton = "ZH", email = "info@betreibung.example.ch" });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data").GetProperty("id").GetGuid();
    }

    private static async Task<Guid> GenerateNoticeAsync(HttpClient client, Guid customer, Guid item)
    {
        var proposal = (await (await client.GetAtAsync($"{Root}/proposals?as_of={AsOf}&customer_id={customer}")).ReadJsonAsync()).GetProperty("data");
        using var response = await client.PostAsJsonAsync($"{Root}/proposals/generate", GenerationBody(proposal, ("channel", "email")));
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotEqual(Guid.Empty, item);
        return (await response.ReadJsonAsync()).GetProperty("data").GetProperty("notices").EnumerateArray().First().GetProperty("id").GetGuid();
    }

    private Task<Guid> AddItemAsync(Guid tenant, Guid customer, string currency) =>
        factory.InGlobalScopeAsync(async ctx =>
        {
            var item = new ReceivableOpenItem(customer, null, 1);
            item.AssignTenant(tenant);
            item.Describe(customer, ReceivableOpenItem.DocumentInvoice, "INV-CHF-" + Guid.NewGuid().ToString("N")[..6], currency, 300m, new DateOnly(2024, 12, 1), new DateOnly(2025, 1, 1));
            _ = ctx.ReceivableItems.Add(item);
            _ = await ctx.SaveChangesAsync();
            return item.Id;
        });

    private async Task<(PurchasesWorld World, HttpClient Client, Guid Customer)> SeedItalianAsync(string label)
    {
        var world = await factory.SeedPurchasesWorldAsync(label);
        _ = await factory.UseSwissPaymentsAsync(world.Tenant, "IT");
        var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var customer = await factory.AddContactAsync(world.Tenant, "Cliente " + label, country: "IT", configure: c => c.SetChannels(label.ToLowerInvariant() + "@example.test", null));
        return (world, client, customer);
    }

    private async Task<(PurchasesWorld World, HttpClient Client, Guid Customer)> SeedSwissAsync(string label, string email, string postalCode)
    {
        var world = await factory.SeedPurchasesWorldAsync(label);
        _ = await factory.UseSwissPaymentsAsync(world.Tenant, "CH");
        var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var customer = await factory.AddContactAsync(world.Tenant, "Debitore " + label, country: "CH", configure: c => c.SetChannels(email, null));
        _ = await factory.InGlobalScopeAsync(async ctx =>
        {
            var address = new ContactAddress(customer, "Bahnhofstrasse 1", postalCode, "Zürich", "CH");
            address.AssignTenant(world.Tenant);
            _ = ctx.ContactAddresses.Add(address);
            _ = await ctx.SaveChangesAsync();
            return address.Id;
        });
        return (world, client, customer);
    }
}
