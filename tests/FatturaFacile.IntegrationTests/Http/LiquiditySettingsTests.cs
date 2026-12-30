// <copyright file="LiquiditySettingsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The liquidity planning settings of the tenant.</summary>
/// <param name="factory">The API host.</param>
public sealed class LiquiditySettingsTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/liquidity-planning/settings";

    [Fact]
    public async Task Settings_StartWithTheDefaults_AreSavedAndReplaced()
    {
        var world = await factory.SeedItalianPurchasesWorldAsync("LpSettings");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var defaults = await reader.GetAtAsync(Root);
        using var saved = await client.PutAsJsonAsync(Root, FullBody());
        using var shown = await reader.GetAtAsync(Root);
        using var replaced = await client.PutAsJsonAsync(Root, MinimalBody());
        using var afterReplace = await reader.GetAtAsync(Root);

        Assert.Equal(HttpStatusCode.OK, defaults.StatusCode);
        var initial = (await defaults.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("IT", "0.00", "1.00", "1.20", "3.50", 24, 27, true, 0), (Text(initial, "jurisdiction"), Text(initial, "minimum_liquidity"), Text(initial, "dscr_critical_threshold"), Text(initial, "dscr_warning_threshold"), Text(initial, "max_pfn_ebitda"), initial.GetProperty("alert_cooldown_hours").GetInt32(), initial.GetProperty("payroll_pay_day").GetInt32(), initial.GetProperty("email_alerts_enabled").GetBoolean(), initial.GetProperty("notify_emails").GetArrayLength()));
        Assert.Equal(JsonValueKind.Null, initial.GetProperty("share_capital").ValueKind);
        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        var first = (await saved.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("CH", "100000.00", "50000.00", "2500.00", "1.10", "1.50", "4.00", "-1500.25", 12, 5, 25), (Text(first, "jurisdiction"), Text(first, "share_capital"), Text(first, "legal_minimum_capital"), Text(first, "minimum_liquidity"), Text(first, "dscr_critical_threshold"), Text(first, "dscr_warning_threshold"), Text(first, "max_pfn_ebitda"), Text(first, "net_equity_override"), first.GetProperty("alert_cooldown_hours").GetInt32(), first.GetProperty("collection_behavior_days").GetInt32(), first.GetProperty("payroll_pay_day").GetInt32()));
        Assert.Equal(["cfo@example.ch", "owner@example.ch"], first.GetProperty("notify_emails").EnumerateArray().Select(e => e.GetString()));
        Assert.Equal("8000.00", Text(first, "ebitda_override"));
        Assert.Equal("12000.00", Text(first, "payroll_monthly_override"));
        Assert.Equal("3000.00", Text(first, "tax_monthly_estimate"));
        var stored = (await shown.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("CH", Text(stored, "jurisdiction"));
        Assert.False(stored.GetProperty("email_alerts_enabled").GetBoolean());
        Assert.Equal(HttpStatusCode.OK, replaced.StatusCode);
        var again = (await afterReplace.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(("IT", "0.00", 24), (Text(again, "jurisdiction"), Text(again, "minimum_liquidity"), again.GetProperty("alert_cooldown_hours").GetInt32()));
        Assert.Equal(JsonValueKind.Null, again.GetProperty("share_capital").ValueKind);
        Assert.Equal(JsonValueKind.Null, again.GetProperty("ebitda_override").ValueKind);
        Assert.Empty(again.GetProperty("notify_emails").EnumerateArray());
    }

    [Fact]
    public async Task Settings_AreRefused_WhenTheFormIsWrong()
    {
        var world = await factory.SeedItalianPurchasesWorldAsync("LpSettingsRules");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var empty = await client.PutAsJsonAsync(Root, new { });
        using var invalid = await client.PutAsJsonAsync(Root, new
        {
            jurisdiction = "DE",
            share_capital = -1,
            minimum_liquidity = -5,
            dscr_critical_threshold = 2,
            dscr_warning_threshold = 1,
            max_pfn_ebitda = 5000,
            alert_cooldown_hours = 0,
            notify_emails = new[] { "not-an-email" },
            email_alerts_enabled = true,
            collection_behavior_days = 200,
            payroll_pay_day = 31,
            tax_monthly_estimate = -3,
        });
        using var wrongTypes = await client.PutAsJsonAsync(Root, new { jurisdiction = 5, share_capital = "abc", alert_cooldown_hours = "x", email_alerts_enabled = "maybe", notify_emails = new object[] { 4 } });
        using var readerWrites = await reader.PutAsJsonAsync(Root, FullBody());
        using var memberReads = await member.GetAtAsync(Root);

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        (await empty.ReadJsonAsync()).AssertErrors("jurisdiction", "minimum_liquidity", "dscr_critical_threshold", "dscr_warning_threshold", "max_pfn_ebitda", "alert_cooldown_hours", "email_alerts_enabled", "collection_behavior_days", "payroll_pay_day");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        (await invalid.ReadJsonAsync()).AssertErrors("jurisdiction", "share_capital", "minimum_liquidity", "dscr_warning_threshold", "max_pfn_ebitda", "alert_cooldown_hours", "notify_emails.0", "collection_behavior_days", "payroll_pay_day", "tax_monthly_estimate");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, wrongTypes.StatusCode);
        (await wrongTypes.ReadJsonAsync()).AssertErrors("jurisdiction", "share_capital", "alert_cooldown_hours", "email_alerts_enabled", "notify_emails.0");
        Assert.Equal(HttpStatusCode.Forbidden, readerWrites.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, memberReads.StatusCode);
    }

    [Fact]
    public async Task Settings_AreKeptAcrossRetries_WithTheSameIdempotencyKey()
    {
        var world = await factory.SeedItalianPurchasesWorldAsync("LpSettingsRetry");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var first = await Put(client, FullBody(), "lp-settings-1");
        using var second = await Put(client, FullBody(), "lp-settings-1");
        using var shown = await client.GetAtAsync(Root);

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        Assert.Equal(HttpStatusCode.OK, second.StatusCode);
        Assert.Equal("CH", Text((await shown.ReadJsonAsync()).GetProperty("data"), "jurisdiction"));
    }

    private static Task<HttpResponseMessage> Put(HttpClient client, object body, string key)
    {
        var request = new HttpRequestMessage(HttpMethod.Put, Root) { Content = JsonContent.Create(body) };
        request.Headers.Add("Idempotency-Key", key);
        return client.SendAsync(request);
    }

    private static object FullBody() => new
    {
        jurisdiction = "CH",
        share_capital = 100000,
        legal_minimum_capital = 50000,
        minimum_liquidity = 2500,
        dscr_critical_threshold = 1.1,
        dscr_warning_threshold = 1.5,
        max_pfn_ebitda = 4,
        ebitda_override = 8000,
        net_equity_override = -1500.25,
        alert_cooldown_hours = 12,
        notify_emails = new[] { "cfo@example.ch", "owner@example.ch", "cfo@example.ch" },
        email_alerts_enabled = false,
        collection_behavior_days = 5,
        payroll_monthly_override = 12000,
        payroll_pay_day = 25,
        tax_monthly_estimate = 3000,
    };

    private static object MinimalBody() => new
    {
        jurisdiction = "IT",
        minimum_liquidity = 0,
        dscr_critical_threshold = 1,
        dscr_warning_threshold = 1.2,
        max_pfn_ebitda = 3.5,
        alert_cooldown_hours = 24,
        email_alerts_enabled = true,
        collection_behavior_days = 0,
        payroll_pay_day = 27,
    };

    private static string Text(JsonElement row, string name) => row.GetProperty(name).GetString()!;
}
