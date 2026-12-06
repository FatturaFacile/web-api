// <copyright file="SsoLoginFlowTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Web;
using FatturaFacile.Application.Iam.Sso;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class SsoLoginFlowTests(SsoFactory factory) : IClassFixture<SsoFactory>
{
    private const string Settings = "/api/v1/settings/security/sso";
    private const string Auth = "/api/v1/auth/sso";

    [Fact]
    public async Task Discover_FindsTheProviderOfADomain_AndAnswersNullForOthers()
    {
        var world = await factory.SeedIamWorldAsync("sso-discover");
        var domain = $"d{Guid.NewGuid():N}.example.test";
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await owner.PutAsJsonAsync(Settings, SsoSamples.OidcBody(domain));
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var known = await anonymous.PostAsJsonAsync(Auth + "/discover", new { email = "someone@" + domain });
        using var unknown = await anonymous.PostAsJsonAsync(Auth + "/discover", new { domain = "nobody.example.test" });
        var option = (await known.ReadJsonAsync()).GetProperty("data").GetProperty("sso");

        Assert.Equal(HttpStatusCode.OK, known.StatusCode);
        Assert.Equal(world.TenantId.ToString(), option.GetProperty("tenant_id").GetString());
        Assert.Equal("oidc", option.GetProperty("protocol").GetString());
        Assert.Equal(JsonValueKind.Null, (await unknown.ReadJsonAsync()).GetProperty("data").GetProperty("sso").ValueKind);
    }

    [Fact]
    public async Task Discover_WithoutEmailAndDomain_OrWithABadDomain_Is422()
    {
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var empty = await anonymous.PostAsJsonAsync(Auth + "/discover", new { });
        using var bad = await anonymous.PostAsJsonAsync(Auth + "/discover", new { domain = "not a domain" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, bad.StatusCode);
    }

    [Fact]
    public async Task Start_IsRefusedWhenTheTenantHasNoUsableProvider()
    {
        var world = await factory.SeedIamWorldAsync("sso-start-422");
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var missingTenant = await anonymous.PostAsJsonAsync(Auth + "/start", new { });
        using var noProvider = await anonymous.PostAsJsonAsync(Auth + "/start", new { tenant_id = world.TenantId });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, missingTenant.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noProvider.StatusCode);
        Assert.Equal("sso_not_available", (await noProvider.ReadJsonAsync()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task Callback_SignsAnExistingMemberIn_SynchronizesTheRole_AndConsumesTheState()
    {
        var world = await factory.SeedIamWorldAsync("sso-login");
        await ConfigureAsync(world, SsoSamples.OidcBody("api.test", sync: true));
        factory.Tokens.Identity = new SsoIdentity(world.MemberEmail, "Member", ["finance"]);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var state = await StartAsync(anonymous, world.TenantId);

        using var callback = await anonymous.PostAsJsonAsync(Auth + "/callback", new { code = "abc", state });
        var tokens = await callback.ReadJsonAsync();
        using var replay = await anonymous.PostAsJsonAsync(Auth + "/callback", new { code = "abc", state });
        using var profile = new HttpRequestMessage(HttpMethod.Get, "/api/v1/auth/profile");
        profile.Headers.Authorization = new AuthenticationHeaderValue("Bearer", tokens.GetProperty("accessToken").GetString());
        using var me = await anonymous.SendAsync(profile);
        var data = (await me.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, callback.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, replay.StatusCode);
        Assert.Equal(world.MemberEmail, data.GetProperty("email").GetString());
        Assert.Equal("accountant", data.GetProperty("active_tenant").GetProperty("role").GetString());
        Assert.NotNull(factory.Tokens.LastRequest?.CodeVerifier);
        Assert.Equal("abc", factory.Tokens.LastRequest?.Code);
    }

    [Fact]
    public async Task Callback_WithAnUnknownState_Is422()
    {
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);

        using var unknown = await anonymous.PostAsJsonAsync(Auth + "/callback", new { code = "abc", state = "nope" });
        using var missing = await anonymous.PostAsJsonAsync(Auth + "/callback", new { });
        using var provider = await anonymous.GetAtAsync(Auth + "/oidc/callback?code=abc&state=nope");
        using var otherProvider = await anonymous.GetAtAsync(Auth + "/github/callback?code=abc&state=nope");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, provider.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, otherProvider.StatusCode);
    }

    [Fact]
    public async Task Callback_RefusesADomainThatIsNotAllowed()
    {
        var world = await factory.SeedIamWorldAsync("sso-domain");
        await ConfigureAsync(world, SsoSamples.OidcBody("api.test"));
        factory.Tokens.Identity = new SsoIdentity("intruder@other.example", null, []);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var state = await StartAsync(anonymous, world.TenantId);

        using var callback = await anonymous.PostAsJsonAsync(Auth + "/callback", new { code = "abc", state });

        Assert.Equal(HttpStatusCode.BadRequest, callback.StatusCode);
        Assert.Equal("sso_email_domain_not_allowed", (await callback.ReadJsonAsync()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task Callback_RefusesAnUnknownUserUnlessProvisioningIsEnabled()
    {
        var world = await factory.SeedIamWorldAsync("sso-jit");
        await ConfigureAsync(world, SsoSamples.OidcBody("api.test"));
        var email = $"new-{Guid.NewGuid():N}@api.test";
        factory.Tokens.Identity = new SsoIdentity(email, "New Hire", []);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        var refusedState = await StartAsync(anonymous, world.TenantId);
        using var refused = await anonymous.PostAsJsonAsync(Auth + "/callback", new { code = "abc", state = refusedState });
        await ConfigureAsync(world, SsoSamples.OidcBody("api.test", jit: true));
        var state = await StartAsync(anonymous, world.TenantId);

        using var provisioned = await anonymous.PostAsJsonAsync(Auth + "/callback", new { code = "abc", state });

        Assert.Equal(HttpStatusCode.Forbidden, refused.StatusCode);
        Assert.Equal(HttpStatusCode.OK, provisioned.StatusCode);
    }

    private static async Task<string> StartAsync(HttpClient client, Guid tenantId)
    {
        using var start = await client.PostAsJsonAsync(Auth + "/start", new { tenant_id = tenantId });
        Assert.Equal(HttpStatusCode.OK, start.StatusCode);
        var url = (await start.ReadJsonAsync()).GetProperty("data").GetProperty("authorization_url").GetString()!;
        var query = HttpUtility.ParseQueryString(new Uri(url).Query);
        Assert.Equal("S256", query["code_challenge_method"]);
        Assert.Equal("code", query["response_type"]);
        Assert.False(string.IsNullOrEmpty(query["nonce"]));
        return query["state"]!;
    }

    private async Task ConfigureAsync(IamWorld world, object body)
    {
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var response = await owner.PutAsJsonAsync(Settings, body);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
    }
}
