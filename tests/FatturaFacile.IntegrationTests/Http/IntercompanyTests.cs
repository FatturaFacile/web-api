// <copyright file="IntercompanyTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Infrastructure.Persistence.QueryFilters;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using static FatturaFacile.IntegrationTests.Support.IntercompanyTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>HTTP tests of the intercompany settings, party links, period rates and mirror postings.</summary>
/// <param name="factory">The application factory.</param>
public sealed class IntercompanyTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task LookupsAndSettings_GiveTheDefaults_AndKeepAChange()
    {
        var (world, client) = await factory.SeedIntercompanyWorldAsync("IcSettings");
        using var owner = client;
        var path = $"{Root}/groups/{world.Group}/settings";

        var lookups = await DataAsync(await owner.GetAtAsync($"{Root}/lookups"));
        var initial = await DataAsync(await owner.GetAtAsync(path));
        using var invalid = await owner.PutJsonAsync(path, new { mirror_mode = "later", amount_tolerance = -1, date_tolerance_days = 91, default_standard = "gaap" });
        var errors = await invalid.ReadJsonAsync();
        var saved = await DataAsync(await owner.PutJsonAsync(path, new { mirror_mode = "confirmed", auto_mirror = false, sync_payments = false, netting_enabled = false, amount_tolerance = "2.5", date_tolerance_days = 10, default_standard = "ifrs10" }));

        Assert.Equal(["draft", "confirmed"], lookups.GetProperty("enums").GetProperty("mirrorMode").EnumerateArray().Select(e => e.GetString()));
        Assert.Equal("intercompany.standard.fer30", lookups.GetProperty("standards")[0].GetProperty("name_key").GetString());
        Assert.Equal("draft", initial.GetProperty("mirror_mode").GetString());
        Assert.Equal("1.0000", initial.GetProperty("amount_tolerance").GetString());
        Assert.Equal(5, initial.GetProperty("date_tolerance_days").GetInt32());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        foreach (var field in new[] { "mirror_mode", "auto_mirror", "sync_payments", "netting_enabled", "amount_tolerance", "date_tolerance_days", "default_standard" })
        {
            Assert.True(errors.HasError(field), field);
        }

        Assert.Equal("2.5000", saved.GetProperty("amount_tolerance").GetString());
        Assert.Equal("ifrs10", saved.GetProperty("default_standard").GetString());
        Assert.False(saved.GetProperty("netting_enabled").GetBoolean());
    }

    [Fact]
    public async Task PartyLinks_AreCheckedListedAndRemoved()
    {
        var (world, client) = await factory.SeedIntercompanyWorldAsync("IcParties");
        using var owner = client;
        var path = $"{Root}/groups/{world.Group}/party-links";

        using var empty = await owner.PostAsJsonAsync(path, new { });
        using var outside = await owner.PostAsJsonAsync(path, PartyLink(world.Parent, Guid.NewGuid(), world.Customer, "customer"));
        using var foreignContact = await owner.PostAsJsonAsync(path, PartyLink(world.Parent, world.Member, world.Supplier, "customer"));
        var created = await owner.PostIcAsync(path, PartyLink(world.Parent, world.Member, world.Customer, "customer"), HttpStatusCode.Created);
        using var duplicate = await owner.PostAsJsonAsync(path, PartyLink(world.Parent, world.Member, world.Customer, "customer"));
        var listed = await DataAsync(await owner.GetAtAsync(path));
        var id = created.GetProperty("id").GetString();
        using var removed = await owner.DeleteAsync(new Uri($"{Root}/party-links/{id}", UriKind.Relative));
        using var again = await owner.DeleteAsync(new Uri($"{Root}/party-links/{id}", UriKind.Relative));
        var emptyErrors = await empty.ReadJsonAsync();

        foreach (var field in new[] { "entity_tenant_id", "counterparty_tenant_id", "contact_id", "role" })
        {
            Assert.True(emptyErrors.HasError(field), field);
        }

        Assert.Equal("entity_not_in_group", (await outside.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.True((await foreignContact.ReadJsonAsync()).HasError("contact_id"));
        Assert.Equal("party_link_exists", (await duplicate.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal("Member IcParties", listed[0].GetProperty("counterparty_name").GetString());
        Assert.Equal(HttpStatusCode.OK, removed.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
    }

    [Fact]
    public async Task PeriodRates_AreReplaced_Filtered_AndRemoved()
    {
        var (world, client) = await factory.SeedIntercompanyWorldAsync("IcRates");
        using var owner = client;
        var path = $"{Root}/groups/{world.Group}/period-rates";

        using var own = await owner.PostAsJsonAsync(path, RateBody("eur", "1"));
        using var zero = await owner.PostAsJsonAsync(path, RateBody("CHF", "0"));
        var first = await owner.PostIcAsync(path, RateBody("chf", "1.05"), HttpStatusCode.Created);
        var second = await owner.PostIcAsync(path, RateBody("CHF", "1.07"), HttpStatusCode.Created);
        var listed = await DataAsync(await owner.GetAtAsync($"{path}?currency=chf&rate_type=closing&period_end=2026-12-31"));
        var other = await DataAsync(await owner.GetAtAsync($"{path}?currency=USD"));
        using var removed = await owner.DeleteAsync(new Uri($"{Root}/period-rates/{first.GetProperty("id").GetString()}", UriKind.Relative));

        Assert.Equal("rate_group_currency", (await own.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal("rate_invalid", (await zero.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(first.GetProperty("id").GetString(), second.GetProperty("id").GetString());
        Assert.Equal("1.07000000", listed[0].GetProperty("rate").GetString());
        Assert.Equal(1, listed.GetArrayLength());
        Assert.Equal(0, other.GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, removed.StatusCode);
    }

    [Fact]
    public async Task Scan_DraftsTheMirror_ThenConfirmsAndReversesIt()
    {
        var (world, client) = await factory.SeedIntercompanyWorldAsync("IcMirror");
        using var owner = client;
        await owner.AddPartyLinksAsync(world);
        var source = await factory.AddPostedInvoiceAsync(world, "IC-1");
        var scanPath = $"{Root}/groups/{world.Group}/transactions/scan";

        var scan = await owner.PostIcAsync(scanPath, new { });
        var rescan = await owner.PostIcAsync(scanPath, new { from = "2026-01-01", to = "2026-12-31" });
        var link = scan.GetProperty("transactions")[0];
        var id = link.GetProperty("id").GetString();
        using var stale = await owner.PostAsJsonAsync($"{Root}/transactions/{id}/confirm", new { expected_version = 1 });
        var confirmed = await owner.PostIcAsync($"{Root}/transactions/{id}/confirm", new { expected_version = link.GetProperty("version").GetInt32() });
        using var twice = await owner.PostAsJsonAsync($"{Root}/transactions/{id}/confirm", new { });
        using var noReason = await owner.PostAsJsonAsync($"{Root}/transactions/{id}/reverse", new { reason = "no" });
        var reversed = await owner.PostIcAsync($"{Root}/transactions/{id}/reverse", new { reason = "Issued by mistake" });
        var shown = await DataAsync(await owner.GetAtAsync($"{Root}/transactions/{id}"));
        using var listed = await owner.GetAtAsync($"{Root}/groups/{world.Group}/transactions?status=reversed");
        var page = await listed.ReadJsonAsync();
        var documents = await MirrorsAsync(world.Member);

        Assert.Equal(1, scan.GetProperty("created").GetInt32());
        Assert.Equal(1, rescan.GetProperty("skipped").GetInt32());
        Assert.Equal(source.ToString(), link.GetProperty("source_document_id").GetString());
        Assert.Equal("drafted", link.GetProperty("status").GetString());
        Assert.Equal("122.0000", link.GetProperty("gross_amount").GetString());
        Assert.Equal("stale_version", (await stale.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal("confirmed", confirmed.GetProperty("status").GetString());
        Assert.Equal("mirror_not_draft", (await twice.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noReason.StatusCode);
        Assert.Equal("reversed", reversed.GetProperty("status").GetString());
        Assert.Equal(["mirror_created", "mirror_confirmed", "mirror_reversed"], shown.GetProperty("events").EnumerateArray().Select(e => e.GetProperty("event").GetString()));
        Assert.Equal(1, page.GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal(1, page.GetProperty("meta").GetProperty("summary").GetProperty("reversed").GetInt32());
        Assert.Equal("122.0000", page.GetProperty("meta").GetProperty("summary").GetProperty("amount_by_currency").GetProperty("EUR").GetString());
        Assert.Equal(["TD01", "TD04"], documents.Select(d => d.DocumentType).Order(StringComparer.Ordinal));
        Assert.All(documents, d => Assert.NotNull(d.GlJournalEntryId));
    }

    [Fact]
    public async Task Mirror_FailsWithoutASupplierLink_AndSucceedsOnRetry()
    {
        var (world, client) = await factory.SeedIntercompanyWorldAsync("IcRetry");
        using var owner = client;
        await owner.AddPartyLinksAsync(world, withSupplier: false);
        _ = await factory.AddPostedInvoiceAsync(world, "IC-2");

        var scan = await owner.PostIcAsync($"{Root}/groups/{world.Group}/transactions/scan", new { });
        var failed = scan.GetProperty("transactions")[0];
        var id = failed.GetProperty("id").GetString();
        var log = await DataAsync(await owner.GetAtAsync($"{Root}/transactions/{id}"));
        _ = await owner.PostIcAsync($"{Root}/groups/{world.Group}/party-links", PartyLink(world.Member, world.Parent, world.Supplier, "supplier"), HttpStatusCode.Created);
        var retried = await owner.PostIcAsync($"{Root}/transactions/{id}/mirror", new { mode = "draft" });
        var unchanged = await owner.PostIcAsync($"{Root}/transactions/{id}/mirror", new { });
        var removed = await owner.PostIcAsync($"{Root}/transactions/{id}/reverse", new { reason = "Draft not wanted" });

        Assert.Equal(1, scan.GetProperty("failed").GetInt32());
        Assert.Equal("failed", failed.GetProperty("status").GetString());
        Assert.Equal("intercompany.error.party_link_missing", log.GetProperty("events")[0].GetProperty("message_key").GetString());
        Assert.Equal("drafted", retried.GetProperty("status").GetString());
        Assert.Equal(retried.GetProperty("version").GetInt32(), unchanged.GetProperty("version").GetInt32());
        Assert.Equal("reversed", removed.GetProperty("status").GetString());
        Assert.Empty(await MirrorsAsync(world.Member));
    }

    [Fact]
    public async Task Access_NeedsEveryEntity_AndTheWritePermission()
    {
        var (world, client) = await factory.SeedIntercompanyWorldAsync("IcAccess");
        using var owner = client;
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var partial = await reader.GetAtAsync($"{Root}/groups/{world.Group}/settings");
        using var write = await reader.PostAsJsonAsync($"{Root}/groups/{world.Group}/transactions/scan", new { });
        using var unknownGroup = await owner.GetAtAsync($"{Root}/groups/{Guid.NewGuid()}/settings");
        using var unknownLink = await owner.GetAtAsync($"{Root}/transactions/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.Forbidden, partial.StatusCode);
        Assert.Equal("forbidden", (await partial.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.Forbidden, write.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownGroup.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownLink.StatusCode);
    }

    private static object RateBody(string currency, string rate) => new { currency, rate_type = "closing", period_end = "2026-12-31", rate };

    private static async Task<JsonElement> DataAsync(HttpResponseMessage response)
    {
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data");
    }

    private Task<List<PassiveInvoice>> MirrorsAsync(Guid tenant) =>
        factory.InGlobalScopeAsync(ctx => ctx.Set<PassiveInvoice>().IgnoreQueryFilters([QueryFilterNames.Tenant]).Where(p => p.TenantId == tenant).ToListAsync());
}
