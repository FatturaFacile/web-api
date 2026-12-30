// <copyright file="AdminUserTenantAccessTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class AdminUserTenantAccessTests(IamAccessFactory factory) : IClassFixture<IamAccessFactory>
{
    private static readonly string[] Routes =
    [
        $"{AdminTestSupport.Base}/access-options",
        $"{AdminTestSupport.Base}/users",
        $"{AdminTestSupport.Base}/tenants",
        $"{AdminTestSupport.Base}/users/{Guid.Empty}/tenants",
    ];

    [Fact]
    public async Task EveryRoute_RequiresAnAuthenticatedPlatformAdministrator()
    {
        var world = await factory.SeedAdminWorldAsync("adm-auth");
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var path = $"{AdminTestSupport.Base}/users/{world.MemberId}/tenants/{world.TenantId}";

        foreach (var route in Routes)
        {
            using var unauthenticated = await anonymous.GetAtAsync(route);
            using var forbidden = await owner.GetAtAsync(route);
            Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
            Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        }

        using var anonymousPut = await anonymous.PutAsJsonAsync(path, new { });
        using var forbiddenPut = await owner.PutAsJsonAsync(path, new { });
        using var anonymousDelete = await anonymous.DeleteAtAsync(path);
        using var forbiddenDelete = await owner.DeleteAtAsync(path);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousPut.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenPut.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousDelete.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbiddenDelete.StatusCode);
    }

    [Fact]
    public async Task AccessOptions_ListRolesModulesAndLevels()
    {
        using var admin = await AdminAsync();

        using var response = await admin.GetAtAsync($"{AdminTestSupport.Base}/access-options");
        var body = await response.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var data = body.GetProperty("data");
        Assert.Contains("owner", data.GetProperty("roles").EnumerateArray().Select(e => e.GetString()));
        Assert.Equal(["default", "blocked", "read", "write"], data.GetProperty("levels").EnumerateArray().Select(e => e.GetString()));
        Assert.NotEmpty(data.GetProperty("modules").EnumerateArray());
        Assert.False(string.IsNullOrWhiteSpace(body.GetProperty("message").GetString()));
    }

    [Fact]
    public async Task Users_AreSearchedAndPaged()
    {
        var world = await factory.SeedAdminWorldAsync("adm-users");
        using var admin = await AdminAsync();

        using var all = await admin.GetAtAsync($"{AdminTestSupport.Base}/users?search={world.Suffix}&per_page=2");
        var firstPage = await all.ReadJsonAsync();
        using var second = await admin.GetAtAsync($"{AdminTestSupport.Base}/users?search={world.Suffix}&per_page=2&page=2");
        var secondPage = await second.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.OK, all.StatusCode);
        Assert.Equal(2, firstPage.GetProperty("data").GetArrayLength());
        Assert.Equal(4, firstPage.GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal(2, firstPage.GetProperty("meta").GetProperty("last_page").GetInt32());
        Assert.Equal(2, firstPage.GetProperty("meta").GetProperty("per_page").GetInt32());
        Assert.Equal(2, secondPage.GetProperty("data").GetArrayLength());
        Assert.Equal(2, secondPage.GetProperty("meta").GetProperty("current_page").GetInt32());
        var row = firstPage.GetProperty("data")[0];
        Assert.True(row.TryGetProperty("is_active", out _));
        Assert.Contains(world.Suffix, row.GetProperty("email").GetString(), StringComparison.Ordinal);
    }

    [Theory]
    [InlineData("per_page=0")]
    [InlineData("per_page=101")]
    [InlineData("per_page=abc")]
    public async Task Listings_RejectInvalidPaging(string query)
    {
        using var admin = await AdminAsync();

        using var users = await admin.GetAtAsync($"{AdminTestSupport.Base}/users?{query}");
        using var tenants = await admin.GetAtAsync($"{AdminTestSupport.Base}/tenants?{query}");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, users.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tenants.StatusCode);
        Assert.True((await users.ReadJsonAsync()).HasError("per_page"));
        Assert.True((await tenants.ReadJsonAsync()).HasError("per_page"));
    }

    [Fact]
    public async Task Listings_RejectATooLongSearch()
    {
        using var admin = await AdminAsync();
        var search = new string('a', 101);

        using var users = await admin.GetAtAsync($"{AdminTestSupport.Base}/users?search={search}");
        using var tenants = await admin.GetAtAsync($"{AdminTestSupport.Base}/tenants?search={search}");

        Assert.True((await users.ReadJsonAsync()).HasError("search"));
        Assert.True((await tenants.ReadJsonAsync()).HasError("search"));
    }

    [Fact]
    public async Task Tenants_AreSearchedByName()
    {
        var world = await factory.SeedAdminWorldAsync("adm-tenants");
        using var admin = await AdminAsync();

        using var response = await admin.GetAtAsync($"{AdminTestSupport.Base}/tenants?search={world.Suffix}&per_page=1");
        var body = await response.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var rows = body.GetProperty("data");
        Assert.Equal(1, rows.GetArrayLength());
        Assert.Contains(world.Suffix, rows[0].GetProperty("name").GetString(), StringComparison.Ordinal);
        Assert.True(rows[0].TryGetProperty("id", out _));
    }

    [Fact]
    public async Task UserTenants_ListTheMembershipsOfAUserOfAnyCompany()
    {
        var world = await factory.SeedAdminWorldAsync("adm-list");
        using var admin = await AdminAsync();

        using var response = await admin.GetAtAsync($"{AdminTestSupport.Base}/users/{world.MemberId}/tenants");
        var body = await response.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var row = Assert.Single(body.GetProperty("data").EnumerateArray());
        Assert.Equal(world.TenantId.ToString(), row.GetProperty("tenant_id").GetString());
        Assert.Equal(world.TenantName, row.GetProperty("tenant_name").GetString());
        Assert.Equal("member", row.GetProperty("role").GetString());
        Assert.False(row.GetProperty("suspended").GetBoolean());
        Assert.Equal("read", row.GetProperty("modules").GetProperty("crm").GetString());
    }

    [Fact]
    public async Task UserTenants_OfAnUnknownUserAreNotFound()
    {
        using var admin = await AdminAsync();

        using var response = await admin.GetAtAsync($"{AdminTestSupport.Base}/users/{Guid.NewGuid()}/tenants");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Save_GrantsAccessAndUpdatesRoleAndModules()
    {
        var world = await factory.SeedAdminWorldAsync("adm-save");
        using var admin = await AdminAsync();
        var path = $"{AdminTestSupport.Base}/users/{world.RequesterId}/tenants/{world.TenantId}";

        using var created = await admin.PutAsJsonAsync(path, new { role = "accountant", modules = new { crm = "write", invoicing = "blocked" } });
        var createdBody = await created.ReadJsonAsync();
        using var updated = await admin.PutAsJsonAsync(path, new { modules = new { crm = "read" }, custom_role_id = (string?)null });
        var updatedBody = await updated.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.OK, created.StatusCode);
        var row = createdBody.GetProperty("data")[0];
        Assert.Equal("accountant", row.GetProperty("role").GetString());
        Assert.Equal("write", row.GetProperty("modules").GetProperty("crm").GetString());
        Assert.Equal("blocked", row.GetProperty("modules").GetProperty("invoicing").GetString());
        var changed = updatedBody.GetProperty("data")[0];
        Assert.Equal("accountant", changed.GetProperty("role").GetString());
        Assert.Equal("read", changed.GetProperty("modules").GetProperty("crm").GetString());
        var stored = Assert.Single(await factory.MembershipsOfAsync(world.RequesterId));
        Assert.Equal("accountant", stored.Role);
    }

    [Fact]
    public async Task Save_WithAnIdempotencyKey_ReplaysTheResponse()
    {
        var world = await factory.SeedAdminWorldAsync("adm-idem");
        using var admin = await AdminAsync();
        var path = $"{AdminTestSupport.Base}/users/{world.RequesterId}/tenants/{world.OtherTenantId}";
        var key = Guid.NewGuid().ToString("N");

        using var first = await admin.SendIdempotentAsync(HttpMethod.Put, path, new { role = "secretary" }, key);
        using var replay = await admin.SendIdempotentAsync(HttpMethod.Put, path, new { role = "secretary" }, key);

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal("true", replay.Headers.GetValues("Idempotent-Replayed").Single());
        _ = Assert.Single(await factory.MembershipsOfAsync(world.RequesterId));
    }

    [Fact]
    public async Task Save_WithInvalidInput_ReturnsEveryError()
    {
        var world = await factory.SeedAdminWorldAsync("adm-422");
        using var admin = await AdminAsync();
        var path = $"{AdminTestSupport.Base}/users/{world.RequesterId}/tenants/{world.TenantId}";

        using var badRole = await admin.PutAsJsonAsync(path, new { role = "god" });
        using var customRole = await admin.PutAsJsonAsync(path, new { custom_role_id = Guid.NewGuid() });
        using var notUuid = await admin.PutAsJsonAsync(path, new { custom_role_id = "nope" });
        using var badModules = await admin.PutAsJsonAsync(path, new { modules = new { ghost = "read", crm = "superuser" } });
        using var notAnObject = await admin.PutAsJsonAsync(path, new { modules = "all" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, badRole.StatusCode);
        Assert.True((await badRole.ReadJsonAsync()).HasError("role"));
        Assert.True((await customRole.ReadJsonAsync()).HasError("custom_role_id"));
        Assert.True((await notUuid.ReadJsonAsync()).HasError("custom_role_id"));
        var modules = await badModules.ReadJsonAsync();
        Assert.True(modules.HasError("modules.ghost"));
        Assert.True(modules.HasError("modules.crm"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, notAnObject.StatusCode);
        Assert.Empty(await factory.MembershipsOfAsync(world.RequesterId));
    }

    [Fact]
    public async Task Save_AndRemove_OfUnknownRecordsAreNotFound()
    {
        var world = await factory.SeedAdminWorldAsync("adm-404");
        using var admin = await AdminAsync();

        using var unknownUser = await admin.PutAsJsonAsync($"{AdminTestSupport.Base}/users/{Guid.NewGuid()}/tenants/{world.TenantId}", new { });
        using var unknownTenant = await admin.PutAsJsonAsync($"{AdminTestSupport.Base}/users/{world.MemberId}/tenants/{Guid.NewGuid()}", new { });
        using var removeUser = await admin.DeleteAtAsync($"{AdminTestSupport.Base}/users/{Guid.NewGuid()}/tenants/{world.TenantId}");
        using var removeTenant = await admin.DeleteAtAsync($"{AdminTestSupport.Base}/users/{world.MemberId}/tenants/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, unknownUser.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknownTenant.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, removeUser.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, removeTenant.StatusCode);
    }

    [Fact]
    public async Task TheLastOwner_CanNeitherBeDemotedNorRemoved()
    {
        var world = await factory.SeedAdminWorldAsync("adm-owner");
        using var admin = await AdminAsync();
        var path = $"{AdminTestSupport.Base}/users/{world.OwnerId}/tenants/{world.TenantId}";

        using var demote = await admin.PutAsJsonAsync(path, new { role = "member" });
        using var remove = await admin.DeleteAtAsync(path);
        using var promote = await admin.PutAsJsonAsync($"{AdminTestSupport.Base}/users/{world.MemberId}/tenants/{world.TenantId}", new { role = "owner" });
        using var demoteNow = await admin.PutAsJsonAsync(path, new { role = "admin" });

        Assert.Equal(HttpStatusCode.Conflict, demote.StatusCode);
        Assert.Equal("last_owner", (await demote.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.Conflict, remove.StatusCode);
        Assert.Equal(HttpStatusCode.OK, promote.StatusCode);
        Assert.Equal(HttpStatusCode.OK, demoteNow.StatusCode);
    }

    [Fact]
    public async Task Remove_DeletesTheMembership()
    {
        var world = await factory.SeedAdminWorldAsync("adm-remove");
        using var admin = await AdminAsync();
        var path = $"{AdminTestSupport.Base}/users/{world.MemberId}/tenants/{world.TenantId}";

        using var removed = await admin.DeleteAtAsync(path);
        using var again = await admin.DeleteAtAsync(path);

        Assert.Equal(HttpStatusCode.OK, removed.StatusCode);
        Assert.Empty((await removed.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(HttpStatusCode.OK, again.StatusCode);
        Assert.Empty(await factory.MembershipsOfAsync(world.MemberId));
    }

    private async Task<HttpClient> AdminAsync() => await factory.CreateBearerClientAsync(ApiFactory.AdminEmail);
}
