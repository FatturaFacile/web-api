// <copyright file="AuthenticationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class AuthenticationTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Bearer_LoginProfileAndRefresh()
    {
        using var client = factory.CreateHttpsClient(handleCookies: false);
        var tokens = await client.LoginBearerAsync(ApiFactory.AdminEmail);
        await client.AuthorizeAsync(ApiFactory.AdminEmail);

        using var profile = await client.GetAsync(new Uri("/api/v1/auth/profile", UriKind.Relative));
        var body = await profile.ReadJsonAsync();
        using var refreshed = await client.PostAsJsonAsync("/api/v1/auth/refresh", new { refreshToken = tokens.GetProperty("refreshToken").GetString() });

        Assert.Equal("Bearer", tokens.GetProperty("tokenType").GetString());
        Assert.Equal(HttpStatusCode.OK, profile.StatusCode);
        Assert.Equal(ApiFactory.AdminEmail, body.GetProperty("data").GetProperty("email").GetString());
        Assert.True(body.GetProperty("data").GetProperty("is_platform_admin").GetBoolean());
        Assert.Equal("owner", body.GetProperty("data").GetProperty("active_tenant").GetProperty("role").GetString());
        Assert.Equal(HttpStatusCode.OK, refreshed.StatusCode);
    }

    [Fact]
    public async Task Bearer_WrongPassword_IsUnauthorized()
    {
        using var client = factory.CreateHttpsClient(handleCookies: false);

        using var response = await client.PostAsJsonAsync("/api/v1/auth/login", new { email = ApiFactory.AdminEmail, password = "wrong" });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task InactiveUsers_CannotSignIn()
    {
        await factory.InGlobalScopeAsync(ctx => TestData.AddUserAsync(ctx, "inactive@api.test", isActive: false));
        using var client = factory.CreateHttpsClient(handleCookies: false);

        using var response = await client.PostAsJsonAsync("/api/v1/auth/login", new { email = "inactive@api.test", password = TestData.Password });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task AnonymousRequests_ToProtectedEndpoints_AreUnauthenticatedProblems()
    {
        using var client = factory.CreateHttpsClient(handleCookies: false);

        using var response = await client.GetAsync(new Uri("/api/v1/auth/profile", UriKind.Relative));
        var problem = await response.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
        Assert.Equal("unauthenticated", problem.GetProperty("code").GetString());
    }

    [Fact]
    public async Task Registration_IsDisabledByDefault()
    {
        using var client = factory.CreateHttpsClient(handleCookies: false);

        using var response = await client.PostAsJsonAsync("/api/v1/auth/register", new { email = "new@api.test", password = TestData.Password });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task CookieLogin_WithoutCsrfToken_IsRejectedWith419()
    {
        using var client = factory.CreateHttpsClient();

        using var response = await client.PostAsJsonAsync("/api/v1/auth/login?useCookies=true", new { email = ApiFactory.AdminEmail, password = TestData.Password });
        var problem = await response.ReadJsonAsync();

        Assert.Equal(419, (int)response.StatusCode);
        Assert.Equal("csrf_token_mismatch", problem.GetProperty("code").GetString());
    }

    [Fact]
    public async Task CookieSession_ProtectsUnsafeRequestsAndEndsOnLogout()
    {
        using var client = factory.CreateHttpsClient();
        var token = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);

        using var profile = await client.GetAsync(new Uri("/api/v1/auth/profile", UriKind.Relative));
        using var withoutToken = await client.PostAsync(new Uri("/api/v1/auth/logout", UriKind.Relative), content: null);
        using var logoutRequest = new HttpRequestMessage(HttpMethod.Post, "/api/v1/auth/logout");
        logoutRequest.Headers.Add(ApiClientExtensions.XsrfHeader, token);
        using var logout = await client.SendAsync(logoutRequest);
        using var afterLogout = await client.GetAsync(new Uri("/api/v1/auth/profile", UriKind.Relative));

        Assert.Equal(HttpStatusCode.OK, profile.StatusCode);
        Assert.Equal(419, (int)withoutToken.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, logout.StatusCode);
        Assert.Contains(logout.Headers.GetValues("Set-Cookie"), c => c.StartsWith("XSRF-TOKEN=;", StringComparison.Ordinal));
        Assert.Equal(HttpStatusCode.Unauthorized, afterLogout.StatusCode);
    }

    [Fact]
    public async Task SwitchTenant_ActivatesAMembershipAndRejectsForeignTenants()
    {
        var foreign = await factory.InGlobalScopeAsync(async ctx => (await TestData.AddTenantAsync(ctx, "Foreign")).Id);
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(ApiFactory.AdminEmail);
        using var profile = await client.GetAsync(new Uri("/api/v1/auth/profile", UriKind.Relative));
        var own = (await profile.ReadJsonAsync()).GetProperty("data").GetProperty("active_tenant").GetProperty("id").GetString();

        using var switched = await client.PostAsJsonAsync("/api/v1/auth/switch-tenant", new { tenant_id = own });
        using var refused = await client.PostAsJsonAsync("/api/v1/auth/switch-tenant", new { tenant_id = foreign });
        using var cleared = await client.PostAsJsonAsync("/api/v1/auth/switch-tenant", new { tenant_id = (Guid?)null });
        using var unknown = await client.PostAsJsonAsync("/api/v1/auth/switch-tenant", new { tenant_id = Guid.CreateVersion7() });

        Assert.Equal(HttpStatusCode.OK, switched.StatusCode);
        Assert.Equal(own, (await switched.ReadJsonAsync()).GetProperty("data").GetProperty("tenant_id").GetString());
        Assert.Equal(HttpStatusCode.Forbidden, refused.StatusCode);
        Assert.Equal("tenant_access_denied", (await refused.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.OK, cleared.StatusCode);
        Assert.Equal(System.Text.Json.JsonValueKind.Null, (await cleared.ReadJsonAsync()).GetProperty("data").ValueKind);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
    }
}
