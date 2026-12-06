// <copyright file="PortalSettingsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class PortalSettingsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Path = CrmTestSupport.Root + "/portal-settings";

    [Fact]
    public async Task Show_WithoutARow_ReturnsTheDefaults()
    {
        var (client, world) = await SeedAsync();
        using var http = client;

        using var response = await http.GetAtAsync(Path);
        var data = await response.DataAsync();

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(JsonValueKind.Null, data.GetProperty("id").ValueKind);
        Assert.Equal(world.Tenant.ToString(), data.GetProperty("tenant_id").GetString());
        foreach (var field in new[] { "portal_slug", "custom_domain", "logo_url", "favicon_url", "primary_color", "secondary_color", "support_email", "privacy_policy_url" })
        {
            Assert.Equal(JsonValueKind.Null, data.GetProperty(field).ValueKind);
        }

        Assert.True(data.GetProperty("require_otp").ValueKind is JsonValueKind.True or JsonValueKind.False);
        Assert.True(data.GetProperty("allow_partial_payments").ValueKind is JsonValueKind.True or JsonValueKind.False);
    }

    [Fact]
    public async Task Update_CreatesTheRowThenUpdatesItPartially()
    {
        var (client, world) = await SeedAsync();
        using var http = client;
        var slug = Unique("Acme");
        var domain = $"portal-{Guid.NewGuid():N}.example.com";

        using var created = await http.PutAsJsonAsync(Path, new
        {
            portal_slug = slug.ToUpperInvariant(),
            custom_domain = domain.ToUpperInvariant(),
            logo_url = "https://cdn.test/logo.png",
            favicon_url = "https://cdn.test/favicon.ico",
            primary_color = "#AABBCC",
            secondary_color = "#112233",
            support_email = "support@acme.test",
            privacy_policy_url = "https://acme.test/privacy",
            require_otp = true,
            allow_partial_payments = true,
        });
        var data = await created.DataAsync();
        var id = data.Id();
        using var partial = await http.PutAsJsonAsync(Path, new { primary_color = "#000000", require_otp = false });
        var partialData = await partial.DataAsync();
        using var cleared = await http.PutAsJsonAsync(Path, new { logo_url = (string?)null, custom_domain = (string?)null, support_email = (string?)null });
        var clearedData = await cleared.DataAsync();
        using var untouched = await http.PutAsJsonAsync(Path, new { });
        using var shown = await http.GetAtAsync(Path);
        var shownData = await shown.DataAsync();

        Assert.Equal(HttpStatusCode.OK, created.StatusCode);
        Assert.Equal(world.Tenant.ToString(), data.GetProperty("tenant_id").GetString());
        Assert.Equal(slug, data.Text("portal_slug"));
        Assert.Equal(domain, data.Text("custom_domain"));
        Assert.Equal("https://cdn.test/logo.png", data.Text("logo_url"));
        Assert.Equal("#AABBCC", data.Text("primary_color"));
        Assert.Equal("support@acme.test", data.Text("support_email"));
        Assert.True(data.GetProperty("require_otp").GetBoolean());
        Assert.True(data.GetProperty("allow_partial_payments").GetBoolean());
        Assert.Equal(id, partialData.Id());
        Assert.Equal("#000000", partialData.Text("primary_color"));
        Assert.False(partialData.GetProperty("require_otp").GetBoolean());
        Assert.True(partialData.GetProperty("allow_partial_payments").GetBoolean());
        Assert.Equal(slug, partialData.Text("portal_slug"));
        Assert.Equal(domain, partialData.Text("custom_domain"));
        Assert.Null(clearedData.Text("logo_url"));
        Assert.Null(clearedData.Text("custom_domain"));
        Assert.Null(clearedData.Text("support_email"));
        Assert.Equal("https://cdn.test/favicon.ico", clearedData.Text("favicon_url"));
        Assert.Equal(HttpStatusCode.OK, untouched.StatusCode);
        Assert.Equal(id, shownData.Id());
        Assert.Equal(slug, shownData.Text("portal_slug"));
    }

    [Fact]
    public async Task Update_KeepsTheOwnAddressAndRejectsOtherTenantsAddresses()
    {
        var (first, firstWorld) = await SeedAsync();
        var (second, _) = await SeedAsync();
        using var firstClient = first;
        using var secondClient = second;
        var slug = Unique("shared");
        var domain = $"shared-{Guid.NewGuid():N}.example.com";
        using var save = await firstClient.PutAsJsonAsync(Path, new { portal_slug = slug, custom_domain = domain });

        using var again = await firstClient.PutAsJsonAsync(Path, new { portal_slug = slug, custom_domain = domain });
        using var slugTaken = await secondClient.PutAsJsonAsync(Path, new { portal_slug = slug.ToUpperInvariant() });
        using var domainTaken = await secondClient.PutAsJsonAsync(Path, new { custom_domain = domain });
        using var secondShown = await secondClient.GetAtAsync(Path);

        Assert.Equal(HttpStatusCode.OK, save.StatusCode);
        Assert.Equal(HttpStatusCode.OK, again.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, slugTaken.StatusCode);
        Assert.True((await slugTaken.ReadJsonAsync()).HasError("portal_slug"));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, domainTaken.StatusCode);
        Assert.True((await domainTaken.ReadJsonAsync()).HasError("custom_domain"));
        Assert.Null((await secondShown.DataAsync()).Text("portal_slug"));
        Assert.NotEqual(firstWorld.Tenant, Guid.Empty);
    }

    [Fact]
    public async Task Update_InvalidPayloads_AreValidationProblems()
    {
        var (client, _) = await SeedAsync();
        using var http = client;

        using var rules = await http.PutAsJsonAsync(Path, new
        {
            portal_slug = "Not A Slug!",
            custom_domain = "no_domain",
            logo_url = "http://insecure.test/logo.png",
            favicon_url = "not-a-url",
            privacy_policy_url = "ftp://acme.test/privacy",
            primary_color = "red",
            secondary_color = "#12345",
            support_email = "nope",
        });
        using var tooLong = await http.PutAsJsonAsync(Path, new
        {
            portal_slug = new string('a', 64),
            custom_domain = new string('a', 254),
            logo_url = "https://cdn.test/" + new string('a', 500),
            support_email = new string('a', 250) + "@acme.test",
        });
        using var nulls = await http.PutAsJsonAsync(Path, new { require_otp = (bool?)null, allow_partial_payments = (bool?)null });
        using var types = await http.PutAsJsonAsync(Path, new { portal_slug = 5, require_otp = "maybe", primary_color = false });

        var ruleBody = await rules.ReadJsonAsync();
        Assert.Equal(HttpStatusCode.UnprocessableEntity, rules.StatusCode);
        foreach (var field in new[] { "portal_slug", "custom_domain", "logo_url", "favicon_url", "privacy_policy_url", "primary_color", "secondary_color", "support_email" })
        {
            Assert.True(ruleBody.HasError(field), field);
        }

        var longBody = await tooLong.ReadJsonAsync();
        foreach (var field in new[] { "portal_slug", "custom_domain", "logo_url", "support_email" })
        {
            Assert.True(longBody.HasError(field), field);
        }

        var nullBody = await nulls.ReadJsonAsync();
        Assert.True(nullBody.HasError("require_otp"));
        Assert.True(nullBody.HasError("allow_partial_payments"));
        var typeBody = await types.ReadJsonAsync();
        foreach (var field in new[] { "portal_slug", "require_otp", "primary_color" })
        {
            Assert.True(typeBody.HasError(field), field);
        }
    }

    [Fact]
    public async Task Settings_AreIsolatedPerTenant()
    {
        var (first, _) = await SeedAsync();
        var (second, _) = await SeedAsync();
        using var firstClient = first;
        using var secondClient = second;
        var slug = Unique("isolated");

        using var save = await firstClient.PutAsJsonAsync(Path, new { portal_slug = slug, primary_color = "#010203" });
        using var firstShown = await firstClient.GetAtAsync(Path);
        using var secondShown = await secondClient.GetAtAsync(Path);

        Assert.Equal(slug, (await firstShown.DataAsync()).Text("portal_slug"));
        var other = await secondShown.DataAsync();
        Assert.Null(other.Text("portal_slug"));
        Assert.Null(other.Text("primary_color"));
    }

    private static string Unique(string prefix) =>
        prefix.ToLowerInvariant() + "-" + Guid.NewGuid().ToString("N");

    private async Task<(HttpClient Client, CatalogWorld World)> SeedAsync()
    {
        var world = await factory.SeedCrmWorldAsync("Portal");
        return (await factory.CreateBearerClientAsync(world.OwnerEmail), world);
    }
}
