// <copyright file="ArubaConfigurationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Application.ArubaEInvoicing;
using FatturaFacile.Domain.ArubaEInvoicing;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The connection of a company to Aruba, over HTTP: what is stored, what is shown, and who may change it.</summary>
/// <param name="factory">The API factory.</param>
public sealed class ArubaConfigurationTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Settings = "/api/v1/settings/aruba";

    /// <summary>A company without a configuration sees the defaults.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Show_ReturnsTheDefaultsBeforeAnythingIsSaved()
    {
        var world = await factory.SeedPurchasesWorldAsync("ArubaCfgDefaults");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.GetAtAsync(Settings);

        var data = await response.DataAsync();
        Assert.False(data.GetProperty("configured").GetBoolean());
        Assert.Equal("demo", data.GetProperty("environment").GetString());
        Assert.Equal("KRRH6B9", data.GetProperty("codice_destinatario").GetString());
        Assert.Equal("IT", data.GetProperty("sender_country_code").GetString());
        Assert.True(data.GetProperty("auto_sign").GetBoolean());
        Assert.True(data.GetProperty("enabled").GetBoolean());
        Assert.False(data.GetProperty("has_password").GetBoolean());
        Assert.False(data.GetProperty("has_webhook_secret").GetBoolean());
        Assert.False(data.GetProperty("channel_active").GetBoolean());
        Assert.Equal(60, data.GetProperty("hourly_limit").GetInt32());
    }

    /// <summary>The credentials are stored protected, the webhook secret is shown once, and nothing secret is ever returned again.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Save_StoresTheSecretsProtectedAndNeverReturnsThem()
    {
        var world = await factory.SeedPurchasesWorldAsync("ArubaCfgSave");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var saved = await client.PutAsJsonAsync(Settings, new
        {
            environment = "production",
            username = "aruba-user",
            password = "s3cret-password",
            codice_destinatario = "abc1234",
            sender_vat_code = " 01234567890 ",
            sender_country_code = "it",
            auto_sign = false,
            enabled = true,
            tier = 1,
            activate_channel = true,
        });
        var raw = await saved.Content.ReadAsStringAsync();
        var data = (await saved.ReadJsonAsync()).GetProperty("data");
        using var shown = await client.GetAtAsync(Settings);
        var again = await shown.DataAsync();

        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        Assert.DoesNotContain("s3cret-password", raw, StringComparison.Ordinal);
        Assert.True(data.GetProperty("configured").GetBoolean());
        Assert.Equal("production", data.GetProperty("environment").GetString());
        Assert.Equal("aruba-user", data.GetProperty("username").GetString());
        Assert.True(data.GetProperty("has_password").GetBoolean());
        Assert.Equal("ABC1234", data.GetProperty("codice_destinatario").GetString());
        Assert.Equal("01234567890", data.GetProperty("sender_vat_code").GetString());
        Assert.Equal("IT", data.GetProperty("sender_country_code").GetString());
        Assert.False(data.GetProperty("auto_sign").GetBoolean());
        Assert.Equal(1, data.GetProperty("tier").GetInt32());
        Assert.Equal(120, data.GetProperty("hourly_limit").GetInt32());
        Assert.Equal(50_000, data.GetProperty("annual_limit").GetInt32());
        Assert.True(data.GetProperty("channel_active").GetBoolean());
        Assert.Equal(40, data.GetProperty("webhook_secret").GetString()!.Length);
        Assert.EndsWith("/api/v1/webhooks/aruba/", data.GetProperty("webhook_url").GetString(), StringComparison.Ordinal);
        Assert.Equal(JsonValueKind.Null, again.GetProperty("webhook_secret").ValueKind);
        Assert.True(again.GetProperty("has_webhook_secret").GetBoolean());
        Assert.False(again.TryGetProperty("password", out _));
        Assert.False(again.TryGetProperty("access_token", out _));
        var row = await ReadRowAsync(world.Tenant);
        Assert.NotNull(row.Password);
        Assert.NotEqual("s3cret-password", row.Password);
        Assert.NotEqual("aruba-user", row.Username);
        Assert.NotEqual(data.GetProperty("webhook_secret").GetString(), row.WebhookSecret);
        Assert.Equal(ArubaCredentialVault.Hash(data.GetProperty("webhook_secret").GetString()!), row.WebhookSecretHash);
    }

    /// <summary>A second save keeps what it leaves out and does not show a secret again.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Save_KeepsTheValuesLeftOut()
    {
        var world = await factory.SeedPurchasesWorldAsync("ArubaCfgKeep");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var first = await client.PutAsJsonAsync(Settings, new { environment = "demo", username = "keeper", password = "pw-1", sender_vat_code = "01234567890" });
        var secret = (await first.DataAsync()).GetProperty("webhook_secret").GetString();

        using var second = await client.PutAsJsonAsync(Settings, new { environment = "production", password = (string?)null, sender_vat_code = "  ", enabled = false });
        var data = await second.DataAsync();

        Assert.Equal("production", data.GetProperty("environment").GetString());
        Assert.Equal("keeper", data.GetProperty("username").GetString());
        Assert.True(data.GetProperty("has_password").GetBoolean());
        Assert.Equal(JsonValueKind.Null, data.GetProperty("sender_vat_code").ValueKind);
        Assert.False(data.GetProperty("enabled").GetBoolean());
        Assert.Equal(JsonValueKind.Null, data.GetProperty("webhook_secret").ValueKind);
        Assert.Equal(ArubaCredentialVault.Hash(secret!), (await ReadRowAsync(world.Tenant)).WebhookSecretHash);
        Assert.Single(await RowsAsync(world.Tenant));
    }

    /// <summary>The values are validated and the types of the fields are checked.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Save_RefusesInvalidValues()
    {
        var world = await factory.SeedPurchasesWorldAsync("ArubaCfgInvalid");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var missing = await client.PutAsJsonAsync(Settings, new { });
        using var wrong = await client.PutAsJsonAsync(Settings, new
        {
            environment = "sandbox",
            username = new string('u', 191),
            password = new string('p', 191),
            codice_destinatario = "ABC",
            sender_vat_code = new string('1', 21),
            sender_country_code = "ITA",
            tier = 9,
        });
        using var badTier = await client.PutAsJsonAsync(Settings, new { environment = "demo", tier = -1, codice_destinatario = "ABC-123", sender_country_code = "I1" });
        using var typed = await client.PutAsJsonAsync(Settings, new { environment = "demo", auto_sign = "maybe", tier = "high" });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        Assert.True((await missing.ReadJsonAsync()).GetProperty("errors").TryGetProperty("environment", out _));
        var errors = (await wrong.ReadJsonAsync()).GetProperty("errors");
        foreach (var field in new[] { "environment", "username", "password", "codice_destinatario", "sender_vat_code", "sender_country_code", "tier" })
        {
            Assert.True(errors.TryGetProperty(field, out _), field);
        }

        var tierErrors = (await badTier.ReadJsonAsync()).GetProperty("errors");
        Assert.True(tierErrors.TryGetProperty("tier", out _));
        Assert.True(tierErrors.TryGetProperty("codice_destinatario", out _));
        Assert.True(tierErrors.TryGetProperty("sender_country_code", out _));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, typed.StatusCode);
        var typeErrors = (await typed.ReadJsonAsync()).GetProperty("errors");
        Assert.True(typeErrors.TryGetProperty("auto_sign", out _));
        Assert.True(typeErrors.TryGetProperty("tier", out _));
        Assert.Empty(await RowsAsync(world.Tenant));
    }

    /// <summary>Only the owners and the administrators of the company change the connection.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Configuration_IsForOwnersAndAdministratorsOnly()
    {
        var world = await factory.SeedPurchasesWorldAsync("ArubaCfgRoles");
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var save = await reader.PutAsJsonAsync(Settings, new { environment = "demo" });
        using var test = await reader.PostJsonAsync(Settings + "/test-connection", new { });
        using var rotate = await reader.PostJsonAsync(Settings + "/webhook-secret/rotate", new { });
        using var memberSave = await member.PutAsJsonAsync(Settings, new { environment = "demo" });

        Assert.Equal(HttpStatusCode.Forbidden, save.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, test.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, rotate.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, memberSave.StatusCode);
        Assert.Empty(await RowsAsync(world.Tenant));
    }

    /// <summary>The test signs in with the stored credentials and keeps the tokens protected.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task TestConnection_SignsInWithTheStoredCredentials()
    {
        var world = await factory.SeedPurchasesWorldAsync("ArubaCfgTest");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var without = await client.PostJsonAsync(Settings + "/test-connection", new { });
        using var saved = await client.PutAsJsonAsync(Settings, new { environment = "demo", username = "tester", password = "pw" });

        using var response = await client.PostJsonAsync(Settings + "/test-connection", new { });
        var raw = await response.Content.ReadAsStringAsync();
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, without.StatusCode);
        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        Assert.True(data.GetProperty("ok").GetBoolean());
        Assert.Equal(JsonValueKind.Null, data.GetProperty("error").ValueKind);
        var configuration = data.GetProperty("configuration");
        Assert.Equal("tester", configuration.GetProperty("user_info").GetProperty("username").GetString());
        Assert.NotEqual(JsonValueKind.Null, configuration.GetProperty("last_signin_at").ValueKind);
        Assert.NotEqual(JsonValueKind.Null, configuration.GetProperty("last_connection_test_at").ValueKind);
        Assert.Equal(1_048_576, configuration.GetProperty("max_space_kb").GetInt32());
        Assert.DoesNotContain("SIM-AT", raw, StringComparison.Ordinal);
        var row = await ReadRowAsync(world.Tenant);
        Assert.NotNull(row.AccessToken);
        Assert.DoesNotContain("SIM-AT", row.AccessToken, StringComparison.Ordinal);
        Assert.NotNull(row.RefreshToken);
        Assert.NotNull(row.AccessTokenExpiresAt);
        Assert.Null(row.LastError);
    }

    /// <summary>Aruba refusing the credentials, or not answering, is the result of the test and is kept as the last error.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task TestConnection_ReportsARefusalAndAnOutage()
    {
        var world = await factory.SeedPurchasesWorldAsync("ArubaCfgRefused");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var saved = await client.PutAsJsonAsync(Settings, new { environment = "demo" });

        using var refused = await client.PostJsonAsync(Settings + "/test-connection", new { });
        var refusal = await refused.DataAsync();
        using var named = await client.PutAsJsonAsync(Settings, new { environment = "demo", username = "down", password = "pw" });
        factory.Gateway().Outage = "Aruba is down.";
        try
        {
            using var outage = await client.PostJsonAsync(Settings + "/test-connection", new { });
            var failure = await outage.DataAsync();
            Assert.False(failure.GetProperty("ok").GetBoolean());
            Assert.Equal("Aruba is down.", failure.GetProperty("error").GetString());
        }
        finally
        {
            factory.Gateway().Outage = null;
        }

        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        Assert.Equal(HttpStatusCode.OK, named.StatusCode);
        Assert.False(refusal.GetProperty("ok").GetBoolean());
        Assert.Contains("required", refusal.GetProperty("error").GetString(), StringComparison.Ordinal);
        Assert.Equal("Aruba is down.", (await ReadRowAsync(world.Tenant)).LastError);
    }

    /// <summary>A new webhook secret replaces the old one and is shown in that answer only.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task RotateWebhookSecret_ReplacesTheSecret()
    {
        var world = await factory.SeedPurchasesWorldAsync("ArubaCfgRotate");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var without = await client.PostJsonAsync(Settings + "/webhook-secret/rotate", new { });
        using var saved = await client.PutAsJsonAsync(Settings, new { environment = "demo" });
        var first = (await saved.DataAsync()).GetProperty("webhook_secret").GetString();

        using var rotated = await client.PostJsonAsync(Settings + "/webhook-secret/rotate", new { });
        var second = (await rotated.DataAsync()).GetProperty("webhook_secret").GetString();
        using var shown = await client.GetAtAsync(Settings);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, without.StatusCode);
        Assert.NotEqual(first, second);
        Assert.Equal(40, second!.Length);
        Assert.Equal(JsonValueKind.Null, (await shown.DataAsync()).GetProperty("webhook_secret").ValueKind);
        Assert.Equal(ArubaCredentialVault.Hash(second), (await ReadRowAsync(world.Tenant)).WebhookSecretHash);
    }

    private Task<ArubaConfiguration> ReadRowAsync(Guid tenant) =>
        factory.InGlobalScopeAsync(ctx => ctx.Set<ArubaConfiguration>().IgnoreQueryFilters().AsNoTracking().SingleAsync(c => c.TenantId == tenant));

    private Task<List<ArubaConfiguration>> RowsAsync(Guid tenant) =>
        factory.InGlobalScopeAsync(ctx => ctx.Set<ArubaConfiguration>().IgnoreQueryFilters().AsNoTracking().Where(c => c.TenantId == tenant).ToListAsync());
}
