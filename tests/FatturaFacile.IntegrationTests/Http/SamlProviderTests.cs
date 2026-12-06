// <copyright file="SamlProviderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using System.Web;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class SamlProviderTests(SsoFactory factory) : IClassFixture<SsoFactory>
{
    private const string Settings = "/api/v1/settings/security/saml";
    private const string Auth = "/api/v1/auth/saml";

    [Fact]
    public async Task Settings_RequireAnAdministrator()
    {
        var world = await factory.SeedIamWorldAsync("saml-403");
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var unauthenticated = await anonymous.GetAtAsync(Settings);
        using var forbidden = await member.PutAsJsonAsync(Settings, SsoSamples.SamlBody("x.example.test"));

        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
    }

    [Fact]
    public async Task Owner_ConfiguresTheProviderFromMetadata_AndReadsItBackIsolatedPerTenant()
    {
        var world = await factory.SeedIamWorldAsync("saml-put");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var stranger = await factory.CreateBearerClientAsync(world.StrangerEmail);

        using var before = await owner.GetAtAsync(Settings);
        using var put = await owner.PutAsJsonAsync(Settings, SsoSamples.SamlBody("put.example.test"));
        var data = await owner.GetDataAsync(Settings);
        using var foreign = await stranger.GetAtAsync(Settings);

        Assert.Equal(JsonValueKind.Null, (await before.ReadJsonAsync()).GetProperty("data").ValueKind);
        Assert.Equal(HttpStatusCode.OK, put.StatusCode);
        Assert.Equal("https://saml.idp.test/entity", data.GetProperty("idp_entity_id").GetString());
        Assert.Equal("https://saml.idp.test/sso", data.GetProperty("idp_sso_url").GetString());
        Assert.Equal("https://saml.idp.test/slo", data.GetProperty("idp_slo_url").GetString());
        Assert.Equal(1, data.GetProperty("idp_certificates_count").GetInt32());
        Assert.True(data.GetProperty("ready").GetBoolean());
        Assert.False(data.GetProperty("has_sp_signing_key").GetBoolean());
        Assert.EndsWith($"/api/v1/auth/saml/{world.TenantId}/acs", data.GetProperty("sp").GetProperty("acs_url").GetString(), StringComparison.Ordinal);
        Assert.Equal(JsonValueKind.Null, (await foreign.ReadJsonAsync()).GetProperty("data").ValueKind);
    }

    [Fact]
    public async Task Put_ValidatesTheBodyAndTheMetadata()
    {
        var world = await factory.SeedIamWorldAsync("saml-422");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var invalid = await owner.PutAsJsonAsync(Settings, new { name = string.Empty, idp_sso_url = "http://insecure.test", allowed_email_domains = Array.Empty<string>(), default_role = "owner" });
        using var garbage = await owner.PutAsJsonAsync(Settings, new { name = "Bad", idp_metadata_xml = "<not-metadata/>", allowed_email_domains = new[] { "bad.example.test" } });
        using var incomplete = await owner.PutAsJsonAsync(Settings, new { name = "Incomplete", allowed_email_domains = new[] { "bad.example.test" } });
        var body = await invalid.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        foreach (var key in new[] { "name", "idp_sso_url", "allowed_email_domains", "default_role" })
        {
            Assert.True(body.HasError(key), key);
        }

        Assert.Equal(HttpStatusCode.UnprocessableEntity, garbage.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, incomplete.StatusCode);
    }

    [Fact]
    public async Task MetadataRefresh_DownloadsTheDocument_AndSavingAnUnreachableUrlIsABadGateway()
    {
        var world = await factory.SeedIamWorldAsync("saml-refresh");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var missing = await owner.PostAsJsonAsync(Settings + "/metadata", new { });
        _ = await owner.PutAsJsonAsync(Settings, new { name = "Url", idp_metadata_url = "https://saml.idp.test/metadata", allowed_email_domains = new[] { "refresh.example.test" } });

        using var refreshed = await owner.PostAsJsonAsync(Settings + "/metadata", new { });
        using var down = await owner.PutAsJsonAsync(Settings, new { name = "Url", idp_metadata_url = "https://down.idp.test/metadata", allowed_email_domains = new[] { "refresh.example.test" } });

        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
        Assert.Equal(HttpStatusCode.OK, refreshed.StatusCode);
        Assert.NotEqual(JsonValueKind.Null, (await refreshed.ReadJsonAsync()).GetProperty("data").GetProperty("metadata_refreshed_at").ValueKind);
        Assert.Equal(HttpStatusCode.BadGateway, down.StatusCode);
    }

    [Fact]
    public async Task Delete_RemovesTheProvider()
    {
        var world = await factory.SeedIamWorldAsync("saml-del");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await owner.PutAsJsonAsync(Settings, SsoSamples.SamlBody("del.example.test"));

        using var deleted = await owner.DeleteAtAsync(Settings);
        using var again = await owner.DeleteAtAsync(Settings);
        using var after = await owner.GetAtAsync(Settings);

        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.OK, again.StatusCode);
        Assert.Equal(JsonValueKind.Null, (await after.ReadJsonAsync()).GetProperty("data").ValueKind);
    }

    [Fact]
    public async Task ServiceProviderMetadata_IsPublicOnlyForTenantsWithAnEnabledProvider()
    {
        var world = await factory.SeedIamWorldAsync("saml-meta");
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var before = await anonymous.GetAtAsync($"{Auth}/{world.TenantId}/metadata");
        _ = await owner.PutAsJsonAsync(Settings, SsoSamples.SamlBody("meta.example.test"));

        using var after = await anonymous.GetAtAsync($"{Auth}/{world.TenantId}/metadata");
        var xml = await after.Content.ReadAsStringAsync();

        Assert.Equal(HttpStatusCode.NotFound, before.StatusCode);
        Assert.Equal(HttpStatusCode.OK, after.StatusCode);
        Assert.Contains($"/api/v1/auth/saml/{world.TenantId}/acs", xml, StringComparison.Ordinal);
        Assert.Contains("SPSSODescriptor", xml, StringComparison.Ordinal);
    }

    [Fact]
    public async Task Start_BuildsTheRedirect_AndAcsRefusesUnknownRelayStatesAndUnverifiedResponses()
    {
        var world = await factory.SeedIamWorldAsync("saml-start");
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var unavailable = await anonymous.PostAsJsonAsync(Auth + "/start", new { tenant_id = world.TenantId });
        _ = await owner.PutAsJsonAsync(Settings, SsoSamples.SamlBody("start.example.test"));

        using var start = await anonymous.PostAsJsonAsync(Auth + "/start", new { tenant_id = world.TenantId });
        var url = (await start.ReadJsonAsync()).GetProperty("data").GetProperty("redirect_url").GetString()!;
        var query = HttpUtility.ParseQueryString(new Uri(url).Query);
        using var unknown = await anonymous.PostAsync(new Uri($"{Auth}/{world.TenantId}/acs", UriKind.Relative), Form("response", "nope"));
        using var unverified = await anonymous.PostAsync(new Uri($"{Auth}/{world.TenantId}/acs", UriKind.Relative), Form("response", query["RelayState"]!));
        using var missing = await anonymous.PostAsync(new Uri($"{Auth}/{world.TenantId}/acs", UriKind.Relative), new FormUrlEncodedContent([]));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, unavailable.StatusCode);
        Assert.StartsWith("https://saml.idp.test/sso?", url, StringComparison.Ordinal);
        Assert.False(string.IsNullOrEmpty(query["SAMLRequest"]));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.ServiceUnavailable, unverified.StatusCode);
        Assert.Equal("saml_validation_unavailable", (await unverified.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
    }

    [Fact]
    public async Task Slo_IsAcknowledgedForTenantsWithAProvider()
    {
        var world = await factory.SeedIamWorldAsync("saml-slo");
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var before = await anonymous.GetAtAsync($"{Auth}/{world.TenantId}/slo");
        _ = await owner.PutAsJsonAsync(Settings, SsoSamples.SamlBody("slo.example.test"));

        using var after = await anonymous.GetAtAsync($"{Auth}/{world.TenantId}/slo");

        Assert.Equal(HttpStatusCode.NotFound, before.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, after.StatusCode);
    }

    private static FormUrlEncodedContent Form(string response, string relayState) =>
        new([new KeyValuePair<string, string?>("SAMLResponse", response), new KeyValuePair<string, string?>("RelayState", relayState)]);
}
