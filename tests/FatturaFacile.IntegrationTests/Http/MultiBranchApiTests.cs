// <copyright file="MultiBranchApiTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Branches, assignments, context and separate VAT activities of the multi-branch module, over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class MultiBranchApiTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/multi-branch";

    /// <summary>An Italian company manages branches and their letterhead.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task ItalianBranches_AreManaged()
    {
        var (world, client) = await StartAsync("BranchIt", "IT");
        using var http = client;

        var head = await DataAsync(await client.PostJsonAsync($"{Root}/branches", Italian("hq", "Headquarters_SedeLegale", headquarters: true)), HttpStatusCode.Created);
        var shop = await DataAsync(await client.PostJsonAsync($"{Root}/branches", new { branch_code = "shop", name = "Shop <1>", branch_type = "RetailStore" }), HttpStatusCode.Created);
        var id = shop.GetProperty("id").GetString();
        using var duplicate = await client.PostJsonAsync($"{Root}/branches", new { branch_code = "HQ", name = "Again", branch_type = "RetailStore" });
        using var empty = await client.PostJsonAsync($"{Root}/branches", new { });
        using var badReference = await client.PostJsonAsync($"{Root}/branches", new { branch_code = "x", name = "X", branch_type = "RetailStore", default_warehouse_id = Guid.NewGuid(), default_geo_price_list_id = Guid.NewGuid() });
        using var noProvince = await client.PostJsonAsync($"{Root}/branches", new { branch_code = "r", name = "R", branch_type = "RegisteredBranch_SuccursaleZEFIX_UnitaLocaleREA" });
        var changed = await DataAsync(await client.PutJsonAsync($"{Root}/branches/{id}", new { is_headquarters = true, address_city = "Milano", address_street = "Via Roma 1" }));
        var listed = await DataAsync(await client.GetAtAsync($"{Root}/branches?search=sho&is_active=1&branch_type=RetailStore"));
        var all = await DataAsync(await client.GetAtAsync($"{Root}/branches"));
        using var badType = await client.GetAtAsync($"{Root}/branches?branch_type=Other");
        var found = await DataAsync(await client.GetAtAsync($"{Root}/branches/{id}"));
        var letterhead = await DataAsync(await client.GetAtAsync($"{Root}/branches/{id}/letterhead"));
        using var missing = await client.GetAtAsync($"{Root}/branches/{Guid.NewGuid()}");
        using var deleted = await client.DeleteAtAsync($"{Root}/branches/{head.GetProperty("id").GetString()}");
        using var gone = await client.GetAtAsync($"{Root}/branches/{head.GetProperty("id").GetString()}");

        Assert.NotEqual(Guid.Empty, world.Tenant);
        Assert.Equal("HQ", head.GetProperty("branch_code").GetString());
        Assert.Equal("IT", shop.GetProperty("address_country").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        Assert.True((await empty.ReadJsonAsync()).HasError("branch_code"));
        var references = await badReference.ReadJsonAsync();
        Assert.True(references.HasError("default_warehouse_id"));
        Assert.True(references.HasError("default_geo_price_list_id"));
        Assert.Equal("rea_province_required", await CodeAsync(noProvince, HttpStatusCode.UnprocessableEntity));
        Assert.True(changed.GetProperty("is_headquarters").GetBoolean());
        Assert.Equal(1, listed.GetArrayLength());
        Assert.Equal("SHOP", all[0].GetProperty("branch_code").GetString());
        Assert.False(all[1].GetProperty("is_headquarters").GetBoolean());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, badType.StatusCode);
        Assert.Equal("Milano", found.GetProperty("address_city").GetString());
        Assert.Contains("Shop &lt;1&gt;", letterhead.GetProperty("header_html").GetString(), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal("branch_not_found", await CodeAsync(gone, HttpStatusCode.NotFound));
    }

    /// <summary>A Swiss branch follows the registry rules and cannot use separate activities.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task SwissBranches_FollowTheRegistryRules()
    {
        var (_, client) = await StartAsync("BranchCh", "CH");
        using var http = client;

        using var noCanton = await client.PostJsonAsync($"{Root}/branches", new { branch_code = "zh", name = "Zurich", branch_type = "RetailStore" });
        var created = await DataAsync(
            await client.PostJsonAsync($"{Root}/branches", new { branch_code = "lu", name = "Lugano", branch_type = "RetailStore", canton_code = "ti", default_language = "it", qr_iban = InvoiceExtrasTestSupport.QrIban }),
            HttpStatusCode.Created);
        var letterhead = await DataAsync(await client.GetAtAsync($"{Root}/branches/{created.GetProperty("id").GetString()}/letterhead"));
        using var activity = await client.PostJsonAsync($"{Root}/art36/activities", Activity("A"));

        Assert.Equal("canton_invalid", await CodeAsync(noCanton, HttpStatusCode.UnprocessableEntity));
        Assert.Equal("CH", created.GetProperty("address_country").GetString());
        Assert.Equal(InvoiceExtrasTestSupport.QrIban, letterhead.GetProperty("qr_iban").GetString());
        Assert.Equal("TI", letterhead.GetProperty("registry").GetProperty("canton").GetString());
        Assert.Equal("art36_not_applicable_ch", await CodeAsync(activity, HttpStatusCode.UnprocessableEntity));
    }

    /// <summary>Separate activities are managed and protected while a branch uses one.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task SeparateActivities_AreManaged()
    {
        var (_, client) = await StartAsync("BranchArt36", "IT");
        using var http = client;

        var first = await DataAsync(await client.PostJsonAsync($"{Root}/art36/activities", Activity("a1", main: true)), HttpStatusCode.Created);
        var second = await DataAsync(await client.PostJsonAsync($"{Root}/art36/activities", Activity("b2")), HttpStatusCode.Created);
        var id = second.GetProperty("id").GetString();
        using var duplicate = await client.PostJsonAsync($"{Root}/art36/activities", Activity("A1"));
        using var invalid = await client.PostJsonAsync($"{Root}/art36/activities", new { activity_code = "c", ateco_code = "x", pro_rata_deduction_pct = 101 });
        _ = await DataAsync(await client.PutJsonAsync($"{Root}/art36/activities/{id}", new { is_main_activity = true, ateco_code = "47.11" }));
        var listed = await DataAsync(await client.GetAtAsync($"{Root}/art36/activities?is_active=1"));
        var shown = await DataAsync(await client.GetAtAsync($"{Root}/art36/activities/{id}"));
        var branch = await DataAsync(
            await client.PostJsonAsync($"{Root}/branches", new { branch_code = "s", name = "S", branch_type = "WarehouseHub", separate_vat_activity_art36_id = id }),
            HttpStatusCode.Created);
        using var inUse = await client.DeleteAtAsync($"{Root}/art36/activities/{id}");
        using var deleted = await client.DeleteAtAsync($"{Root}/art36/activities/{first.GetProperty("id").GetString()}");
        using var missing = await client.GetAtAsync($"{Root}/art36/activities/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        var errors = await invalid.ReadJsonAsync();
        Assert.True(errors.HasError("ateco_code"));
        Assert.True(errors.HasError("pro_rata_deduction_pct"));
        Assert.Equal("B2", listed[0].GetProperty("activity_code").GetString());
        Assert.False(listed[1].GetProperty("is_main_activity").GetBoolean());
        Assert.Equal("47.11", shown.GetProperty("ateco_code").GetString());
        Assert.Equal("B2", branch.GetProperty("separate_vat_activity_code").GetString());
        Assert.Equal("art36_activity_in_use", await CodeAsync(inUse, HttpStatusCode.Conflict));
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal("art36_activity_not_found", await CodeAsync(missing, HttpStatusCode.NotFound));
    }

    /// <summary>Assignments restrict the branches a member sees; the active branch header narrows the list.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Assignments_ScopeTheContext()
    {
        var (world, client) = await StartAsync("BranchScope", "IT");
        using var http = client;
        var one = await DataAsync(await client.PostJsonAsync($"{Root}/branches", new { branch_code = "one", name = "One", branch_type = "RetailStore" }), HttpStatusCode.Created);
        var two = await DataAsync(await client.PostJsonAsync($"{Root}/branches", new { branch_code = "two", name = "Two", branch_type = "RetailStore" }), HttpStatusCode.Created);
        var first = one.GetProperty("id").GetString();
        var second = two.GetProperty("id").GetString();
        var (memberId, memberEmail) = await factory.AddMemberAsync(world.Tenant, "branch-member", TenantRoles.Member, "multi_branch.read");
        var url = $"{Root}/users/{memberId}/branch-assignments";

        var before = await DataAsync(await client.GetAtAsync($"{Root}/context"));
        using var missing = await client.PutJsonAsync(url, new { });
        using var unknownBranch = await client.PutJsonAsync(url, new { assignments = new[] { new { branch_id = Guid.NewGuid() } } });
        using var twoDefaults = await client.PutJsonAsync(url, new { assignments = new[] { new { branch_id = first, is_default_branch = true }, new { branch_id = second, is_default_branch = true } } });
        using var stranger = await client.GetAtAsync($"{Root}/users/{Guid.NewGuid()}/branch-assignments");
        var saved = await DataAsync(await client.PutJsonAsync(url, new { assignments = new[] { new { branch_id = first, is_default_branch = true } } }));
        var read = await DataAsync(await client.GetAtAsync(url));
        using var memberClient = await factory.CreateBearerClientAsync(memberEmail);
        var context = await DataAsync(await memberClient.GetAtAsync($"{Root}/context"));
        using var forbidden = await memberClient.GetAtAsync($"{Root}/branches/{second}");
        using var readOnly = await memberClient.PostJsonAsync($"{Root}/branches", new { });
        client.DefaultRequestHeaders.Add("X-Active-Branch-Id", second);
        var narrowed = await DataAsync(await client.GetAtAsync($"{Root}/branches"));

        Assert.False(before.GetProperty("scoping_in_use").GetBoolean());
        Assert.True(before.GetProperty("can_view_all_branches").GetBoolean());
        Assert.True((await missing.ReadJsonAsync()).HasError("assignments"));
        Assert.True((await unknownBranch.ReadJsonAsync()).HasError("assignments.0.branch_id"));
        Assert.Equal("default_branch_ambiguous", await CodeAsync(twoDefaults, HttpStatusCode.UnprocessableEntity));
        Assert.Equal("user_not_found", await CodeAsync(stranger, HttpStatusCode.NotFound));
        Assert.Equal("ONE", saved[0].GetProperty("branch_code").GetString());
        Assert.Equal(1, read.GetArrayLength());
        Assert.True(context.GetProperty("scoping_in_use").GetBoolean());
        Assert.False(context.GetProperty("can_view_all_branches").GetBoolean());
        Assert.Equal(first, context.GetProperty("default_branch_id").GetString());
        Assert.Equal(1, context.GetProperty("branches").GetArrayLength());
        Assert.Equal(HttpStatusCode.NotFound, forbidden.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readOnly.StatusCode);
        Assert.Equal("TWO", Assert.Single(narrowed.EnumerateArray().ToList()).GetProperty("branch_code").GetString());
    }

    private static object Italian(string code, string type, bool headquarters) =>
        new { branch_code = code, name = code, branch_type = type, rea_office_province = "mi", rea_local_unit_number = "1", is_headquarters = headquarters };

    private static object Activity(string code, bool main = false) =>
        new { activity_code = code, description = "Retail", regime_type = "Mandatory_Art36_Co2_4", is_main_activity = main };

    private static async Task<JsonElement> DataAsync(HttpResponseMessage response, HttpStatusCode expected = HttpStatusCode.OK)
    {
        Assert.Equal(expected, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data");
    }

    private static async Task<string?> CodeAsync(HttpResponseMessage response, HttpStatusCode expected)
    {
        Assert.Equal(expected, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("code").GetString();
    }

    private async Task<(CatalogWorld World, HttpClient Client)> StartAsync(string label, string country)
    {
        var world = await factory.SeedInvoicingWorldAsync(label);
        _ = await factory.UseSwissPaymentsAsync(world.Tenant, country);
        return (world, await factory.CreateBearerClientAsync(world.OwnerEmail));
    }
}
