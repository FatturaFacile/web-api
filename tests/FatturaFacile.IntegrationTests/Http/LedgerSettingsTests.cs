// <copyright file="LedgerSettingsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.Platform;
using FatturaFacile.Domain.Settings;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using static FatturaFacile.IntegrationTests.Support.LedgerTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class LedgerSettingsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Show_ReturnsTheSwissDefaultsOfATenantThatNeverSavedThem()
    {
        var world = await factory.SeedLedgerWorldAsync("SetShow");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.GetAtAsync(SettingsRoot);
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.False(data.GetProperty("manual_journal_approval_required").GetBoolean());
        Assert.Equal(JsonValueKind.Null, data.GetProperty("manual_journal_approval_threshold").ValueKind);
        Assert.True(data.GetProperty("enforce_swiss_imparity_principle").GetBoolean());
        Assert.Equal("provision", data.GetProperty("unrealised_gain_treatment").GetString());
        var accounts = data.GetProperty("posting_accounts");
        Assert.Equal(20, accounts.EnumerateObject().Count());
        Assert.Equal(JsonValueKind.Null, accounts.GetProperty("receivables").GetProperty("account_id").ValueKind);
    }

    [Fact]
    public async Task Update_BindsAPostingAccountAndThePolicy()
    {
        var world = await factory.SeedLedgerWorldAsync("SetBind");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var receivables = await http.CreateAccountAsync("1100", type: "asset");
        var provision = await http.CreateAccountAsync("2900", type: "liability");

        using var response = await http.PutAsJsonAsync(SettingsRoot, new
        {
            posting_accounts = new { receivables = receivables.Id() },
            manual_journal_approval_required = true,
            manual_journal_approval_threshold = 1500.5,
            fx_unrealised_gain_provision_account_id = provision.Id(),
            enforce_swiss_imparity_principle = false,
            unrealised_gain_treatment = "recognise",
        });
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        var account = data.GetProperty("posting_accounts").GetProperty("receivables");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal((receivables.Id(), "1100", "settings"), (account.GetProperty("account_id").GetString(), account.GetProperty("account_code").GetString(), account.GetProperty("source").GetString()));
        Assert.Equal(("1500.5000", false, "recognise"), (data.GetProperty("manual_journal_approval_threshold").GetString(), data.GetProperty("enforce_swiss_imparity_principle").GetBoolean(), data.GetProperty("unrealised_gain_treatment").GetString()));
        Assert.True(data.GetProperty("manual_journal_approval_required").GetBoolean());
        Assert.Equal(provision.Id(), data.GetProperty("fx_unrealised_gain_provision_account_id").GetString());
    }

    [Fact]
    public async Task Update_ReplacesAndClearsAPostingAccountAndKeepsTheOtherFields()
    {
        var world = await factory.SeedLedgerWorldAsync("SetReplace");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var first = await http.CreateAccountAsync("1100", type: "asset");
        var second = await http.CreateAccountAsync("1101", type: "asset");
        _ = await http.PutAsJsonAsync(SettingsRoot, new { posting_accounts = new { receivables = first.Id() }, manual_journal_approval_required = true });

        using var replaced = await http.PutAsJsonAsync(SettingsRoot, new { posting_accounts = new { receivables = second.Id() } });
        using var cleared = await http.PutAsJsonAsync(SettingsRoot, new { posting_accounts = new { receivables = (string?)null } });
        using var untouched = await http.PutAsJsonAsync(SettingsRoot, new { posting_accounts = (object?)null });
        using var empty = await http.PutAsJsonAsync(SettingsRoot, new { });
        var afterReplace = (await replaced.ReadJsonAsync()).GetProperty("data");
        var afterClear = (await cleared.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(second.Id(), afterReplace.GetProperty("posting_accounts").GetProperty("receivables").GetProperty("account_id").GetString());
        Assert.True(afterReplace.GetProperty("manual_journal_approval_required").GetBoolean());
        Assert.Equal(JsonValueKind.Null, afterClear.GetProperty("posting_accounts").GetProperty("receivables").GetProperty("account_id").ValueKind);
        Assert.Equal(HttpStatusCode.OK, untouched.StatusCode);
        Assert.Equal(HttpStatusCode.OK, empty.StatusCode);
        Assert.True((await empty.ReadJsonAsync()).GetProperty("data").GetProperty("manual_journal_approval_required").GetBoolean());
    }

    [Fact]
    public async Task Update_ClearsTheThresholdAndTheProvisionAccount()
    {
        var world = await factory.SeedLedgerWorldAsync("SetClear");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var provision = await http.CreateAccountAsync("2900", type: "liability");
        _ = await http.PutAsJsonAsync(SettingsRoot, new { manual_journal_approval_threshold = 10, fx_unrealised_gain_provision_account_id = provision.Id() });

        using var response = await http.PutAsJsonAsync(SettingsRoot, new { manual_journal_approval_threshold = (decimal?)null, fx_unrealised_gain_provision_account_id = (string?)null });
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(JsonValueKind.Null, data.GetProperty("manual_journal_approval_threshold").ValueKind);
        Assert.Equal(JsonValueKind.Null, data.GetProperty("fx_unrealised_gain_provision_account_id").ValueKind);
    }

    [Fact]
    public async Task Update_RejectsAnAccountOfAnotherTypeOrTenantWith422()
    {
        var world = await factory.SeedLedgerWorldAsync("SetInvalid");
        var other = await factory.SeedLedgerWorldAsync("SetInvalidOther");
        using var otherHttp = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var foreign = await otherHttp.CreateAccountAsync("1100", type: "asset");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var revenue = await http.CreateAccountAsync("3000", type: "revenue");
        var asset = await http.CreateAccountAsync("1100", type: "asset");

        using var wrongType = await http.PutAsJsonAsync(SettingsRoot, new { posting_accounts = new { receivables = revenue.Id() } });
        using var wrongProvision = await http.PutAsJsonAsync(SettingsRoot, new { fx_unrealised_gain_provision_account_id = asset.Id() });
        using var foreignAccount = await http.PutAsJsonAsync(SettingsRoot, new { posting_accounts = new { receivables = foreign.Id() }, fx_unrealised_gain_provision_account_id = foreign.Id() });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongType.StatusCode);
        Assert.True((await wrongType.ReadJsonAsync()).GetProperty("errors").TryGetProperty("posting_accounts.receivables", out _));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongProvision.StatusCode);
        Assert.True((await wrongProvision.ReadJsonAsync()).GetProperty("errors").TryGetProperty("fx_unrealised_gain_provision_account_id", out _));
        Assert.Equal(HttpStatusCode.UnprocessableEntity, foreignAccount.StatusCode);
        var errors = (await foreignAccount.ReadJsonAsync()).GetProperty("errors");
        Assert.True(errors.TryGetProperty("posting_accounts.receivables", out _));
        Assert.True(errors.TryGetProperty("fx_unrealised_gain_provision_account_id", out _));
    }

    [Fact]
    public async Task Update_RejectsInvalidFieldsWith422()
    {
        var world = await factory.SeedLedgerWorldAsync("SetFields");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var negative = await http.PutAsJsonAsync(SettingsRoot, new { manual_journal_approval_threshold = -1 });
        using var huge = await http.PutAsJsonAsync(SettingsRoot, new { manual_journal_approval_threshold = 100_000_000_000m });
        using var treatment = await http.PutAsJsonAsync(SettingsRoot, new { unrealised_gain_treatment = "defer" });
        using var unknownRole = await http.PutAsJsonAsync(SettingsRoot, new { posting_accounts = new { nonsense = (string?)null } });
        using var notArray = await http.PutAsJsonAsync(SettingsRoot, new { posting_accounts = new[] { 1 } });
        using var nulls = await http.PutAsJsonAsync(SettingsRoot, new { manual_journal_approval_required = (bool?)null, enforce_swiss_imparity_principle = (bool?)null });
        using var wrongTypes = await http.PutAsJsonAsync(SettingsRoot, new { manual_journal_approval_required = "x", manual_journal_approval_threshold = "y", fx_unrealised_gain_provision_account_id = "z", posting_accounts = new { receivables = "nope" } });
        using var unknownAccount = await http.PutAsJsonAsync(SettingsRoot, new { fx_unrealised_gain_provision_account_id = Guid.NewGuid() });

        Assert.All(new[] { negative, huge, treatment, unknownRole, notArray, nulls, wrongTypes, unknownAccount }, r => Assert.Equal(HttpStatusCode.UnprocessableEntity, r.StatusCode));
        Assert.True((await negative.ReadJsonAsync()).GetProperty("errors").TryGetProperty("manual_journal_approval_threshold", out _));
        Assert.True((await huge.ReadJsonAsync()).GetProperty("errors").TryGetProperty("manual_journal_approval_threshold", out _));
        Assert.True((await treatment.ReadJsonAsync()).GetProperty("errors").TryGetProperty("unrealised_gain_treatment", out _));
        Assert.True((await unknownRole.ReadJsonAsync()).GetProperty("errors").TryGetProperty("posting_accounts", out _));
        Assert.True((await notArray.ReadJsonAsync()).GetProperty("errors").TryGetProperty("posting_accounts", out _));
        Assert.Equal(["enforce_swiss_imparity_principle", "manual_journal_approval_required"], (await nulls.ReadJsonAsync()).GetProperty("errors").EnumerateObject().Select(p => p.Name).Order(StringComparer.Ordinal));
        Assert.Equal(4, (await wrongTypes.ReadJsonAsync()).GetProperty("errors").EnumerateObject().Count());
        Assert.True((await unknownAccount.ReadJsonAsync()).GetProperty("errors").TryGetProperty("fx_unrealised_gain_provision_account_id", out _));
    }

    [Fact]
    public async Task Show_FallsBackToTheAccountsOfTheTenantPreferences()
    {
        var world = await factory.SeedLedgerWorldAsync("SetPrefs");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var revenue = await http.CreateAccountAsync("4100", type: "revenue");
        _ = await factory.InGlobalScopeAsync(async ctx =>
        {
            var tenant = await ctx.Set<Tenant>().IgnoreQueryFilters().SingleAsync(t => t.Id == world.Tenant);
            var accounts = JsonSerializer.SerializeToElement(new Dictionary<string, string>(StringComparer.Ordinal) { ["revenue_account_code"] = "4100" });
            _ = tenant.UpdatePreferences(TenantPreferenceGroups.Accounting, new Dictionary<string, JsonElement>(StringComparer.Ordinal) { ["accounts"] = accounts });
            return await ctx.SaveChangesAsync();
        });

        using var response = await http.GetAtAsync(SettingsRoot);
        var sales = (await response.ReadJsonAsync()).GetProperty("data").GetProperty("posting_accounts").GetProperty("sales_revenue");

        Assert.Equal((revenue.Id(), "preferences"), (sales.GetProperty("account_id").GetString(), sales.GetProperty("source").GetString()));
    }

    [Fact]
    public async Task Delete_OfAnAccountThatIsADefaultPostingAccountAnswers409()
    {
        var world = await factory.SeedLedgerWorldAsync("SetProtect");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var receivables = await http.CreateAccountAsync("1100", type: "asset");
        _ = await http.PutAsJsonAsync(SettingsRoot, new { posting_accounts = new { receivables = receivables.Id() } });

        using var blocked = await http.DeleteAtAsync($"{AccountsRoot}/{receivables.Id()}");
        _ = await http.PutAsJsonAsync(SettingsRoot, new { posting_accounts = new { receivables = (string?)null } });
        using var freed = await http.DeleteAtAsync($"{AccountsRoot}/{receivables.Id()}");

        Assert.Equal(HttpStatusCode.Conflict, blocked.StatusCode);
        Assert.Equal(HttpStatusCode.OK, freed.StatusCode);
    }

    [Fact]
    public async Task Settings_OfAnotherTenantAreInvisible()
    {
        var world = await factory.SeedLedgerWorldAsync("SetIsolation");
        var other = await factory.SeedLedgerWorldAsync("SetIsolationOther");
        using var otherHttp = await factory.CreateBearerClientAsync(other.OwnerEmail);
        var foreign = await otherHttp.CreateAccountAsync("1100", type: "asset");
        _ = await otherHttp.PutAsJsonAsync(SettingsRoot, new { posting_accounts = new { receivables = foreign.Id() }, manual_journal_approval_required = true });
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await http.GetAtAsync(SettingsRoot);
        var data = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.False(data.GetProperty("manual_journal_approval_required").GetBoolean());
        Assert.Equal(JsonValueKind.Null, data.GetProperty("posting_accounts").GetProperty("receivables").GetProperty("account_id").ValueKind);
    }

    [Fact]
    public async Task Update_WithAnIdempotencyKey_IsReplayed()
    {
        var world = await factory.SeedLedgerWorldAsync("SetIdem");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var key = "set-" + Guid.NewGuid().ToString("N");
        using var request = new HttpRequestMessage(HttpMethod.Put, SettingsRoot) { Content = JsonContent.Create(new { manual_journal_approval_required = true }) };
        request.Headers.Add("Idempotency-Key", key);
        using var replayRequest = new HttpRequestMessage(HttpMethod.Put, SettingsRoot) { Content = JsonContent.Create(new { manual_journal_approval_required = true }) };
        replayRequest.Headers.Add("Idempotency-Key", key);

        using var first = await http.SendAsync(request);
        using var replay = await http.SendAsync(replayRequest);

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.OK, replay.StatusCode);
        Assert.Equal("true", Assert.Single(replay.Headers.GetValues("Idempotent-Replayed")));
    }

    [Fact]
    public async Task Anonymous_DeniedAndReadOnlyUsers_AreHandledByTheirAccess()
    {
        var world = await factory.SeedLedgerWorldAsync("SetAccess");
        using var anonymous = factory.CreateHttpsClient(handleCookies: false);
        using var denied = await factory.CreateBearerClientAsync(world.DeniedEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var anonymousShow = await anonymous.GetAtAsync(SettingsRoot);
        using var anonymousUpdate = await anonymous.PutAsJsonAsync(SettingsRoot, new { });
        using var deniedShow = await denied.GetAtAsync(SettingsRoot);
        using var deniedUpdate = await denied.PutAsJsonAsync(SettingsRoot, new { });
        using var readerShow = await reader.GetAtAsync(SettingsRoot);
        using var readerUpdate = await reader.PutAsJsonAsync(SettingsRoot, new { manual_journal_approval_required = true });

        Assert.Equal(HttpStatusCode.Unauthorized, anonymousShow.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, anonymousUpdate.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedShow.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedUpdate.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerShow.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, readerUpdate.StatusCode);
    }

    [Fact]
    public async Task CookieSession_WithoutCsrfToken_IsRejectedWith419()
    {
        using var client = factory.CreateHttpsClient();
        _ = await client.LoginWithCookieAsync(ApiFactory.AdminEmail);

        using var response = await client.PutAsJsonAsync(SettingsRoot, new { });

        Assert.Equal(419, (int)response.StatusCode);
    }
}
