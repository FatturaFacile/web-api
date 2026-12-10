// <copyright file="AdminTenantPlansTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class AdminTenantPlansTests(IamAccessFactory factory) : IClassFixture<IamAccessFactory>
{
    [Fact]
    public async Task Update_ChangesThePlanAndTheLimitsAndDescribesTheUsage()
    {
        var world = await factory.SeedAdminWorldAsync("plan-ok");
        using var admin = await factory.CreateBearerClientAsync(ApiFactory.AdminEmail);
        var path = $"{AdminTestSupport.Base}/tenants/{world.TenantId}/plan";

        using var response = await admin.PutAsJsonAsync(path, new { plan_code = "standard", max_custom_roles = 5 });
        var body = await response.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var data = body.GetProperty("data");
        Assert.Equal("standard", data.GetProperty("plan_code").GetString());
        Assert.Equal(10, data.GetProperty("max_users").GetInt32());
        Assert.Equal(5, data.GetProperty("max_custom_roles").GetInt32());
        Assert.Equal(2, data.GetProperty("active_users").GetInt32());
        Assert.Equal(0, data.GetProperty("pending_invitations").GetInt32());
        Assert.Equal(0, data.GetProperty("custom_roles").GetInt32());
        Assert.Equal(4, data.GetProperty("plans").GetArrayLength());
        var tenant = await factory.ReadTenantAsync(world.TenantId);
        Assert.Equal("standard", tenant.PlanCode);
        Assert.Equal(5, tenant.MaxCustomRoles);
        Assert.Null(tenant.MaxUsers);
    }

    [Fact]
    public async Task Update_CanOverrideAndClearTheUserLimit()
    {
        var world = await factory.SeedAdminWorldAsync("plan-limit");
        using var admin = await factory.CreateBearerClientAsync(ApiFactory.AdminEmail);
        var path = $"{AdminTestSupport.Base}/tenants/{world.TenantId}/plan";

        using var set = await admin.PutAsJsonAsync(path, new { max_users = 3 });
        using var cleared = await admin.PutAsJsonAsync(path, new { max_users = (int?)null });

        Assert.Equal(3, (await set.ReadJsonAsync()).GetProperty("data").GetProperty("max_users").GetInt32());
        Assert.Equal(System.Text.Json.JsonValueKind.Null, (await cleared.ReadJsonAsync()).GetProperty("data").GetProperty("max_users").ValueKind);
    }

    [Fact]
    public async Task Update_WithAnIdempotencyKey_ReplaysTheResponse()
    {
        var world = await factory.SeedAdminWorldAsync("plan-idem");
        using var admin = await factory.CreateBearerClientAsync(ApiFactory.AdminEmail);
        var path = $"{AdminTestSupport.Base}/tenants/{world.TenantId}/plan";
        var key = Guid.NewGuid().ToString("N");

        using var first = await admin.SendIdempotentAsync(HttpMethod.Put, path, new { plan_code = "starter" }, key);
        using var replay = await admin.SendIdempotentAsync(HttpMethod.Put, path, new { plan_code = "starter" }, key);

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal("true", replay.Headers.GetValues("Idempotent-Replayed").Single());
    }

    [Theory]
    [InlineData("plan_code", "gold", "plan_code")]
    [InlineData("max_users", 0, "max_users")]
    [InlineData("max_users", 1_000_001, "max_users")]
    [InlineData("max_users", "many", "max_users")]
    [InlineData("max_custom_roles", -1, "max_custom_roles")]
    [InlineData("max_custom_roles", 100_001, "max_custom_roles")]
    public async Task Update_WithInvalidInput_ReturnsTheFieldError(string field, object value, string key)
    {
        var world = await factory.SeedAdminWorldAsync("plan-422");
        using var admin = await factory.CreateBearerClientAsync(ApiFactory.AdminEmail);

        using var response = await admin.PutAsJsonAsync($"{AdminTestSupport.Base}/tenants/{world.TenantId}/plan", new Dictionary<string, object> { [field] = value });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.True((await response.ReadJsonAsync()).HasError(key));
    }

    [Fact]
    public async Task Update_OfAnUnknownTenantIsNotFound()
    {
        using var admin = await factory.CreateBearerClientAsync(ApiFactory.AdminEmail);

        using var response = await admin.PutAsJsonAsync($"{AdminTestSupport.Base}/tenants/{Guid.NewGuid()}/plan", new { plan_code = "starter" });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task Update_RequiresAPlatformAdministrator()
    {
        var world = await factory.SeedAdminWorldAsync("plan-auth");
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var path = $"{AdminTestSupport.Base}/tenants/{world.TenantId}/plan";

        using var unauthenticated = await anonymous.PutAsJsonAsync(path, new { plan_code = "starter" });
        using var forbidden = await owner.PutAsJsonAsync(path, new { plan_code = "starter" });

        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
        Assert.Equal("enterprise", (await factory.ReadTenantAsync(world.TenantId)).PlanCode);
    }
}
