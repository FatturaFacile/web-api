// <copyright file="CurrencySettingsSyncTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The currency settings, the manual rate synchronisation with its runs and the currency exposure.</summary>
/// <param name="factory">The API host.</param>
public sealed class CurrencySettingsSyncTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Settings = "/api/v1/settings/currencies";
    private const string Currencies = "/api/v1/currencies";

    [Fact]
    public async Task Settings_AreReadAndSaved_WithTheFunctionalCurrencyAlwaysActive()
    {
        var world = await factory.SeedPurchasesWorldAsync("CurSettings");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var initial = await client.GetAtAsync(Settings);
        var start = (await initial.ReadJsonAsync()).GetProperty("data");
        var functional = start.GetProperty("functional_currency").GetString()!;
        using var saved = await client.PutAsJsonAsync(Settings, new
        {
            active_currencies = new[] { "usd", "CHF" },
            alert_threshold_percent = 5,
            unrealized_gain_treatment = "provision",
        });
        using var shown = await client.GetAtAsync(Settings);
        var stored = (await shown.ReadJsonAsync()).GetProperty("data");
        var active = stored.GetProperty("active_currencies").EnumerateArray().Select(c => c.GetString()).ToList();

        Assert.Equal(HttpStatusCode.OK, initial.StatusCode);
        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        Assert.Contains(functional, active);
        Assert.Contains("USD", active);
        Assert.Contains("CHF", active);
        Assert.Equal(("5.00", "provision"), (stored.GetProperty("alert_threshold_percent").GetString(), stored.GetProperty("unrealized_gain_treatment").GetString()));
    }

    [Fact]
    public async Task Settings_RefuseInvalidBodiesAndUnknownAccounts()
    {
        var world = await factory.SeedPurchasesWorldAsync("CurSettingsBad");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var (_, deniedEmail) = await factory.AddMemberAsync(world.Tenant, "CurSettingsDenied", TenantRoles.Accountant, "deny:currencies");
        using var denied = await factory.CreateBearerClientAsync(deniedEmail);

        using var empty = await client.PutAsJsonAsync(Settings, new { });
        using var bad = await client.PutAsJsonAsync(Settings, new { active_currencies = new[] { "EU" }, alert_threshold_percent = 1000, unrealized_gain_treatment = "x", vat_rate_method = "zz" });
        using var types = await client.PutAsJsonAsync(Settings, new { active_currencies = "EUR", alert_threshold_percent = "abc", revaluation_accounts = new { unrealized_gain = "x" } });
        using var unknownAccount = await client.PutAsJsonAsync(Settings, new
        {
            active_currencies = new[] { "USD" },
            unrealized_gain_treatment = "recognise",
            revaluation_accounts = new { unrealized_gain = Guid.NewGuid() },
        });
        using var readerWrite = await reader.PutAsJsonAsync(Settings, new { });
        using var deniedRead = await denied.GetAtAsync(Settings);

        (await empty.ReadJsonAsync()).AssertErrors("active_currencies", "unrealized_gain_treatment");
        (await bad.ReadJsonAsync()).AssertErrors("alert_threshold_percent", "unrealized_gain_treatment", "vat_rate_method");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, types.StatusCode);
        Assert.Equal("currency_account_not_found", (await unknownAccount.ReadJsonAsync()).RuleCode());
        Assert.Equal((HttpStatusCode.Forbidden, HttpStatusCode.Forbidden), (readerWrite.StatusCode, deniedRead.StatusCode));
    }

    [Fact]
    public async Task Sync_RecordsARunPerProvider_AndTheRunsAreListed()
    {
        var world = await factory.SeedPurchasesWorldAsync("CurSync");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var queued = await client.PostAsJsonAsync($"{Currencies}/rates/sync", new { providers = new[] { "snb", "estv", "snb" } });
        var runs = (await queued.ReadJsonAsync()).GetProperty("data").GetProperty("runs").EnumerateArray().ToList();
        using var listed = await client.GetAtAsync($"{Currencies}/sync-runs");
        using var paged = await client.GetAtAsync($"{Currencies}/sync-runs?per_page=1&page=1");
        using var values = await client.GetAtAsync($"{Currencies}/sync-runs?grid_values=provider");

        Assert.Equal(HttpStatusCode.Accepted, queued.StatusCode);
        Assert.Equal(["snb", "estv"], [.. runs.Select(r => r.GetProperty("provider").GetString()!)]);
        Assert.All(runs, r => Assert.Equal("failed", r.GetProperty("status").GetString()));
        Assert.Equal(2, (await listed.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.OK, paged.StatusCode);
        Assert.Equal(HttpStatusCode.OK, values.StatusCode);
    }

    [Fact]
    public async Task Sync_RefusesUnknownProvidersAndGuardsTheRoutes()
    {
        var world = await factory.SeedPurchasesWorldAsync("CurSyncBad");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var (_, deniedEmail) = await factory.AddMemberAsync(world.Tenant, "CurSyncDenied", TenantRoles.Accountant, "deny:currencies");
        using var denied = await factory.CreateBearerClientAsync(deniedEmail);

        using var unknown = await client.PostAsJsonAsync($"{Currencies}/rates/sync", new { providers = new[] { "fed" } });
        using var types = await client.PostAsJsonAsync($"{Currencies}/rates/sync", new { providers = "ecb" });
        using var readerWrite = await reader.PostAsJsonAsync($"{Currencies}/rates/sync", new { });
        using var deniedRuns = await denied.GetAtAsync($"{Currencies}/sync-runs");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, types.StatusCode);
        Assert.Equal((HttpStatusCode.Forbidden, HttpStatusCode.Forbidden), (readerWrite.StatusCode, deniedRuns.StatusCode));
    }

    [Fact]
    public async Task Exposure_WithoutForeignPositions_IsEmpty_AndRefusesABadDay()
    {
        var world = await factory.SeedPurchasesWorldAsync("CurExposure");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var (_, deniedEmail) = await factory.AddMemberAsync(world.Tenant, "CurExposureDenied", TenantRoles.Accountant, "deny:currencies");
        using var denied = await factory.CreateBearerClientAsync(deniedEmail);

        using var today = await client.GetAtAsync($"{Currencies}/exposure");
        using var dated = await client.GetAtAsync($"{Currencies}/exposure?as_of=2026-03-31");
        using var bad = await client.GetAtAsync($"{Currencies}/exposure?as_of=soon");
        using var forbidden = await denied.GetAtAsync($"{Currencies}/exposure");
        var data = (await dated.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, today.StatusCode);
        Assert.Equal(0, data.GetProperty("items").GetArrayLength());
        (await bad.ReadJsonAsync()).AssertErrors("as_of");
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
    }
}
