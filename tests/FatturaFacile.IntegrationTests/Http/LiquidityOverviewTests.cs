// <copyright file="LiquidityOverviewTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.LiquidityForecastTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The rolling cash forecast of the liquidity planning: the baseline, the what-if scenario and the indicators.</summary>
/// <param name="factory">The API host.</param>
public sealed class LiquidityOverviewTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private static readonly string Overview = $"{Root}/overview?as_of={AsOf}";

    [Fact]
    public async Task Overview_OfACompanyWithoutRecords_IsAFlatBaseline()
    {
        var world = await factory.SeedPurchasesWorldAsync("LpOverviewEmpty");
        using var client = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var response = await client.GetAtAsync(Overview);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.Equal((AsOf, Currency, "0.00"), (data.LpStr("as_of"), data.LpStr("currency"), data.LpStr("opening_cash")));
        Assert.Empty(data.GetProperty("accounts").EnumerateArray());
        var baseline = data.GetProperty("baseline");
        Assert.Equal(181, baseline.LpPoints("daily").Count);
        Assert.Equal(26, baseline.LpPoints("weekly").Count);
        Assert.Equal(JsonValueKind.Null, baseline.GetProperty("negative_balance").ValueKind);
        Assert.Equal([30, 60, 90, 180], data.GetProperty("horizons").EnumerateArray().Select(h => h.GetProperty("days").GetInt32()));
        Assert.All(data.GetProperty("horizons").EnumerateArray(), h => Assert.Equal(JsonValueKind.Null, h.GetProperty("scenario").ValueKind));
        var indicators = data.GetProperty("indicators");
        Assert.Equal("not_applicable", indicators.GetProperty("baseline").GetProperty("dscr").LpStr("status"));
        Assert.Equal("ok", indicators.GetProperty("baseline").GetProperty("liquidity").LpStr("status"));
        Assert.Equal(JsonValueKind.Null, indicators.GetProperty("scenario").ValueKind);
        Assert.Equal(JsonValueKind.Null, data.GetProperty("scenario").ValueKind);
        Assert.Equal(JsonValueKind.Null, data.GetProperty("scenario_info").ValueKind);
        Assert.Empty(data.GetProperty("alerts").EnumerateArray());
    }

    [Fact]
    public async Task Overview_ProjectsTheCashTheReceivablesAndTheManualItems_OfTheCompanyOnly()
    {
        var world = await SeedForecastAsync("LpOverviewData");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.GetAtAsync(Overview);

        var data = (await response.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("50000.00", data.LpStr("opening_cash"));
        var account = Assert.Single(data.GetProperty("accounts").EnumerateArray());
        Assert.Equal(("Bank", "50000.00", Currency), (account.LpStr("bank_name"), account.LpStr("balance"), account.LpStr("currency")));
        var daily = data.GetProperty("baseline").LpPoints("daily");
        Assert.Equal(("50000.00", "0.00"), (daily[0].LpStr("closing"), daily[0].LpStr("inflows")));
        Assert.Equal(("3000.00", "47000.00", "3000.00"), (daily[5].LpStr("outflows"), daily[5].LpStr("closing"), daily[5].GetProperty("tiers").GetProperty("probable").LpStr("outflows")));
        Assert.Equal(("12000.00", "59000.00", "12000.00"), (daily[10].LpStr("inflows"), daily[10].LpStr("closing"), daily[10].GetProperty("tiers").GetProperty("certain").LpStr("inflows")));
        var thirty = data.GetProperty("horizons")[0].GetProperty("baseline");
        Assert.Equal(("2027-02-09", "12000.00", "3000.00", "9000.00", "59000.00", "47000.00", "2027-01-15"), (thirty.LpStr("until"), thirty.LpStr("inflows"), thirty.LpStr("outflows"), thirty.LpStr("net"), thirty.LpStr("closing_balance"), thirty.LpStr("min_balance"), thirty.LpStr("min_date")));
        var sixty = data.GetProperty("horizons")[1].GetProperty("baseline");
        Assert.Equal(("6000.00", "56000.00"), (sixty.LpStr("outflows"), sixty.LpStr("closing_balance")));
        var week = data.GetProperty("baseline").LpPoints("weekly")[0];
        Assert.Equal(("2027-01-10", "2027-01-16", "47000.00"), (week.LpStr("date"), week.LpStr("week_end"), week.LpStr("closing")));
        var dscr = data.GetProperty("indicators").GetProperty("baseline").GetProperty("dscr");
        Assert.Equal(("-6000.00", "not_applicable"), (dscr.LpStr("operating_cash_flow"), dscr.LpStr("status")));
        Assert.Contains(dscr.GetProperty("lines").EnumerateArray(), l => string.Equals(l.LpStr("kind"), "operating_inflow", StringComparison.Ordinal) && string.Equals(l.LpStr("category"), "receivable", StringComparison.Ordinal) && string.Equals(l.LpStr("amount"), "12000.00", StringComparison.Ordinal));
    }

    [Fact]
    public async Task Overview_AppliesTheAdHocLevers_AsAScenario()
    {
        var world = await SeedForecastAsync("LpOverviewLevers");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.GetAtAsync($"{Overview}&levers[collection_delay_days]=30&levers[collection_delay_share_percent]=100&levers[additional_financing_amount]=1000&levers[additional_financing_date]=2027-01-12&levers[inflow_change_percent]=");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var data = (await response.ReadJsonAsync()).GetProperty("data");
        var scenario = data.GetProperty("scenario").LpPoints("daily");
        Assert.Equal("1000.00", scenario[2].LpStr("inflows"));
        Assert.Equal("0.00", scenario[10].GetProperty("tiers").GetProperty("certain").LpStr("inflows"));
        Assert.Equal("12000.00", scenario[40].GetProperty("tiers").GetProperty("certain").LpStr("inflows"));
        var info = data.GetProperty("scenario_info");
        Assert.Equal(JsonValueKind.Null, info.GetProperty("id").ValueKind);
        Assert.Equal(JsonValueKind.Null, info.GetProperty("name").ValueKind);
        Assert.Equal((30, "1000.00", "2027-01-12"), (info.GetProperty("levers").GetProperty("collection_delay_days").GetInt32(), info.GetProperty("levers").LpStr("additional_financing_amount"), info.GetProperty("levers").LpStr("additional_financing_date")));
        var horizon = data.GetProperty("horizons")[0];
        Assert.Equal("59000.00", horizon.GetProperty("baseline").LpStr("closing_balance"));
        Assert.Equal("48000.00", horizon.GetProperty("scenario").LpStr("closing_balance"));
        Assert.Equal(JsonValueKind.Object, data.GetProperty("indicators").GetProperty("scenario").ValueKind);
    }

    [Fact]
    public async Task Overview_StartsFromASavedScenario_WhichTheAdHocLeversOverride()
    {
        var world = await SeedForecastAsync("LpOverviewSaved");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var created = await client.PostAsJsonAsync($"{Root}/scenarios", new { name = "Slow customers", levers = new { collection_delay_days = 30, collection_delay_share_percent = 100 } });
        var scenarioId = (await created.ReadJsonAsync()).GetProperty("data").Id();

        using var saved = await client.GetAtAsync($"{Overview}&scenario_id={scenarioId}");
        using var overridden = await client.GetAtAsync($"{Overview}&scenario_id={scenarioId}&levers[collection_delay_days]=0");
        using var dotted = await client.GetAtAsync($"{Overview}&levers.outflow_change_percent=10");

        var data = (await saved.ReadJsonAsync()).GetProperty("data");
        var info = data.GetProperty("scenario_info");
        Assert.Equal((scenarioId, "Slow customers"), (info.LpStr("id"), info.LpStr("name")));
        Assert.Equal("12000.00", data.GetProperty("scenario").LpPoints("daily")[40].GetProperty("tiers").GetProperty("certain").LpStr("inflows"));
        var neutral = (await overridden.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(JsonValueKind.Null, neutral.GetProperty("scenario").ValueKind);
        Assert.Equal(JsonValueKind.Null, neutral.GetProperty("scenario_info").ValueKind);
        var tenPercent = (await dotted.ReadJsonAsync()).GetProperty("data");
        Assert.Equal("3300.00", tenPercent.GetProperty("scenario").LpPoints("daily")[5].LpStr("outflows"));
    }

    [Fact]
    public async Task Overview_RaisesTheNegativeBalance_WhenTheCashRunsOut()
    {
        var world = await factory.SeedPurchasesWorldAsync("LpOverviewNegative");
        _ = await factory.AddBankBalanceAsync(world.Tenant, 1000m);
        _ = await factory.AddManualItemAsync(world.Tenant, "Machine", "outflow", 5000m, new DateOnly(2027, 1, 20));
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.GetAtAsync(Overview);

        var data = (await response.ReadJsonAsync()).GetProperty("data");
        var negative = data.GetProperty("baseline").GetProperty("negative_balance");
        Assert.Equal(("2027-01-20", "-4000.00", "2027-01-20"), (negative.LpStr("first_date"), negative.LpStr("min_balance"), negative.LpStr("min_date")));
        var liquidity = data.GetProperty("indicators").GetProperty("baseline").GetProperty("liquidity");
        Assert.Equal(("negative", 10, "2027-01-20", "-4000.00"), (liquidity.LpStr("status"), liquidity.GetProperty("runway_days").GetInt32(), liquidity.LpStr("first_negative_date"), liquidity.LpStr("lowest_balance")));
    }

    [Fact]
    public async Task Overview_ListsTheAlertsThatAreOpenOrAcknowledged()
    {
        var world = await factory.SeedPurchasesWorldAsync("LpOverviewAlerts");
        var open = await SeedAlertAsync(world.Tenant, "open", 1);
        var acknowledged = await SeedAlertAsync(world.Tenant, "acknowledged", 2);
        _ = await SeedAlertAsync(world.Tenant, "resolved", 3);
        _ = await SeedAlertAsync(world.Foreign, "open", 0);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var response = await client.GetAtAsync(Overview);

        var alerts = (await response.ReadJsonAsync()).GetProperty("data").GetProperty("alerts").EnumerateArray().Select(a => Guid.Parse(a.Id())).ToList();
        Assert.Equal([open, acknowledged], alerts);
    }

    [Fact]
    public async Task Overview_IsRefused_WhenTheParametersAreWrong()
    {
        var world = await SeedForecastAsync("LpOverviewRules");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var date = await client.GetAtAsync($"{Root}/overview?as_of=10/01/2027");
        using var locale = await client.GetAtAsync($"{Overview}&locale=xx");
        using var unknown = await client.GetAtAsync($"{Overview}&scenario_id={Guid.NewGuid()}");
        using var notUuid = await client.GetAtAsync($"{Overview}&scenario_id=abc");
        using var range = await client.GetAtAsync($"{Overview}&levers[collection_delay_days]=999&levers[capex_change_percent]=-500&levers[additional_financing_amount]=-1");
        using var text = await client.GetAtAsync($"{Overview}&levers[collection_delay_days]=abc&levers[inflow_change_percent]=abc&levers[additional_financing_date]=tomorrow");
        using var scalar = await client.GetAtAsync($"{Overview}&levers=3");
        using var blank = await client.GetAtAsync($"{Root}/overview?as_of=&locale=&scenario_id=");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, date.StatusCode);
        (await date.ReadJsonAsync()).AssertErrors("as_of");
        (await locale.ReadJsonAsync()).AssertErrors("locale");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, unknown.StatusCode);
        (await unknown.ReadJsonAsync()).AssertErrors("scenario_id");
        (await notUuid.ReadJsonAsync()).AssertErrors("scenario_id");
        (await range.ReadJsonAsync()).AssertErrors("levers.collection_delay_days", "levers.capex_change_percent", "levers.additional_financing_amount");
        (await text.ReadJsonAsync()).AssertErrors("levers.collection_delay_days", "levers.inflow_change_percent", "levers.additional_financing_date");
        (await scalar.ReadJsonAsync()).AssertErrors("levers");
        Assert.Equal(HttpStatusCode.OK, blank.StatusCode);
    }

    [Fact]
    public async Task Overview_IsReadable_ByAReader_AndRefused_ToAnyoneWithoutTheModule()
    {
        var world = await factory.SeedPurchasesWorldAsync("LpOverviewAccess");
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);
        using var anonymous = factory.CreateHttpsClient();

        using var allowed = await reader.GetAtAsync(Overview);
        using var denied = await member.GetAtAsync(Overview);
        using var unauthenticated = await anonymous.GetAtAsync(Overview);

        Assert.Equal(HttpStatusCode.OK, allowed.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(HttpStatusCode.Unauthorized, unauthenticated.StatusCode);
    }

    private async Task<PurchasesWorld> SeedForecastAsync(string label)
    {
        var world = await factory.SeedPurchasesWorldAsync(label);
        var other = await factory.SeedPurchasesWorldAsync(label + "Other");
        _ = await factory.AddBankBalanceAsync(world.Tenant, 50000m);
        var customer = await factory.AddContactAsync(world.Tenant, "Customer SA", country: "CH");
        _ = await factory.AddCustomerInvoiceAsync(world.Tenant, customer, "INV-LP-1", new DateOnly(2026, 12, 20), new DateOnly(2027, 1, 20), 12000m, currency: Currency);
        _ = await factory.AddManualItemAsync(world.Tenant, "Rent", "outflow", 3000m, new DateOnly(2027, 1, 15), "monthly");
        _ = await factory.AddBankBalanceAsync(other.Tenant, 999_999m);
        _ = await factory.AddManualItemAsync(other.Tenant, "Foreign rent", "outflow", 77777m, new DateOnly(2027, 1, 12), "weekly");
        return world;
    }

    private Task<Guid> SeedAlertAsync(Guid tenantId, string status, int daysAgo) =>
        factory.InGlobalScopeAsync(async ctx =>
        {
            var alert = new FatturaFacile.Domain.LiquidityPlanning.LiquidityAlert
            {
                Type = "negative_balance",
                Severity = "critical",
                Status = status,
                Fingerprint = Guid.NewGuid().ToString("N"),
                TitleKey = "lpApi.alert.negative_balance.title",
                MessageKey = "lpApi.alert.negative_balance.message",
                DetectedAt = DateTime.UtcNow.AddDays(-daysAgo),
            };
            alert.AssignTenant(tenantId);
            _ = ctx.Set<FatturaFacile.Domain.LiquidityPlanning.LiquidityAlert>().Add(alert);
            _ = await ctx.SaveChangesAsync();
            return alert.Id;
        });
}
