// <copyright file="SettingsSliceTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Settings.ExchangeRates;
using FatturaFacile.Domain.Enums;
using FatturaFacile.Domain.Platform;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class SettingsSliceTests(SettingsSliceTests.SyncFactory factory) : IClassFixture<SettingsSliceTests.SyncFactory>
{
    private const string Base = "/api/v1/settings";

    [Fact]
    public async Task Quota_IsReadableByAnyMemberAndRequiresAuthentication()
    {
        var world = await SeedAsync(quota: 12.5m);
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(world.DeniedEmail);

        using var unauthenticated = await anonymous.GetAsync(new Uri($"{Base}/document-quota", UriKind.Relative));
        using var response = await client.GetAsync(new Uri($"{Base}/document-quota", UriKind.Relative));
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.True(data.GetProperty("enabled").GetBoolean());
        Assert.Equal("12.5", data.GetProperty("limit").GetString());
        Assert.Equal("0.0", data.GetProperty("used").GetString());
        Assert.Equal("12.5", data.GetProperty("remaining").GetString());
        Assert.Equal(DateTime.UtcNow.Year, data.GetProperty("year").GetInt32());
    }

    [Fact]
    public async Task Quota_WithoutALimit_IsDisabled()
    {
        var world = await SeedAsync();
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(world.OwnerEmail);

        using var response = await client.GetAsync(new Uri($"{Base}/document-quota", UriKind.Relative));
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.False(data.GetProperty("enabled").GetBoolean());
        Assert.Equal(JsonValueKind.Null, data.GetProperty("limit").ValueKind);
        Assert.Equal(JsonValueKind.Null, data.GetProperty("remaining").ValueKind);
    }

    [Fact]
    public async Task Users_ListOnlyTheMembersOfTheActiveTenant()
    {
        var world = await SeedAsync();
        var module = "qa" + Guid.NewGuid().ToString("N")[..8];
        await factory.InGlobalScopeAsync(async ctx =>
        {
            ctx.Add(new ModulePermission(module, ModuleAccessLevel.Write, [TenantRoles.Wildcard]));
            var membership = await ctx.TenantMemberships.SingleAsync(m => m.TenantId == world.Tenant && m.UserId == world.DeniedId);
            membership.Grant("deny:" + module);
            membership.Suspend(DateTime.UtcNow);
            return await ctx.SaveChangesAsync();
        });
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(world.OwnerEmail);

        using var response = await client.GetAsync(new Uri($"{Base}/users", UriKind.Relative));
        var members = (await response.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        var denied = members.Single(m => string.Equals(m.GetProperty("email").GetString(), world.DeniedEmail, StringComparison.Ordinal));

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal(3, members.Count);
        Assert.DoesNotContain(members, m => string.Equals(m.GetProperty("id").GetString(), world.ForeignUser.ToString(), StringComparison.Ordinal));
        Assert.True(denied.GetProperty("suspended").GetBoolean());
        Assert.False(denied.GetProperty("locked").GetBoolean());
        Assert.Equal("blocked", denied.GetProperty("modules").GetProperty(module).GetString());
        Assert.Equal(JsonValueKind.Null, denied.GetProperty("custom_role_id").ValueKind);
        Assert.Equal(0, denied.GetProperty("team_ids").GetArrayLength());
    }

    [Fact]
    public async Task Preferences_StartEmpty_AndAreStoredPerGroup()
    {
        var world = await SeedAsync();
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(world.OwnerEmail);

        using var empty = await client.GetAsync(new Uri($"{Base}/preferences", UriKind.Relative));
        using var update = await client.PutAsJsonAsync($"{Base}/preferences/company", new { city = " Lugano ", unknown = 1 });
        using var after = await client.GetAsync(new Uri($"{Base}/preferences", UriKind.Relative));
        var initial = (await empty.ReadJsonAsync()).GetProperty("data");
        var updated = (await update.ReadJsonAsync()).GetProperty("data");
        var current = (await after.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, empty.StatusCode);
        Assert.Equal(13, initial.EnumerateObject().Count());
        Assert.Equal(JsonValueKind.Array, initial.GetProperty("company").ValueKind);
        Assert.Equal(HttpStatusCode.OK, update.StatusCode);
        Assert.Equal("Lugano", updated.GetProperty("city").GetString());
        Assert.False(updated.TryGetProperty("unknown", out _));
        Assert.Equal("Lugano", current.GetProperty("company").GetProperty("city").GetString());
        Assert.Equal(JsonValueKind.Array, current.GetProperty("email").ValueKind);
    }

    [Fact]
    public async Task Preferences_MergeNestedOptions_AndNullClearsThem()
    {
        var world = await SeedAsync();
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(world.OwnerEmail);

        using var first = await client.PutAsJsonAsync($"{Base}/preferences/accounting", new { accounts = new { bank_account_code = "1020", receivables_account_code = "1100" }, bank_accounts = new Dictionary<string, string> { ["ch93 0076 2011 6238 5295 7"] = "1021" } });
        using var second = await client.PutAsJsonAsync($"{Base}/preferences/accounting", new { accounts = new { receivables_account_code = (string?)null, payables_account_code = "2000" } });
        var data = (await second.ReadJsonAsync()).GetProperty("data");
        var accounts = data.GetProperty("accounts");

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
        Assert.Equal("1020", accounts.GetProperty("bank_account_code").GetString());
        Assert.Equal("2000", accounts.GetProperty("payables_account_code").GetString());
        Assert.False(accounts.TryGetProperty("receivables_account_code", out _));
        Assert.Equal("1021", data.GetProperty("bank_accounts").GetProperty("CH9300762011623852957").GetString());
    }

    [Fact]
    public async Task Preferences_FiscalRegime_IsMirroredAndTheReservedSettingsSurvive()
    {
        var world = await SeedAsync();
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(world.OwnerEmail);
        await factory.InGlobalScopeAsync(async ctx =>
        {
            var tenant = await ctx.Tenants.SingleAsync(t => t.Id == world.Tenant);
            tenant.MergeSettings(JsonElement.Parse("""{ "branding": { "default_theme": "dark" } }""").Deserialize<Dictionary<string, JsonElement>>()!);
            return await ctx.SaveChangesAsync();
        });

        using var update = await client.PutAsJsonAsync($"{Base}/preferences/fiscal", new { regime_fiscale = "RF19" });
        using var tenantShow = await client.GetAsync(new Uri($"{Base}/tenant", UriKind.Relative));
        var settings = (await tenantShow.ReadJsonAsync()).GetProperty("data").GetProperty("settings");

        Assert.Equal(HttpStatusCode.OK, update.StatusCode);
        Assert.Equal("RF19", settings.GetProperty("regime_fiscale").GetString());
        Assert.Equal("dark", settings.GetProperty("branding").GetProperty("default_theme").GetString());
        Assert.Equal("RF19", settings.GetProperty("preferences").GetProperty("fiscal").GetProperty("regime_fiscale").GetString());
    }

    [Fact]
    public async Task Preferences_InvalidOptions_ReturnEveryError()
    {
        var world = await SeedAsync();
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(world.OwnerEmail);

        using var response = await client.PutAsJsonAsync($"{Base}/preferences/fiscal", new { regime_fiscale = "RF03", default_fund = new { percent = 4 }, stamp_duty_charge_mode = "both" });
        var errors = (await response.ReadJsonAsync()).GetProperty("errors");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
        Assert.True(errors.TryGetProperty("regime_fiscale", out _));
        Assert.True(errors.TryGetProperty("default_fund.type", out _));
        Assert.True(errors.TryGetProperty("stamp_duty_charge_mode", out _));
    }

    [Fact]
    public async Task Preferences_UnknownGroup_IsNotFound()
    {
        var world = await SeedAsync();
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(world.OwnerEmail);

        using var response = await client.PutAsJsonAsync($"{Base}/preferences/nope", new { a = 1 });

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal("unknown_preference_group", (await response.ReadJsonAsync()).GetProperty("code").GetString());
    }

    [Fact]
    public async Task Preferences_Tenants_AreIsolated()
    {
        var world = await SeedAsync();
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(world.OwnerEmail);

        using var update = await client.PutAsJsonAsync($"{Base}/preferences/company", new { city = "Mine" });
        var foreign = await factory.InGlobalScopeAsync(ctx => ctx.Tenants.SingleAsync(t => t.Id == world.Foreign));

        Assert.Equal(HttpStatusCode.OK, update.StatusCode);
        Assert.Null(foreign.Settings);
    }

    [Fact]
    public async Task Preferences_Authorization_RequiresWriteAccessToTheSystemModule()
    {
        var world = await SeedAsync();
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var denied = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(world.DeniedEmail);
        using var reader = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(world.ReaderEmail);

        using var unauthenticated = await anonymous.PutAsJsonAsync($"{Base}/preferences/company", new { city = "x" });
        using var deniedPut = await denied.PutAsJsonAsync($"{Base}/preferences/company", new { city = "x" });
        using var readerPut = await reader.PutAsJsonAsync($"{Base}/preferences/company", new { city = "x" });
        using var deniedGet = await denied.GetAsync(new Uri($"{Base}/preferences", UriKind.Relative));
        using var readerGet = await reader.GetAsync(new Uri($"{Base}/preferences", UriKind.Relative));

        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedPut.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerPut.StatusCode);
        Assert.Equal(HttpStatusCode.OK, deniedGet.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerGet.StatusCode);
    }

    [Fact]
    public async Task Preferences_CookieSession_WithoutCsrfToken_IsRejectedWith419()
    {
        using var client = factory.CreateHttpsClient();
        var token = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);

        using var withoutToken = await client.PutAsJsonAsync($"{Base}/preferences/labels", new { default_preset = "A4" });
        using var request = new HttpRequestMessage(HttpMethod.Put, $"{Base}/preferences/labels") { Content = JsonContent.Create(new { default_preset = "A4" }) };
        request.Headers.Add(ApiClientExtensions.XsrfHeader, token);
        using var withToken = await client.SendAsync(request);

        Assert.Equal(419, (int)withoutToken.StatusCode);
        Assert.Equal(HttpStatusCode.OK, withToken.StatusCode);
    }

    [Fact]
    public async Task Sync_StoresTheQuotesOnce_AndTheReplayIsServedFromTheKey()
    {
        factory.Provider.Quotes = [new ExchangeRateQuote("EUR", "CHF", 0.93m), new ExchangeRateQuote("EUR", "USD", 1.08m)];
        factory.Provider.Calls = 0;
        using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(ApiFactory.AdminEmail);
        var key = Guid.NewGuid().ToString("N");

        using var first = await PostSyncAsync(client, key);
        using var replay = await PostSyncAsync(client, key);
        using var another = await PostSyncAsync(client, Guid.NewGuid().ToString("N"));
        var data = (await first.ReadJsonAsync()).GetProperty("data");
        var stored = await factory.InGlobalScopeAsync(ctx => ctx.ExchangeRates.IgnoreQueryFilters().Where(r => r.Target == "CHF" || r.Target == "USD").ToListAsync());

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(DateTime.UtcNow.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture), data.GetProperty("effective_date").GetString());
        Assert.Equal(2, data.GetProperty("synced_pairs").GetInt32());
        Assert.Equal("true", replay.Headers.GetValues("Idempotent-Replayed").Single());
        Assert.Equal(HttpStatusCode.OK, another.StatusCode);
        Assert.Equal(2, factory.Provider.Calls);
        Assert.Equal(2, stored.Count);
    }

    [Fact]
    public async Task Sync_RequiresAPlatformAdminWithWriteAccessToTheSystemModule()
    {
        var world = await SeedAsync();
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var owner = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(world.OwnerEmail);

        using var unauthenticated = await anonymous.PostAsJsonAsync($"{Base}/exchange-rates/sync", new { });
        using var forbidden = await owner.PostAsJsonAsync($"{Base}/exchange-rates/sync", new { });

        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
    }

    [Fact]
    public async Task Sync_WhenTheFeedIsDown_ReturnsABadGateway()
    {
        factory.Provider.Failure = new UpstreamFailureException("exchange_rate_feed_unavailable", "Exchange-rate feed unavailable: down.");
        try
        {
            using var client = await factory.CreateHttpsClient(handleCookies: false).AuthorizeAsync(ApiFactory.AdminEmail);

            using var response = await PostSyncAsync(client, Guid.NewGuid().ToString("N"));

            Assert.Equal(HttpStatusCode.BadGateway, response.StatusCode);
            Assert.Equal("exchange_rate_feed_unavailable", (await response.ReadJsonAsync()).GetProperty("code").GetString());
        }
        finally
        {
            factory.Provider.Failure = null;
        }
    }

    private static Task<HttpResponseMessage> PostSyncAsync(HttpClient client, string key)
    {
        var request = new HttpRequestMessage(HttpMethod.Post, $"{Base}/exchange-rates/sync") { Content = JsonContent.Create(new { }) };
        request.Headers.Add("Idempotency-Key", key);
        return client.SendAsync(request);
    }

    private Task<World> SeedAsync(decimal? quota = null)
    {
        var suffix = Guid.NewGuid().ToString("N")[..8];
        return factory.InGlobalScopeAsync(async ctx =>
        {
            var tenant = await TestData.AddTenantAsync(ctx, "Slice " + suffix);
            var foreign = await TestData.AddTenantAsync(ctx, "Foreign slice " + suffix);
            if (quota is not null)
            {
                tenant.ChangeDocumentQuotaPoints(quota);
                _ = await ctx.SaveChangesAsync();
            }

            var owner = await TestData.AddUserAsync(ctx, $"slice-owner-{suffix}@api.test", activeTenantId: tenant.Id);
            var denied = await TestData.AddUserAsync(ctx, $"slice-denied-{suffix}@api.test", activeTenantId: tenant.Id);
            var reader = await TestData.AddUserAsync(ctx, $"slice-reader-{suffix}@api.test", activeTenantId: tenant.Id);
            var stranger = await TestData.AddUserAsync(ctx, $"slice-stranger-{suffix}@api.test", activeTenantId: foreign.Id);
            await TestData.AddMembershipAsync(ctx, tenant.Id, owner.Id, TenantRoles.Owner);
            await TestData.AddMembershipAsync(ctx, tenant.Id, denied.Id, TenantRoles.Member, "deny:system");
            await TestData.AddMembershipAsync(ctx, tenant.Id, reader.Id, TenantRoles.AccountantReadonly);
            await TestData.AddMembershipAsync(ctx, foreign.Id, stranger.Id, TenantRoles.Owner);
            return new World(tenant.Id, foreign.Id, owner.Email!, denied.Email!, denied.Id, reader.Email!, stranger.Id);
        });
    }

    private sealed record World(Guid Tenant, Guid Foreign, string OwnerEmail, string DeniedEmail, Guid DeniedId, string ReaderEmail, Guid ForeignUser);

    public sealed class SyncFactory : ApiFactory
    {
        public FakeProvider Provider { get; } = new();

        protected override void ConfigureWebHost(IWebHostBuilder builder)
        {
            ArgumentNullException.ThrowIfNull(builder);
            base.ConfigureWebHost(builder);
            _ = builder.ConfigureTestServices(services => services.AddSingleton<IExchangeRateProvider>(Provider));
        }
    }

    public sealed class FakeProvider : IExchangeRateProvider
    {
        public IReadOnlyList<ExchangeRateQuote> Quotes { get; set; } = [];

        public UpstreamFailureException? Failure { get; set; }

        public int Calls { get; set; }

        public Task<IReadOnlyList<ExchangeRateQuote>> GetRatesAsync(CancellationToken cancellationToken)
        {
            Calls++;
            return Failure is null ? Task.FromResult(Quotes) : Task.FromException<IReadOnlyList<ExchangeRateQuote>>(Failure);
        }
    }
}
