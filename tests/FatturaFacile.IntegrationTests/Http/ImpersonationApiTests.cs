// <copyright file="ImpersonationApiTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Net.Http.Headers;
using FatturaFacile.Api.Security;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>Owner impersonation over HTTP.</summary>
/// <param name="factory">The application factory.</param>
public sealed class ImpersonationApiTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Profile = "/api/v1/profile/permissions";
    private const string Leave = "/api/v1/auth/logout?impersonation_only=true";

    /// <summary>The token acts as the member, stays in the company, cannot touch sign-in routes and dies when ended.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Impersonation_IsLimitedAndEnds()
    {
        var world = await factory.SeedCatalogWorldAsync("Imp");
        var (memberId, memberEmail) = await factory.AddMemberAsync(world.Tenant, "imp-member", TenantRoles.Member);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var member = await factory.CreateBearerClientAsync(memberEmail);

        using var started = await owner.PostJsonAsync(Path(memberId), new { consent_reference = "TICKET-1", ttl_minutes = 5 });
        var grant = await started.DataAsync(HttpStatusCode.Created);
        using var impersonated = factory.CreateHttpsClient(handleCookies: false);
        impersonated.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", grant.GetProperty("token").GetString());
        using var profile = await impersonated.GetAtAsync(Profile);
        using var elsewhere = new HttpRequestMessage(HttpMethod.Get, Profile);
        elsewhere.Headers.Add("X-Tenant-Id", world.Foreign.ToString());
        using var otherCompany = await impersonated.SendAsync(elsewhere);
        using var passkey = await impersonated.PostJsonAsync("/api/v1/auth/passkeys/options", new { });
        using var ownPreference = await impersonated.PutJsonAsync("/api/v1/profile/locale", new { locale = "en" });
        using var stillSignedIn = await member.GetAtAsync(Profile);
        using var ended = await owner.DeleteAtAsync(Path(memberId));
        using var after = await impersonated.GetAtAsync(Profile);
        using var again = await owner.DeleteAtAsync(Path(memberId));

        var state = (await profile.DataAsync()).GetProperty("impersonation");
        Assert.True(state.GetProperty("active").GetBoolean());
        Assert.Equal(world.Owner.ToString(), state.GetProperty("actor_id").GetString());
        Assert.Equal(HttpStatusCode.Forbidden, otherCompany.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, passkey.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, ownPreference.StatusCode);
        Assert.Equal(HttpStatusCode.OK, stillSignedIn.StatusCode);
        Assert.Equal(1, (await ended.DataAsync()).GetInt32());
        Assert.Equal(HttpStatusCode.Unauthorized, after.StatusCode);
        Assert.Equal(0, (await again.DataAsync()).GetInt32());
    }

    /// <summary>In the browser the owner becomes the member, cannot be locked in, and is back after leaving.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task CookieImpersonation_SwitchesTheBrowserAndGivesTheOwnerBack()
    {
        var world = await factory.SeedCatalogWorldAsync("ImpCookie");
        var (memberId, _) = await factory.AddMemberAsync(world.Tenant, "impcookie-member", TenantRoles.Member);
        using var browser = factory.CreateHttpsClient();
        browser.DefaultRequestHeaders.Add("X-Tenant-Id", world.Tenant.ToString());
        var ownerToken = await browser.LoginWithCookieAsync(world.OwnerEmail);

        using var started = await SendAsync(browser, Path(memberId) + "?useCookies=true", ownerToken, new { consent_reference = "TICKET-3" });
        var grant = await started.DataAsync(HttpStatusCode.Created);
        using var asMember = await browser.GetAtAsync(Profile);
        using var withoutToken = await browser.PostJsonAsync(Leave, new { });
        var memberToken = await browser.FetchXsrfTokenAsync();
        using var left = await SendAsync(browser, Leave, memberToken, new { });
        using var asOwner = await browser.GetAtAsync(Profile);
        var backToken = await browser.FetchXsrfTokenAsync();
        using var nothingToLeave = await SendAsync(browser, Leave, backToken, new { });
        using var stillOwner = await browser.GetAtAsync(Profile);

        Assert.True(!grant.TryGetProperty("token", out var token) || token.ValueKind == System.Text.Json.JsonValueKind.Null);
        Assert.Contains(started.Headers.GetValues("Set-Cookie"), c => c.StartsWith(AuthSettings.ImpersonationCookieName + "=", StringComparison.Ordinal) && c.Contains("httponly", StringComparison.OrdinalIgnoreCase));
        Assert.Equal(world.Owner.ToString(), (await asMember.DataAsync()).GetProperty("impersonation").GetProperty("actor_id").GetString());
        Assert.Equal(419, (int)withoutToken.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, left.StatusCode);
        Assert.False((await asOwner.DataAsync()).GetProperty("impersonation") is { ValueKind: System.Text.Json.JsonValueKind.Object } state && state.GetProperty("active").GetBoolean());
        Assert.Equal(HttpStatusCode.NoContent, nothingToLeave.StatusCode);
        Assert.Equal(HttpStatusCode.OK, stillOwner.StatusCode);
    }

    /// <summary>Only an owner starts it, never on oneself, another owner or a stranger, and only with a consent.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Start_IsRefused()
    {
        var world = await factory.SeedCatalogWorldAsync("ImpNo");
        var (adminId, adminEmail) = await factory.AddMemberAsync(world.Tenant, "impno-admin", TenantRoles.Admin);
        var (ownerId, _) = await factory.AddMemberAsync(world.Tenant, "impno-owner", TenantRoles.Owner);
        var (strangerId, _) = await factory.AddMemberAsync(world.Foreign, "impno-foreign", TenantRoles.Member);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var admin = await factory.CreateBearerClientAsync(adminEmail);
        using var anonymous = factory.CreateClient();
        var body = new { consent_reference = "TICKET-2" };

        using var unauthenticated = await anonymous.PostJsonAsync(Path(adminId), body);
        using var byAdmin = await admin.PostJsonAsync(Path(world.Owner), body);
        using var self = await owner.PostJsonAsync(Path(world.Owner), body);
        using var otherOwner = await owner.PostJsonAsync(Path(ownerId), body);
        using var stranger = await owner.PostJsonAsync(Path(strangerId), body);
        using var noConsent = await owner.PostJsonAsync(Path(adminId), new { });
        using var tooLong = await owner.PostJsonAsync(Path(adminId), new { consent_reference = "T", ttl_minutes = 31 });

        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, byAdmin.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, self.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, otherOwner.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, stranger.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noConsent.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, tooLong.StatusCode);
    }

    private static async Task<HttpResponseMessage> SendAsync(HttpClient client, string path, string xsrf, object body)
    {
        using var request = new HttpRequestMessage(HttpMethod.Post, path) { Content = JsonContent.Create(body) };
        request.Headers.Add(ApiClientExtensions.XsrfHeader, xsrf);
        return await client.SendAsync(request);
    }

    private static string Path(Guid user) => $"/api/v1/settings/users/{user}/impersonate";
}
