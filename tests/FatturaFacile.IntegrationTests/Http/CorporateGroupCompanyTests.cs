// <copyright file="CorporateGroupCompanyTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using FatturaFacile.Domain.Ledger;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Companies, accounting settings, members and sites of the corporate group, over HTTP.</summary>
/// <param name="factory">The API factory.</param>
public sealed class CorporateGroupCompanyTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/corporate-group/companies";

    /// <summary>The owner manages companies, their structure and their sites.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Owner_ManagesCompaniesAndSites()
    {
        var world = await SeedAsync("CgCrud");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var parent = await CreateAsync(client, new { code = "par", name = "Parent", country = "CH", currency = "CHF" });
        var child = await CreateAsync(client, new { code = "CHI", legal_name = "Child", parent_company_id = parent, consolidation_method = "equity", ownership_percentage = 40 });
        using var duplicate = await client.PostJsonAsync(Root, new { code = "PAR", legal_name = "Again" });
        using var invalid = await client.PostJsonAsync(Root, new { code = string.Empty, ownership_percentage = 101, consolidation_method = "other" });
        using var self = await client.PutJsonAsync($"{Root}/{parent}", new { parent_company_id = parent });
        using var cycle = await client.PutJsonAsync($"{Root}/{parent}", new { parent_company_id = child });
        var changed = await DataAsync(await client.PutJsonAsync($"{Root}/{child}", new { name = "Renamed", is_active = false, shares_master_data = true }));
        var site = await DataAsync(await client.PostJsonAsync($"{Root}/{child}/sites", new { code = "HQ", name = "Head office", site_type = "headquarters" }), HttpStatusCode.Created);
        using var siteAgain = await client.PostJsonAsync($"{Root}/{child}/sites", new { code = "HQ", name = "Other" });
        var sites = await DataAsync(await client.GetAtAsync($"{Root}/{child}/sites"));
        var shown = await DataAsync(await client.GetAtAsync($"{Root}/{child}"));
        var listed = await DataAsync(await client.GetAtAsync(Root));
        var siteRoute = $"{Root}/{child}/sites/{site.GetProperty("id").GetString()}";
        using var wrongCompany = await client.DeleteAtAsync($"{Root}/{parent}/sites/{site.GetProperty("id").GetString()}");
        using var siteDeleted = await client.DeleteAtAsync(siteRoute);
        using var siteGone = await client.DeleteAtAsync(siteRoute);
        using var deleted = await client.DeleteAtAsync($"{Root}/{child}");
        using var gone = await client.GetAtAsync($"{Root}/{child}");

        Assert.Equal("company_code_taken", await CodeAsync(duplicate, HttpStatusCode.Conflict));
        var errors = await invalid.ReadJsonAsync();
        Assert.True(errors.HasError("code"));
        Assert.True(errors.HasError("legal_name"));
        Assert.True(errors.HasError("ownership_percentage"));
        Assert.True(errors.HasError("consolidation_method"));
        Assert.True((await self.ReadJsonAsync()).HasError("parent_company_id"));
        Assert.True((await cycle.ReadJsonAsync()).HasError("parent_company_id"));
        Assert.Equal("Renamed", changed.GetProperty("legal_name").GetString());
        Assert.Equal("Renamed", changed.GetProperty("name").GetString());
        Assert.Equal("40.00", changed.GetProperty("ownership_percentage").GetString());
        Assert.False(changed.GetProperty("is_active").GetBoolean());
        Assert.True((await siteAgain.ReadJsonAsync()).HasError("code"));
        Assert.Equal(1, sites.GetArrayLength());
        Assert.Equal("HQ", shown.GetProperty("sites")[0].GetProperty("code").GetString());
        Assert.Equal(JsonValueKind.Null, shown.GetProperty("accounting_settings").ValueKind);
        Assert.Equal(2, listed.GetArrayLength());
        Assert.Equal("company_site_not_found", await CodeAsync(wrongCompany, HttpStatusCode.NotFound));
        Assert.Equal(HttpStatusCode.NoContent, siteDeleted.StatusCode);
        Assert.Equal("company_site_not_found", await CodeAsync(siteGone, HttpStatusCode.NotFound));
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal("company_not_found", await CodeAsync(gone, HttpStatusCode.NotFound));
    }

    /// <summary>The accounts of a company never belong to a sibling company.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task AccountingSettings_TakeOwnAndSharedAccounts()
    {
        var world = await SeedAsync("CgAccounts");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var first = await CreateAsync(client, new { code = "A", legal_name = "A" });
        var second = await CreateAsync(client, new { code = "B", legal_name = "B" });
        var own = await AccountAsync(world.Tenant, first, "1300");
        var shared = await AccountAsync(world.Tenant, company: null, "2300");
        var sibling = await AccountAsync(world.Tenant, second, "4100");
        var route = $"{Root}/{first}/accounting-settings";

        var saved = await DataAsync(await client.PutJsonAsync(route, new { ic_receivable_account_id = own, ic_payable_account_id = shared }));
        var partial = await DataAsync(await client.PutJsonAsync(route, new { ic_payable_account_id = (Guid?)null }));
        using var refused = await client.PutJsonAsync(route, new { ic_revenue_account_id = sibling });
        var read = await DataAsync(await client.GetAtAsync(route));

        Assert.Equal(own, saved.GetProperty("ic_receivable_account_id").GetGuid());
        Assert.Equal(own, partial.GetProperty("ic_receivable_account_id").GetGuid());
        Assert.Equal(JsonValueKind.Null, partial.GetProperty("ic_payable_account_id").ValueKind);
        Assert.True((await refused.ReadJsonAsync()).HasError("ic_revenue_account_id"));
        Assert.Equal(saved.GetProperty("id").GetGuid(), read.GetProperty("id").GetGuid());
    }

    /// <summary>A member reaches only the granted company, and never creates, deletes or manages members.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Members_AreRestricted()
    {
        var world = await SeedAsync("CgMembers");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        var first = await CreateAsync(owner, new { code = "A", legal_name = "A" });
        var second = await CreateAsync(owner, new { code = "B", legal_name = "B" });
        var members = $"{Root}/{first}/members";

        using var before = await member.GetAtAsync(Root);
        using var stranger = await owner.PostJsonAsync(members, new { user_id = Guid.NewGuid(), role = "viewer" });
        using var badRole = await owner.PostJsonAsync(members, new { user_id = world.Member, role = "boss" });
        _ = await DataAsync(await owner.PostJsonAsync(members, new { user_id = world.Member, role = "viewer" }), HttpStatusCode.Created);
        _ = await DataAsync(await owner.PostJsonAsync(members, new { user_id = world.Member, role = "company_admin" }), HttpStatusCode.Created);
        var listedMembers = await DataAsync(await owner.GetAtAsync(members));
        var visible = await DataAsync(await member.GetAtAsync(Root));
        using var hidden = await member.GetAtAsync($"{Root}/{second}");
        using var updated = await member.PutJsonAsync($"{Root}/{first}", new { trade_name = "Alpha" });
        using var create = await member.PostJsonAsync(Root, new { code = "C", legal_name = "C" });
        using var delete = await member.DeleteAtAsync($"{Root}/{first}");
        using var readMembers = await member.GetAtAsync(members);
        using var addMember = await member.PostJsonAsync(members, new { user_id = world.Member, role = "viewer" });
        using var removeMember = await member.DeleteAtAsync($"{members}/{world.Member}");
        using var foreignHeader = new HttpRequestMessage(HttpMethod.Get, Root);
        foreignHeader.Headers.Add("X-Company-Id", second.ToString());
        using var pinned = await member.SendAsync(foreignHeader);
        using var removed = await owner.DeleteAtAsync($"{members}/{world.Member}");
        using var removedAgain = await owner.DeleteAtAsync($"{members}/{world.Member}");
        using var after = await member.GetAtAsync($"{Root}/{first}");

        Assert.Equal("company_permission_denied", await CodeAsync(before, HttpStatusCode.Forbidden));
        Assert.True((await stranger.ReadJsonAsync()).HasError("user_id"));
        Assert.True((await badRole.ReadJsonAsync()).HasError("role"));
        Assert.Equal(1, listedMembers.GetArrayLength());
        Assert.Equal(1, visible.GetArrayLength());
        Assert.Equal("company_permission_denied", await CodeAsync(hidden, HttpStatusCode.Forbidden));
        Assert.Equal(HttpStatusCode.OK, updated.StatusCode);
        Assert.Equal("company_admin_required", await CodeAsync(create, HttpStatusCode.Forbidden));
        Assert.Equal("company_admin_required", await CodeAsync(delete, HttpStatusCode.Forbidden));
        Assert.Equal("company_admin_required", await CodeAsync(readMembers, HttpStatusCode.Forbidden));
        Assert.Equal("company_admin_required", await CodeAsync(addMember, HttpStatusCode.Forbidden));
        Assert.Equal("company_admin_required", await CodeAsync(removeMember, HttpStatusCode.Forbidden));
        Assert.Equal("company_access_revoked", await CodeAsync(pinned, HttpStatusCode.Forbidden));
        Assert.Equal(HttpStatusCode.NoContent, removed.StatusCode);
        Assert.Equal("company_member_not_found", await CodeAsync(removedAgain, HttpStatusCode.NotFound));
        Assert.Equal(HttpStatusCode.Forbidden, after.StatusCode);
    }

    private static async Task<Guid> CreateAsync(HttpClient client, object body) =>
        (await DataAsync(await client.PostJsonAsync(Root, body), HttpStatusCode.Created)).GetProperty("id").GetGuid();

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

    private Task<(Guid Tenant, string OwnerEmail, Guid Member, string MemberEmail)> SeedAsync(string label) =>
        factory.InGlobalScopeAsync(async context =>
        {
            var suffix = Guid.NewGuid().ToString("N")[..8];
            var tenant = await TestData.AddTenantAsync(context, $"{label} {suffix}");
            var owner = await TestData.AddUserAsync(context, $"{label}-owner-{suffix}@api.test", activeTenantId: tenant.Id);
            var member = await TestData.AddUserAsync(context, $"{label}-member-{suffix}@api.test", activeTenantId: tenant.Id);
            _ = await TestData.AddMembershipAsync(context, tenant.Id, owner.Id, TenantRoles.Owner);
            _ = await TestData.AddMembershipAsync(context, tenant.Id, member.Id, TenantRoles.Member);
            return (tenant.Id, owner.Email!, member.Id, member.Email!);
        });

    private Task<Guid> AccountAsync(Guid tenant, Guid? company, string code) =>
        factory.InGlobalScopeAsync(async context =>
        {
            var account = new LedgerAccount(code, "Account " + code, "asset", "debit");
            account.AssignTenant(tenant);
            account.AssignCompany(company);
            _ = context.Set<LedgerAccount>().Add(account);
            _ = await context.SaveChangesAsync();
            return account.Id;
        });
}
