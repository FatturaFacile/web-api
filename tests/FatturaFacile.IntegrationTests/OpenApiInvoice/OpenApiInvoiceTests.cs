// <copyright file="OpenApiInvoiceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.OpenApiInvoice;

/// <summary>Settings, company configurations and call log over HTTP, against a fake provider.</summary>
/// <param name="factory">The API factory.</param>
public sealed class OpenApiInvoiceTests(OpenApiInvoiceApiFactory factory) : IClassFixture<OpenApiInvoiceApiFactory>
{
    private const string Root = "/api/v1/openapi-invoice";
    private const string Token = "sandbox-token-1234";

    /// <summary>The token is write-only, the secret is shown once and the diagnostics are recorded.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Settings_Lifecycle_AndPermissions()
    {
        var world = await factory.SeedCatalogWorldAsync("OaiSet");
        using var owner = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        var meta = await DataAsync(await owner.GetAtAsync($"{Root}/meta"));
        var initial = await DataAsync(await owner.GetAtAsync($"{Root}/settings"));
        var untokened = await DataAsync(await owner.PostJsonAsync($"{Root}/settings/test-connection", new { }));
        using var invalid = await owner.PutJsonAsync($"{Root}/settings", new { environment = "live", api_token = "short", timeout_seconds = 1, enabled_countries = new[] { "WW" } });
        using var saved = await owner.PutJsonAsync($"{Root}/settings", new { is_enabled = true, api_token = Token, enabled_countries = new[] { "IT", "FR", "IT" } });
        var savedText = await saved.Content.ReadAsStringAsync();
        var tested = await DataAsync(await owner.PostJsonAsync($"{Root}/settings/test-connection", new { }));
        factory.Provider.FailWith = HttpStatusCode.ServiceUnavailable;
        var failed = await DataAsync(await owner.PostJsonAsync($"{Root}/settings/test-connection", new { }));
        factory.Provider.FailWith = null;
        var rotated = await DataAsync(await owner.PostJsonAsync($"{Root}/settings/rotate-webhook-secret", new { }));
        var after = await DataAsync(await owner.GetAtAsync($"{Root}/settings"));
        using var forbidden = await reader.PutJsonAsync($"{Root}/settings", new { is_enabled = false });

        Assert.Equal(5, meta.GetProperty("countries").GetArrayLength());
        Assert.Equal(3, meta.GetProperty("callback_events").GetProperty("FR").GetArrayLength());
        Assert.Equal("sandbox", initial.GetProperty("environment").GetString());
        Assert.False(initial.GetProperty("has_api_token").GetBoolean());
        Assert.Equal("token_missing", untokened.GetProperty("result").GetProperty("message").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.DoesNotContain(Token, savedText, StringComparison.Ordinal);
        Assert.Equal("connected", tested.GetProperty("result").GetProperty("status").GetString());
        Assert.Equal(2, tested.GetProperty("result").GetProperty("checks").GetArrayLength());
        Assert.Equal("failed", failed.GetProperty("settings").GetProperty("connection_status").GetString());
        Assert.Equal("gateway_unavailable", failed.GetProperty("result").GetProperty("checks")[0].GetProperty("code").GetString());
        Assert.Equal(48, rotated.GetProperty("webhook_secret").GetString()!.Length);
        Assert.Equal(JsonValueKind.Null, after.GetProperty("webhook_secret").ValueKind);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
    }

    /// <summary>A company is registered, mirrored, changed, bound and deleted; every call is logged without secrets.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task Configurations_Lifecycle_AndRedactedLog()
    {
        var world = await factory.SeedCatalogWorldAsync("OaiCfg");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var body = new
        {
            country = "IT",
            fiscal_id = "01234567890",
            name = "Alpha Srl",
            email = "billing@alpha.example",
            receipts = true,
            receipts_authentication = new { taxCode = "RSSMRA80A01H501U", password = "Secret!Pass", pin = "998877" },
        };

        using var unconfigured = await client.PostJsonAsync($"{Root}/configurations", body);
        _ = await DataAsync(await client.PutJsonAsync($"{Root}/settings", new { is_enabled = true, api_token = Token }));
        using var invalid = await client.PostJsonAsync($"{Root}/configurations", new { country = "FR", fiscal_id = "1", name = "x", email = "nope" });
        var created = await DataAsync(await client.PostJsonAsync($"{Root}/configurations", body), HttpStatusCode.Created);
        var path = $"{Root}/configurations/{created.GetProperty("id").GetGuid()}";
        using var duplicate = await client.PostJsonAsync($"{Root}/configurations", body);
        var shown = await DataAsync(await client.GetAtAsync(path));
        var listed = await DataAsync(await client.GetAtAsync($"{Root}/configurations?country=IT"));
        var updated = await DataAsync(await client.PatchJsonAsync(path, new { supplier_invoice = true }));
        var unchanged = await DataAsync(await client.PatchJsonAsync(path, new { name = "ignored" }));
        var bound = await DataAsync(await client.PostJsonAsync($"{path}/callbacks", new { events = new[] { "customer-invoice" } }));
        using var noEvents = await client.PostJsonAsync($"{path}/callbacks", new { events = new[] { "formal-agreement" } });
        var refreshed = await DataAsync(await client.PostJsonAsync($"{path}/refresh", new { }));
        factory.Provider.FailWith = HttpStatusCode.BadRequest;
        using var rejected = await client.PostJsonAsync($"{path}/refresh", new { });
        var problem = await rejected.ReadJsonAsync();
        factory.Provider.FailWith = null;
        var logs = await DataAsync(await client.GetAtAsync($"{Root}/api-logs?method=post&success=true&path=IT-config"));
        var everything = await (await client.GetAtAsync($"{Root}/api-logs?per_page=100")).Content.ReadAsStringAsync();
        var log = await DataAsync(await client.GetAtAsync($"{Root}/api-logs/{logs[0].GetProperty("id").GetGuid()}"));
        factory.Provider.Forget("IT", "01234567890");
        var synced = await DataAsync(await client.PostJsonAsync($"{Root}/configurations/sync", new { country = "IT" }));
        using var gone = await client.GetAtAsync(path);
        var again = await DataAsync(await client.PostJsonAsync($"{Root}/configurations", body), HttpStatusCode.Created);
        using var deleted = await client.DeleteAtAsync($"{Root}/configurations/{again.GetProperty("id").GetGuid()}");
        var empty = await DataAsync(await client.GetAtAsync($"{Root}/configurations"));

        Assert.Equal(HttpStatusCode.Conflict, unconfigured.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, duplicate.StatusCode);
        Assert.Equal("remote-IT", shown.GetProperty("remote_id").GetString());
        Assert.Equal("RSSMRA80A01H501U", shown.GetProperty("receipts_tax_code").GetString());
        Assert.Equal("[redacted]", shown.GetProperty("api_configurations")[0].GetProperty("callback").GetProperty("headers").GetProperty("X-Webhook-Secret").GetString());
        Assert.Equal(1, listed.GetArrayLength());
        Assert.True(updated.GetProperty("flags").GetProperty("supplier_invoice").GetBoolean());
        Assert.Equal("Alpha Srl", unchanged.GetProperty("name").GetString());
        Assert.Equal(1, bound.GetProperty("api_configurations").GetArrayLength());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, noEvents.StatusCode);
        Assert.Equal("Alpha Srl", refreshed.GetProperty("name").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, rejected.StatusCode);
        Assert.Equal("gateway_error", problem.GetProperty("code").GetString());
        Assert.Equal(400, problem.GetProperty("remote_status").GetInt32());
        Assert.Equal("Provider says no", problem.GetProperty("remote_message").GetString());
        foreach (var secret in new[] { Token, "Secret!Pass", "998877", "RSSMRA80A01H501U", "billing@alpha.example", "01234567890" })
        {
            Assert.DoesNotContain(secret, everything, StringComparison.Ordinal);
        }

        Assert.Equal("POST", log.GetProperty("method").GetString());
        Assert.Equal(1, synced.GetProperty("removed").GetInt32());
        Assert.Equal(HttpStatusCode.NotFound, gone.StatusCode);
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(0, empty.GetArrayLength());
    }

    /// <summary>Another tenant or company sees no configuration, log or token.</summary>
    /// <returns>A task.</returns>
    [Fact]
    public async Task TenantsAndCompanies_AreIsolated()
    {
        var first = await factory.SeedCatalogWorldAsync("OaiIsoA");
        var second = await factory.SeedCatalogWorldAsync("OaiIsoB");
        using var owner = await factory.CreateBearerClientAsync(first.OwnerEmail);
        using var stranger = await factory.CreateBearerClientAsync(second.OwnerEmail);
        var companyA = (await owner.CreateAsync("/api/v1/companies", new { code = "OA", legal_name = "A" })).Id();
        var companyB = (await owner.CreateAsync("/api/v1/companies", new { code = "OB", legal_name = "B" })).Id();
        owner.DefaultRequestHeaders.Add("X-Company-Id", companyA);
        _ = await DataAsync(await owner.PutJsonAsync($"{Root}/settings", new { is_enabled = true, api_token = Token }));
        var created = await DataAsync(
            await owner.PostJsonAsync($"{Root}/configurations", new { country = "DE", fiscal_id = "DE-ISO", name = "Iso", email = "i@iso.example", address = new { street_address = "S 1", zip_code = "10115", city = "Berlin" } }),
            HttpStatusCode.Created);
        var path = $"{Root}/configurations/{created.GetProperty("id").GetGuid()}";
        var logId = (await DataAsync(await owner.GetAtAsync($"{Root}/api-logs")))[0].GetProperty("id").GetGuid();

        using var strangerShow = await stranger.GetAtAsync(path);
        using var strangerDelete = await stranger.DeleteAtAsync(path);
        using var strangerLog = await stranger.GetAtAsync($"{Root}/api-logs/{logId}");
        var strangerList = await DataAsync(await stranger.GetAtAsync($"{Root}/configurations"));
        _ = owner.DefaultRequestHeaders.Remove("X-Company-Id");
        owner.DefaultRequestHeaders.Add("X-Company-Id", companyB);
        using var otherShow = await owner.GetAtAsync(path);
        using var otherRefresh = await owner.PostJsonAsync($"{path}/refresh", new { });
        using var otherLog = await owner.GetAtAsync($"{Root}/api-logs/{logId}");
        var otherList = await DataAsync(await owner.GetAtAsync($"{Root}/configurations"));
        var otherLogs = await DataAsync(await owner.GetAtAsync($"{Root}/api-logs"));
        var otherSettings = await DataAsync(await owner.GetAtAsync($"{Root}/settings"));

        foreach (var response in new[] { strangerShow, strangerDelete, strangerLog, otherShow, otherRefresh, otherLog })
        {
            Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        }

        Assert.Equal(0, strangerList.GetArrayLength());
        Assert.Equal(0, otherList.GetArrayLength());
        Assert.Equal(0, otherLogs.GetArrayLength());
        Assert.False(otherSettings.GetProperty("has_api_token").GetBoolean());
    }

    private static async Task<JsonElement> DataAsync(HttpResponseMessage response, HttpStatusCode expected = HttpStatusCode.OK)
    {
        var body = await response.ReadJsonAsync();
        Assert.True(response.StatusCode == expected, body.GetRawText());
        return body.GetProperty("data");
    }
}
