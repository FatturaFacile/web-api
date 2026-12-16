// <copyright file="FxHedgingMarketRatesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.Domain.FxHedging;
using FatturaFacile.Infrastructure.Persistence.Seeding;
using FatturaFacile.IntegrationTests.Support;
using Microsoft.EntityFrameworkCore;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The options, the market rates and the daily fixings of the treasury.</summary>
/// <param name="factory">The API host.</param>
public sealed class FxHedgingMarketRatesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Rates = FxHedgingTestSupport.Root + "/market-rates";

    [Fact]
    public async Task Options_AreListed_ForTheReader_AndRefused_ForAMember()
    {
        var world = await factory.SeedPurchasesWorldAsync("FxOptions");
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        using var listed = await reader.GetAtAsync(FxHedgingTestSupport.Root + "/options");
        using var denied = await member.GetAtAsync(FxHedgingTestSupport.Root + "/options");

        var data = (await listed.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.OK, listed.StatusCode);
        Assert.Equal(["fx_forward_outright", "fx_swap", "fx_option_collar"], Items(data, "instrument_types"));
        Assert.Equal(14, data.GetProperty("account_roles").GetArrayLength());
        Assert.Equal(["CHF", "EUR", "USD", "GBP"], Items(data, "currencies"));
        Assert.Equal((60m, 100m), (data.GetProperty("hedge_policy").GetProperty("min_ratio").AsDecimal(), data.GetProperty("hedge_policy").GetProperty("max_ratio").AsDecimal()));
        Assert.Equal((80m, 125m), (data.GetProperty("effectiveness_corridor").GetProperty("low").AsDecimal(), data.GetProperty("effectiveness_corridor").GetProperty("high").AsDecimal()));
        Assert.Equal(4, data.GetProperty("sensitivity_presets").GetArrayLength());
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
    }

    [Fact]
    public async Task Rates_ListTheBaseline_AndFilterIt_AndTheSeederIsIdempotent()
    {
        var world = await factory.SeedPurchasesWorldAsync("FxRateList");
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var member = await factory.CreateBearerClientAsync(world.MemberEmail);

        _ = await factory.InGlobalScopeAsync(async ctx =>
        {
            await new FxHedgingReferenceSeeder(ctx).SeedAsync(CancellationToken.None);
            return true;
        });
        using var all = await reader.GetAtAsync(Rates + "?per_page=100");
        using var pair = await reader.GetAtAsync(Rates + "?base_currency=eur&quote_currency=chf&per_page=100");
        using var spots = await reader.GetAtAsync(Rates + "?tenor_days=0&per_page=100");
        using var ecb = await reader.GetAtAsync(Rates + "?source=ECB&per_page=100");
        using var before = await reader.GetAtAsync(Rates + "?date=2026-01-01&per_page=100");
        using var unreadable = await reader.GetAtAsync(Rates + "?tenor_days=abc&date=nonsense&per_page=100");
        using var denied = await member.GetAtAsync(Rates);
        var templates = await factory.InGlobalScopeAsync(ctx => ctx.Set<FxAccountTemplate>().IgnoreQueryFilters().CountAsync());

        var rows = (await all.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        Assert.Equal(20, rows.Count);
        Assert.Equal(("EUR", "CHF", 0, "snb", "2026-01-02"), (Text(rows[0], "base_currency"), Text(rows[0], "quote_currency"), rows[0].GetProperty("tenor_days").GetInt32(), Text(rows[0], "source"), Text(rows[0], "rate_date")));
        Assert.Equal((0.935m, false), (rows[0].GetProperty("rate").AsDecimal(), rows[0].GetProperty("is_manual").GetBoolean()));
        Assert.Equal(JsonValueKind.Null, rows[0].GetProperty("tenant_id").ValueKind);
        var thirty = rows.Single(r => Is(r, "base_currency", "EUR") && Is(r, "quote_currency", "CHF") && r.GetProperty("tenor_days").GetInt32() == 30);
        Assert.True(thirty.GetProperty("swap_points").AsDecimal() < 0m);
        Assert.Equal(thirty.GetProperty("rate").AsDecimal() - 0.935m, thirty.GetProperty("swap_points").AsDecimal());
        Assert.Equal(5, (await pair.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(4, (await spots.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(5, (await ecb.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(0, (await before.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(20, (await unreadable.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        Assert.Equal(26, templates);
    }

    [Fact]
    public async Task Rate_IsStored_Replaced_WithItsPoints_AndDeleted()
    {
        var world = await factory.SeedPurchasesWorldAsync("FxRateCrud");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var created = await client.PostAsJsonAsync(Rates, new { rate_date = "2026-02-01", base_currency = "eur", quote_currency = "usd", rate = 1.2m });
        using var replaced = await client.PostAsJsonAsync(Rates, new { rate_date = "2026-02-01", base_currency = "EUR", quote_currency = "USD", rate = 1.25m });
        using var derived = await client.PostAsJsonAsync(Rates, new { rate_date = "2026-02-01", base_currency = "EUR", quote_currency = "USD", rate = 1.3m, tenor_days = 90 });
        using var given = await client.PostAsJsonAsync(Rates, new { rate_date = "2026-02-01", base_currency = "EUR", quote_currency = "USD", rate = 1.35m, tenor_days = 180, swap_points = 0.1m });
        using var noSpot = await client.PostAsJsonAsync(Rates, new { rate_date = "2026-02-01", base_currency = "AUD", quote_currency = "NZD", rate = 1.1m, tenor_days = 30 });
        using var crossed = await client.PostAsJsonAsync(Rates, new { rate_date = "2026-02-01", base_currency = "GBP", quote_currency = "USD", rate = 1.4m, tenor_days = 30 });
        using var own = await client.GetAtAsync($"{Rates}?source=manual&tenor_days=0&per_page=100");

        var first = (await created.ReadJsonAsync()).GetProperty("data");
        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(("EUR", "USD", 1.2m, 0m, 0, "manual", true, world.Tenant.ToString()), (Text(first, "base_currency"), Text(first, "quote_currency"), first.GetProperty("rate").AsDecimal(), first.GetProperty("swap_points").AsDecimal(), first.GetProperty("tenor_days").GetInt32(), Text(first, "source"), first.GetProperty("is_manual").GetBoolean(), Text(first, "tenant_id")));
        Assert.Equal(HttpStatusCode.Created, replaced.StatusCode);
        Assert.Equal(first.Id(), (await replaced.ReadJsonAsync()).GetProperty("data").Id());
        Assert.Equal(0.05m, (await derived.ReadJsonAsync()).GetProperty("data").GetProperty("swap_points").AsDecimal());
        Assert.Equal(0.1m, (await given.ReadJsonAsync()).GetProperty("data").GetProperty("swap_points").AsDecimal());
        Assert.Equal(0m, (await noSpot.ReadJsonAsync()).GetProperty("data").GetProperty("swap_points").AsDecimal());
        Assert.Equal(0.04779874m, (await crossed.ReadJsonAsync()).GetProperty("data").GetProperty("swap_points").AsDecimal());
        var ownRows = (await own.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        var stored = Assert.Single(ownRows);
        Assert.Equal(1.25m, stored.GetProperty("rate").AsDecimal());

        using var baseline = await reader.GetAtAsync($"{Rates}?base_currency=EUR&quote_currency=CHF&tenor_days=0");
        var baselineId = (await baseline.ReadJsonAsync()).GetProperty("data")[0].Id();
        using var readerDelete = await reader.DeleteAtAsync($"{Rates}/{first.Id()}");
        using var baselineDelete = await client.DeleteAtAsync($"{Rates}/{baselineId}");
        using var deleted = await client.DeleteAtAsync($"{Rates}/{first.Id()}");
        using var deletedAgain = await client.DeleteAtAsync($"{Rates}/{first.Id()}");
        using var missing = await client.DeleteAtAsync($"{Rates}/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.Forbidden, readerDelete.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, baselineDelete.StatusCode);
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, deletedAgain.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, missing.StatusCode);
    }

    [Fact]
    public async Task Rate_IsRefused_WhenTheFormIsWrong()
    {
        var world = await factory.SeedPurchasesWorldAsync("FxRateRules");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var empty = await client.PostAsJsonAsync(Rates, new { });
        using var invalid = await client.PostAsJsonAsync(Rates, new { rate_date = "2026-02-01", base_currency = "EU", quote_currency = "E1R", rate = 0m, tenor_days = 4000 });
        using var wrongTypes = await client.PostAsJsonAsync(Rates, new { rate_date = "01/02/2026", base_currency = "EUR", quote_currency = "USD", rate = "high", tenor_days = 1.5m });
        using var sameCurrency = await client.PostAsJsonAsync(Rates, new { rate_date = "2026-02-01", base_currency = "eur", quote_currency = "EUR", rate = 1m });
        using var readerWrites = await reader.PostAsJsonAsync(Rates, new { rate_date = "2026-02-01", base_currency = "EUR", quote_currency = "USD", rate = 1m });

        (await empty.ReadJsonAsync()).AssertErrors("rate_date", "base_currency", "quote_currency", "rate");
        (await invalid.ReadJsonAsync()).AssertErrors("base_currency", "quote_currency", "rate", "tenor_days");
        (await wrongTypes.ReadJsonAsync()).AssertErrors("rate_date", "rate", "tenor_days");
        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(HttpStatusCode.UnprocessableEntity, sameCurrency.StatusCode);
        Assert.Equal("fx_hedging_rate_same_currency", (await sameCurrency.ReadJsonAsync()).GetProperty("code").GetString());
        Assert.Equal(HttpStatusCode.Forbidden, readerWrites.StatusCode);
    }

    [Fact]
    public async Task Fixing_IsImported_FromTheEcbAndTheSnb_AndRefusedWhenWrong()
    {
        var world = await factory.SeedPurchasesWorldAsync("FxRateImport");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var ecb = await client.PostAsJsonAsync(Rates + "/import", new { source = "ecb", rate_date = "2026-03-02", quotes = new Dictionary<string, decimal> { ["usd"] = 1.1m, ["EUR"] = 1m, ["CHF"] = 0.94m } });
        using var snb = await client.PostAsJsonAsync(Rates + "/import", new { source = "snb", rate_date = "2026-03-02", quotes = new Dictionary<string, decimal> { ["USD"] = 0.8m, ["CHF"] = 1m, ["GBP"] = 1.1m } });
        using var again = await client.PostAsJsonAsync(Rates + "/import", new { source = "ecb", rate_date = "2026-03-02", quotes = new Dictionary<string, decimal> { ["USD"] = 1.15m } });
        using var listed = await client.GetAtAsync($"{Rates}?base_currency=EUR&quote_currency=USD&tenor_days=0&per_page=100");

        var ecbRows = (await ecb.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        var snbRows = (await snb.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        Assert.Equal(HttpStatusCode.Created, ecb.StatusCode);
        Assert.Equal([("EUR", "USD", 1.1m, "ecb", false), ("EUR", "CHF", 0.94m, "ecb", false)], ecbRows.Select(r => (Text(r, "base_currency"), Text(r, "quote_currency"), r.GetProperty("rate").AsDecimal(), Text(r, "source"), r.GetProperty("is_manual").GetBoolean())));
        Assert.Equal([("USD", "CHF", 0.8m, "snb"), ("GBP", "CHF", 1.1m, "snb")], snbRows.Select(r => (Text(r, "base_currency"), Text(r, "quote_currency"), r.GetProperty("rate").AsDecimal(), Text(r, "source"))));
        Assert.Equal(HttpStatusCode.Created, again.StatusCode);
        var imported = (await listed.ReadJsonAsync()).GetProperty("data").EnumerateArray().Where(r => Is(r, "rate_date", "2026-03-02")).ToList();
        Assert.Equal(1.15m, Assert.Single(imported).GetProperty("rate").AsDecimal());

        using var empty = await client.PostAsJsonAsync(Rates + "/import", new { });
        using var manual = await client.PostAsJsonAsync(Rates + "/import", new { source = "manual", rate_date = "2026-03-02", quotes = new Dictionary<string, decimal> { ["US"] = 1m, ["GBP"] = 0m } });
        using var noQuotes = await client.PostAsJsonAsync(Rates + "/import", new { source = "ecb", rate_date = "2026-03-02", quotes = new Dictionary<string, decimal>() });
        using var wrongType = await client.PostAsJsonAsync(Rates + "/import", new { source = "ecb", rate_date = "2026-03-02", quotes = new Dictionary<string, string> { ["USD"] = "x" } });
        using var notArray = await client.PostAsJsonAsync(Rates + "/import", new { source = "ecb", rate_date = "2026-03-02", quotes = "x" });
        using var readerImports = await reader.PostAsJsonAsync(Rates + "/import", new { source = "ecb", rate_date = "2026-03-02", quotes = new Dictionary<string, decimal> { ["USD"] = 1m } });

        (await empty.ReadJsonAsync()).AssertErrors("source", "rate_date", "quotes");
        (await manual.ReadJsonAsync()).AssertErrors("source", "quotes.US", "quotes.GBP");
        (await noQuotes.ReadJsonAsync()).AssertErrors("quotes");
        (await wrongType.ReadJsonAsync()).AssertErrors("quotes.USD");
        (await notArray.ReadJsonAsync()).AssertErrors("quotes");
        Assert.Equal(HttpStatusCode.Forbidden, readerImports.StatusCode);
    }

    private static string Text(JsonElement row, string name) => row.GetProperty(name).GetString()!;

    private static bool Is(JsonElement row, string name, string expected) => string.Equals(Text(row, name), expected, StringComparison.Ordinal);

    private static string[] Items(JsonElement data, string name) => [.. data.GetProperty(name).EnumerateArray().Select(e => e.GetString()!)];
}
