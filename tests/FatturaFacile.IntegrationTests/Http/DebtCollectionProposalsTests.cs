// <copyright file="DebtCollectionProposalsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.DunningTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The dunning texts and the proposal of the next notices.</summary>
/// <param name="factory">The API host.</param>
public sealed class DebtCollectionProposalsTests(DunningFactory factory) : IClassFixture<DunningFactory>
{
    [Fact]
    public async Task Templates_AreListedFilteredAndEdited_ThroughACopyOfTheGlobalText()
    {
        var world = await factory.SeedPurchasesWorldAsync("DcTemplates");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var all = await owner.GetAtAsync($"{Root}/templates");
        var rows = (await all.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        Assert.Equal(HttpStatusCode.OK, all.StatusCode);
        Assert.NotEmpty(rows);
        Assert.DoesNotContain(rows, r => string.Equals(r.GetProperty("code").GetString(), "labels", StringComparison.Ordinal) || string.Equals(r.GetProperty("code").GetString(), "betreibung", StringComparison.Ordinal));
        Assert.All(rows, r => Assert.True(r.GetProperty("is_global").GetBoolean()));

        using var filtered = await owner.GetAtAsync($"{Root}/templates?code=level_1&locale=it");
        var one = (await filtered.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        Assert.All(one, r => Assert.Equal("level_1", r.GetProperty("code").GetString()));
        var globalId = one[0].GetProperty("id").GetGuid();

        using var edited = await owner.PutAsJsonAsync($"{Root}/templates/{globalId}", new { subject = "Nuovo oggetto", body = "Nuovo testo {{customer_name}}" });
        var copy = (await edited.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, edited.StatusCode);
        Assert.NotEqual(globalId, copy.GetProperty("id").GetGuid());
        Assert.False(copy.GetProperty("is_global").GetBoolean());

        using var again = await owner.PutAsJsonAsync($"{Root}/templates/{copy.GetProperty("id").GetGuid()}", new { subject = "Ancora", body = "Testo" });
        var second = (await again.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(copy.GetProperty("id").GetGuid(), second.GetProperty("id").GetGuid());
        Assert.Equal("Ancora", second.GetProperty("subject").GetString());

        using var missing = await owner.PutAsJsonAsync($"{Root}/templates/{Guid.NewGuid()}", new { subject = "x", body = "y" });
        using var invalid = await owner.PutAsJsonAsync($"{Root}/templates/{globalId}", new { subject = new string('s', 256) });
        using var forbidden = await reader.PutAsJsonAsync($"{Root}/templates/{globalId}", new { subject = "x", body = "y" });
        using var denied = await member.GetAtAsync($"{Root}/templates");
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("subject", "body");
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
    }

    [Fact]
    public async Task Proposals_ListTheOverdueItemsAndGroupThemPerCustomer()
    {
        var world = await factory.SeedPurchasesWorldAsync("DcProposals");
        _ = await factory.UseSwissPaymentsAsync(world.Tenant, "IT");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var customer = await factory.AddContactAsync(world.Tenant, "Cliente Moroso", country: "IT", configure: c => c.SetChannels("moroso@example.test", null));
        var first = await factory.AddOverdueItemAsync(world.Tenant, customer, 300m);
        var second = await factory.AddOverdueItemAsync(world.Tenant, customer, 200m);

        using var response = await client.GetAtAsync($"{Root}/proposals?as_of={AsOf}&customer_id={customer}");
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var items = data.GetProperty("items").EnumerateArray().ToList();
        Assert.Equal(2, items.Count);
        Assert.Contains(items, i => i.GetProperty("receivable_item_id").GetGuid() == first);
        Assert.Contains(items, i => i.GetProperty("receivable_item_id").GetGuid() == second);
        Assert.All(items, i => Assert.Equal("proposed", i.GetProperty("status").GetString()));
        var group = Assert.Single(data.GetProperty("groups").EnumerateArray());
        Assert.Equal(customer, group.GetProperty("customer_id").GetGuid());
        Assert.Equal(2, group.GetProperty("receivable_item_ids").GetArrayLength());
        Assert.Equal(500m, group.GetProperty("principal").AsDecimal());
        Assert.True(group.GetProperty("has_email").GetBoolean());

        using var search = await client.GetAtAsync($"{Root}/proposals?as_of={AsOf}&search=Inesistente");
        using var jurisdiction = await client.GetAtAsync($"{Root}/proposals?as_of={AsOf}&jurisdiction=CH&customer_id={customer}");
        var none = (await search.ReadJsonAsync()).GetProperty("data");
        var other = (await jurisdiction.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(0, none.GetProperty("items").GetArrayLength());
        Assert.Equal(0, other.GetProperty("items").GetArrayLength());
    }

    [Fact]
    public async Task Proposals_WithInvalidFilters_AreRejected_AndTheModuleGuardsAccess()
    {
        var world = await factory.SeedPurchasesWorldAsync("DcProposalsInvalid");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var invalid = await owner.GetAtAsync($"{Root}/proposals?as_of=oggi&jurisdiction=XX&currency=US&customer_id=nope&level=9&include_excluded=maybe");
        using var allowed = await reader.GetAtAsync($"{Root}/proposals?as_of={AsOf}");
        using var denied = await member.GetAtAsync($"{Root}/proposals");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("as_of", "jurisdiction", "currency", "customer_id", "level", "include_excluded");
        Assert.Equal(HttpStatusCode.OK, allowed.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
    }

    [Fact]
    public async Task Generate_CreatesTheNotices_AndAdvancesTheCase()
    {
        var world = await factory.SeedPurchasesWorldAsync("DcGenerate");
        _ = await factory.UseSwissPaymentsAsync(world.Tenant, "IT");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var customer = await factory.AddContactAsync(world.Tenant, "Cliente Da Sollecitare", country: "IT", configure: c => c.SetChannels("sollecito@example.test", null));
        var item = await factory.AddOverdueItemAsync(world.Tenant, customer);
        var proposal = (await (await client.GetAtAsync($"{Root}/proposals?as_of={AsOf}&customer_id={customer}")).ReadJsonAsync()).GetProperty("data");

        using var response = await client.PostAsJsonAsync($"{Root}/proposals/generate", GenerationBody(proposal, ("channel", "email"), ("post_charges", true)));
        using var forbidden = await reader.PostAsJsonAsync($"{Root}/proposals/generate", GenerationBody(proposal));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        var notice = Assert.Single(data.GetProperty("notices").EnumerateArray());
        Assert.Matches(@"^DC-\d{4}-\d{6}$", notice.GetProperty("number").GetString());
        Assert.Equal("draft", notice.GetProperty("status").GetString());
        Assert.Equal(customer, notice.GetProperty("customer_id").GetGuid());
        Assert.Equal(500m, notice.GetProperty("principal").AsDecimal());
        Assert.Equal(item, Assert.Single(notice.GetProperty("lines").EnumerateArray()).GetProperty("receivable_item_id").GetGuid());
    }

    [Fact]
    public async Task Generate_WithInvalidOrUnproposableGroups_IsRejected()
    {
        var world = await factory.SeedPurchasesWorldAsync("DcGenerateInvalid");
        _ = await factory.UseSwissPaymentsAsync(world.Tenant, "IT");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var customer = await factory.AddContactAsync(world.Tenant, "Cliente Senza Ritardo", country: "IT");

        using var empty = await client.PostAsJsonAsync($"{Root}/proposals/generate", new { groups = Array.Empty<object>(), channel = "carrier-pigeon", locale = "xx", as_of = "ieri" });
        using var unknown = await client.PostAsJsonAsync($"{Root}/proposals/generate", new
        {
            as_of = AsOf,
            groups = new[] { new { customer_id = customer, currency = "EUR", level = 1, receivable_item_ids = new[] { Guid.NewGuid() } } },
        });
        using var badLevel = await client.PostAsJsonAsync($"{Root}/proposals/generate", new
        {
            groups = new[] { new { customer_id = customer, currency = "EUR", level = 7, receivable_item_ids = new[] { Guid.NewGuid() } } },
        });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        (await empty.ReadJsonAsync()).AssertErrors("groups", "channel", "locale", "as_of");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badLevel.StatusCode);
    }

    [Fact]
    public async Task Generate_WithDispatch_QueuesABatch_AndTheLedgerRemembersThePostedInterest()
    {
        var world = await factory.SeedPurchasesWorldAsync("DcGenerateDispatch");
        _ = await factory.UseSwissPaymentsAsync(world.Tenant, "IT");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var customer = await factory.AddContactAsync(world.Tenant, "Cliente Interessi", country: "IT", configure: c => c.SetChannels("interessi@example.test", null));
        var item = await factory.AddOverdueItemAsync(world.Tenant, customer, 1000m);
        var proposal = (await (await client.GetAtAsync($"{Root}/proposals?as_of={AsOf}&customer_id={customer}")).ReadJsonAsync()).GetProperty("data");

        using var response = await client.PostAsJsonAsync($"{Root}/proposals/generate", GenerationBody(proposal, ("channel", "email"), ("dispatch", true), ("post_charges", true)));

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(JsonValueKind.Object, data.GetProperty("batch").ValueKind);
        var notice = data.GetProperty("notices").EnumerateArray().Single();
        Assert.Equal("sent", notice.GetProperty("status").GetString());

        using var calculation = await client.PostAsJsonAsync($"{Root}/calculate", new { receivable_item_id = item, as_of = AsOf });
        var calculated = (await calculation.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(notice.GetProperty("interest").AsDecimal(), calculated.GetProperty("already_posted").AsDecimal());
    }
}
