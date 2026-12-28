// <copyright file="LiquidityAlertEvaluationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Application.LiquidityPlanning.Alerts;
using FatturaFacile.Domain.LiquidityPlanning;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;
using static FatturaFacile.IntegrationTests.Support.LiquidityForecastTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The evaluation of the early-warning conditions of the liquidity planning.</summary>
/// <param name="factory">The API host.</param>
public sealed class LiquidityAlertEvaluationTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Evaluate = Root + "/alerts/evaluate";
    private const string Alerts = Root + "/alerts";

    [Fact]
    public async Task Evaluation_RaisesTheAlert_NotifiesOnce_AndKeepsTheSameAlertWithinTheCooldown()
    {
        var world = await factory.SeedPurchasesWorldAsync("LpEvalRaise");
        _ = await factory.AddBankBalanceAsync(world.Tenant, 1000m);
        var due = DateOnly.FromDateTime(DateTime.UtcNow).AddDays(10);
        _ = await factory.AddManualItemAsync(world.Tenant, "Machine", "outflow", 5000m, due);
        var foreign = await factory.SeedPurchasesWorldAsync("LpEvalRaiseOther");
        _ = await factory.AddManualItemAsync(foreign.Tenant, "Foreign machine", "outflow", 5000m, due);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var first = await client.PostAsJsonAsync(Evaluate, new { });
        using var second = await client.PostAsJsonAsync(Evaluate, new { });

        Assert.Equal(HttpStatusCode.OK, first.StatusCode);
        var raised = Assert.Single((await first.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(("negative_balance", "critical", "open", "lpApi.alert.negative_balance.title", "lpApi.alert.negative_balance.message"), (raised.LpStr("type"), raised.LpStr("severity"), raised.LpStr("status"), raised.LpStr("title_key"), raised.LpStr("message_key")));
        var values = raised.GetProperty("params");
        Assert.Equal((due.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture), "-4000.00", due.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture), Currency), (values.LpStr("date"), values.LpStr("amount"), values.LpStr("min_date"), values.LpStr("currency")));
        Assert.Equal(JsonValueKind.String, raised.GetProperty("last_notified_at").ValueKind);
        var again = Assert.Single((await second.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal((raised.Id(), raised.LpStr("detected_at"), raised.LpStr("last_notified_at")), (again.Id(), again.LpStr("detected_at"), again.LpStr("last_notified_at")));
        var stored = await factory.InGlobalScopeAsync(ctx => ctx.Set<LiquidityAlert>().IgnoreQueryFilters().Where(a => a.TenantId == world.Tenant).CountAsync());
        Assert.Equal(1, stored);
    }

    [Fact]
    public async Task Evaluation_NotifiesAgain_OnceTheCooldownHasPassed()
    {
        var world = await factory.SeedPurchasesWorldAsync("LpEvalCooldown");
        _ = await factory.AddBankBalanceAsync(world.Tenant, 1000m);
        _ = await factory.AddManualItemAsync(world.Tenant, "Machine", "outflow", 5000m, DateOnly.FromDateTime(DateTime.UtcNow).AddDays(10));
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var first = await client.PostAsJsonAsync(Evaluate, new { });
        var id = Guid.Parse(Assert.Single((await first.ReadJsonAsync()).GetProperty("data").EnumerateArray()).Id());
        var old = DateTime.UtcNow.AddDays(-3);
        _ = await factory.InGlobalScopeAsync(async ctx =>
        {
            var alert = await ctx.Set<LiquidityAlert>().IgnoreQueryFilters().SingleAsync(a => a.Id == id);
            alert.LastNotifiedAt = old;
            return await ctx.SaveChangesAsync();
        });

        using var second = await client.PostAsJsonAsync(Evaluate, new { });

        var again = Assert.Single((await second.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.True(DateTime.Parse(again.LpStr("last_notified_at"), System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.AdjustToUniversal) > old.AddDays(1));
    }

    [Fact]
    public async Task Evaluation_ResolvesTheAlert_WhenTheConditionIsGone()
    {
        var world = await factory.SeedPurchasesWorldAsync("LpEvalResolve");
        _ = await factory.AddBankBalanceAsync(world.Tenant, 1000m);
        var item = await factory.AddManualItemAsync(world.Tenant, "Machine", "outflow", 5000m, DateOnly.FromDateTime(DateTime.UtcNow).AddDays(10));
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var raised = await client.PostAsJsonAsync(Evaluate, new { });
        using var deleted = await client.DeleteAtAsync($"{Root}/manual-items/{item}");

        using var evaluated = await client.PostAsJsonAsync(Evaluate, new { });
        using var resolved = await client.GetAtAsync($"{Alerts}?status=resolved");

        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Empty((await evaluated.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        var row = Assert.Single((await resolved.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(("resolved", JsonValueKind.String), (row.LpStr("status"), row.GetProperty("resolved_at").ValueKind));
        Assert.Equal(Assert.Single((await raised.ReadJsonAsync()).GetProperty("data").EnumerateArray()).Id(), row.Id());
    }

    [Fact]
    public async Task Evaluation_KeepsAnAcknowledgedAlert_WithoutNotifyingAgain()
    {
        var world = await factory.SeedPurchasesWorldAsync("LpEvalAcknowledged");
        _ = await factory.AddBankBalanceAsync(world.Tenant, 1000m);
        _ = await factory.AddManualItemAsync(world.Tenant, "Machine", "outflow", 5000m, DateOnly.FromDateTime(DateTime.UtcNow).AddDays(10));
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var raised = await client.PostAsJsonAsync(Evaluate, new { });
        var alert = Assert.Single((await raised.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        using var acknowledged = await client.PostAsJsonAsync($"{Alerts}/{alert.Id()}/acknowledge", new { });
        _ = await factory.InGlobalScopeAsync(async ctx =>
        {
            var stored = await ctx.Set<LiquidityAlert>().IgnoreQueryFilters().SingleAsync(a => a.Id == Guid.Parse(alert.Id()));
            stored.LastNotifiedAt = DateTime.UtcNow.AddDays(-5);
            return await ctx.SaveChangesAsync();
        });

        using var evaluated = await client.PostAsJsonAsync(Evaluate, new { });

        var kept = Assert.Single((await evaluated.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal((alert.Id(), "acknowledged"), (kept.Id(), kept.LpStr("status")));
        Assert.True(DateTime.Parse(kept.LpStr("last_notified_at"), System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.AdjustToUniversal) < DateTime.UtcNow.AddDays(-4));
    }

    [Fact]
    public async Task Evaluation_RefreshesTheOpenAlertOfTheSameCondition()
    {
        var world = await factory.SeedPurchasesWorldAsync("LpEvalRefresh");
        _ = await factory.AddBankBalanceAsync(world.Tenant, 1000m);
        _ = await factory.AddManualItemAsync(world.Tenant, "Machine", "outflow", 5000m, DateOnly.FromDateTime(DateTime.UtcNow).AddDays(10));
        var fingerprint = new AlertCondition("negative_balance", "negative_balance", "info", "t", "m", new Dictionary<string, string>()).Fingerprint;
        var existing = await factory.InGlobalScopeAsync(async ctx =>
        {
            var alert = new LiquidityAlert { Type = "negative_balance", Severity = "info", Status = LiquidityAlertStatuses.Open, Fingerprint = fingerprint, TitleKey = "old", MessageKey = "old", DetectedAt = DateTime.UtcNow.AddDays(-2), LastNotifiedAt = DateTime.UtcNow.AddHours(-1) };
            alert.AssignTenant(world.Tenant);
            _ = ctx.Set<LiquidityAlert>().Add(alert);
            _ = await ctx.SaveChangesAsync();
            return alert.Id;
        });
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var evaluated = await client.PostAsJsonAsync(Evaluate, new { });

        var refreshed = Assert.Single((await evaluated.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal((existing.ToString("D"), "critical", "lpApi.alert.negative_balance.title"), (refreshed.Id(), refreshed.LpStr("severity"), refreshed.LpStr("title_key")));
    }

    [Fact]
    public async Task Evaluation_RaisesTheCapitalAndLeverageAlerts_FromTheSettings()
    {
        var world = await factory.SeedPurchasesWorldAsync("LpEvalCapital");
        _ = await factory.AddBankBalanceAsync(world.Tenant, 100m);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var saved = await client.PutAsJsonAsync($"{Root}/settings", new
        {
            jurisdiction = "CH",
            share_capital = 100000,
            minimum_liquidity = 0,
            dscr_critical_threshold = 1,
            dscr_warning_threshold = 1.2,
            max_pfn_ebitda = 3.5,
            net_equity_override = 80000,
            ebitda_override = 0,
            alert_cooldown_hours = 24,
            email_alerts_enabled = false,
            notify_emails = new[] { "cfo@example.ch" },
            collection_behavior_days = 0,
            payroll_pay_day = 27,
        });

        using var evaluated = await client.PostAsJsonAsync(Evaluate, new { });

        Assert.Equal(HttpStatusCode.OK, saved.StatusCode);
        var alert = Assert.Single((await evaluated.ReadJsonAsync()).GetProperty("data").EnumerateArray());
        Assert.Equal(("capital_loss", "warning", "lpApi.alert.capital.title", "lpApi.alert.capital.watch"), (alert.LpStr("type"), alert.LpStr("severity"), alert.LpStr("title_key"), alert.LpStr("message_key")));
        Assert.Equal(("CH_CO_725", "80000.00", "100000.00", "50000.00"), (alert.GetProperty("params").LpStr("regime"), alert.GetProperty("params").LpStr("net_equity"), alert.GetProperty("params").LpStr("share_capital"), alert.GetProperty("params").LpStr("half_capital")));
    }

    [Fact]
    public async Task Evaluation_IsRefused_ToAReaderAndToAnyoneWithoutTheModule()
    {
        var world = await factory.SeedPurchasesWorldAsync("LpEvalAccess");
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var readerResponse = await reader.PostAsJsonAsync(Evaluate, new { });
        using var memberResponse = await member.PostAsJsonAsync(Evaluate, new { });

        Assert.Equal(HttpStatusCode.Forbidden, readerResponse.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, memberResponse.StatusCode);
    }

    [Fact]
    public async Task Evaluation_OfAQuietCompany_ReturnsNoAlert()
    {
        var world = await factory.SeedPurchasesWorldAsync("LpEvalQuiet");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var evaluated = await client.PostAsJsonAsync(Evaluate, new { });

        Assert.Equal(HttpStatusCode.OK, evaluated.StatusCode);
        Assert.Empty((await evaluated.ReadJsonAsync()).GetProperty("data").EnumerateArray());
    }
}
