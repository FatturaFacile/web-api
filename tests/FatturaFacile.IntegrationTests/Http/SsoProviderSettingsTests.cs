// <copyright file="SsoProviderSettingsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class SsoProviderSettingsTests(SsoFactory factory) : IClassFixture<SsoFactory>
{
    private const string Path = "/api/v1/settings/security/sso";

    [Fact]
    public async Task Anonymous_IsUnauthorized()
    {
        using var client = factory.CreateHttpsClient(handleCookies: false);

        using var response = await client.GetAtAsync(Path);

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task MemberAndAccountant_AreForbidden()
    {
        var world = await factory.SeedIamWorldAsync("sso-403");
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var asMember = await member.GetAtAsync(Path);
        using var write = await reader.PutAsJsonAsync(Path, SsoSamples.OidcBody("x.example.test"));

        Assert.Equal(HttpStatusCode.Forbidden, asMember.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, write.StatusCode);
    }

    [Fact]
    public async Task Owner_ConfiguresTheProvider_WithoutEverSeeingTheSecretAgain()
    {
        var world = await factory.SeedIamWorldAsync("sso-put");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var before = await client.GetAtAsync(Path);
        using var put = await client.PutAsJsonAsync(Path, SsoSamples.OidcBody("put.example.test"));
        var raw = await put.Content.ReadAsStringAsync();
        var data = await client.GetDataAsync(Path);

        Assert.Equal(JsonValueKind.Null, (await before.ReadJsonAsync()).GetProperty("data").ValueKind);
        Assert.Equal(HttpStatusCode.OK, put.StatusCode);
        Assert.DoesNotContain("s3cret-value", raw, StringComparison.Ordinal);
        Assert.True(data.GetProperty("has_client_secret").GetBoolean());
        Assert.True(data.GetProperty("ready").GetBoolean());
        Assert.True(data.GetProperty("enabled").GetBoolean());
        Assert.Equal(SsoSamples.Issuer + "/authorize", data.GetProperty("authorization_endpoint").GetString());
        Assert.Equal("accountant", data.GetProperty("role_mapping").GetProperty("finance").GetString());
        Assert.Equal("put.example.test", data.GetProperty("allowed_email_domains")[0].GetString());
    }

    [Fact]
    public async Task Put_WithInvalidValues_ReturnsEveryError()
    {
        var world = await factory.SeedIamWorldAsync("sso-422");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.PutAsJsonAsync(
            Path,
            new
            {
                name = string.Empty,
                issuer = "http://insecure.example.test",
                redirect_uri = "not-a-url",
                allowed_email_domains = new[] { "bad domain" },
                token_endpoint_auth_method = "private_key_jwt",
                scopes = "email",
                default_role = "owner",
                role_mapping = new Dictionary<string, string> { ["g"] = "owner" },
            });
        var body = await response.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        foreach (var key in new[] { "name", "issuer", "redirect_uri", "client_id", "allowed_email_domains", "token_endpoint_auth_method", "scopes", "default_role", "role_mapping" })
        {
            Assert.True(body.HasError(key), key);
        }
    }

    [Fact]
    public async Task Put_ReportsAnIssuerThatCannotBeDiscovered()
    {
        var world = await factory.SeedIamWorldAsync("sso-down");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var body = new
        {
            name = "Down",
            issuer = "https://down.example.test",
            use_discovery = true,
            redirect_uri = "https://app.example.test/cb",
            client_id = "c",
            allowed_email_domains = new[] { "down.example.test" },
        };

        using var response = await client.PutAsJsonAsync(Path, body);

        Assert.Equal(HttpStatusCode.BadGateway, response.StatusCode);
    }

    [Fact]
    public async Task Put_ReplaysTheStoredResponseForTheSameIdempotencyKey()
    {
        var world = await factory.SeedIamWorldAsync("sso-idem");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var key = Guid.NewGuid().ToString("N");

        using var first = await PutWithKeyAsync(client, key);
        using var second = await PutWithKeyAsync(client, key);

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
        Assert.True(second.Headers.Contains("Idempotent-Replayed"));
    }

    [Fact]
    public async Task Provider_IsIsolatedPerTenant()
    {
        var world = await factory.SeedIamWorldAsync("sso-iso");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var stranger = await factory.CreateBearerClientAsync(world.StrangerEmail);

        using var put = await owner.PutAsJsonAsync(Path, SsoSamples.OidcBody("iso.example.test"));
        using var foreign = await stranger.GetAtAsync(Path);
        using var foreignDiscovery = await stranger.PostAsJsonAsync(Path + "/discovery", new { });

        Assert.Equal(HttpStatusCode.OK, put.StatusCode);
        Assert.Equal(JsonValueKind.Null, (await foreign.ReadJsonAsync()).GetProperty("data").ValueKind);
        Assert.Equal(HttpStatusCode.NotFound, foreignDiscovery.StatusCode);
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419()
    {
        var world = await factory.SeedIamWorldAsync("sso-419");
        using var client = factory.CreateHttpsClient();
        _ = await client.LoginWithCookieAsync(world.OwnerEmail);

        using var response = await client.PutAsJsonAsync(Path, SsoSamples.OidcBody("csrf.example.test"));

        Assert.Equal(419, (int)response.StatusCode);
    }

    [Fact]
    public async Task Discovery_RefreshesTheEndpoints()
    {
        var world = await factory.SeedIamWorldAsync("sso-disc");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var missing = await client.PostAsJsonAsync(Path + "/discovery", new { });
        _ = await client.PutAsJsonAsync(Path, SsoSamples.OidcBody("disc.example.test", discovery: false));

        using var refreshed = await client.PostAsJsonAsync(Path + "/discovery", new { });
        var data = (await refreshed.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.OK, refreshed.StatusCode);
        Assert.Equal(SsoSamples.Issuer + "/token", data.GetProperty("token_endpoint").GetString());
        Assert.NotEqual(JsonValueKind.Null, data.GetProperty("discovered_at").ValueKind);
    }

    [Fact]
    public async Task Delete_RemovesTheProvider_AndIsRefusedWhileSingleSignOnIsEnforced()
    {
        var world = await factory.SeedIamWorldAsync("sso-del");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await client.PutAsJsonAsync(Path, SsoSamples.OidcBody("del.example.test"));
        using var enforce = await client.PutAsJsonAsync(IamTestSupport.Policy, new { sso_only = true });

        using var refusedDelete = await client.DeleteAtAsync(Path);
        using var refusedDisable = await client.PutAsJsonAsync(Path, SsoSamples.OidcBody("del.example.test", enabled: false));
        using var relax = await client.PutAsJsonAsync(IamTestSupport.Policy, new { sso_only = false });
        using var deleted = await client.DeleteAtAsync(Path);
        using var again = await client.DeleteAtAsync(Path);
        using var after = await client.GetAtAsync(Path);

        Assert.Equal(HttpStatusCode.OK, enforce.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, refusedDelete.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, refusedDisable.StatusCode);
        Assert.Equal(HttpStatusCode.OK, relax.StatusCode);
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.OK, again.StatusCode);
        Assert.Equal(JsonValueKind.Null, (await after.ReadJsonAsync()).GetProperty("data").ValueKind);
    }

    private static Task<HttpResponseMessage> PutWithKeyAsync(HttpClient client, string key)
    {
        var request = new HttpRequestMessage(HttpMethod.Put, Path) { Content = JsonContent.Create(SsoSamples.OidcBody("idem.example.test")) };
        request.Headers.Add("Idempotency-Key", key);
        return client.SendAsync(request);
    }
}
