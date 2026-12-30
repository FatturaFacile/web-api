// <copyright file="CurrencyRatesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The exchange rates of the company: manual rates and their versions, resolution, list, export and guards.</summary>
/// <param name="factory">The API host.</param>
public sealed class CurrencyRatesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/currencies/rates";

    [Fact]
    public async Task ManualRates_AreVersionedListedAndExported()
    {
        var world = await factory.SeedPurchasesWorldAsync("FxRates");
        await factory.ClearExchangeRatesAsync(world.Tenant);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var body = new { @base = "eur", quote = "CHF", rate = 0.95m, valid_on = "2026-03-10" };

        using var first = await client.PostAsJsonAsync(Root, body);
        using var same = await client.PostAsJsonAsync(Root, body);
        using var changed = await client.PostAsJsonAsync(Root, new { @base = "EUR", quote = "CHF", rate = 0.96m, valid_on = "2026-03-10" });
        var stored = (await first.ReadJsonAsync()).GetProperty("data");
        var repeated = (await same.ReadJsonAsync()).GetProperty("data");
        var next = (await changed.ReadJsonAsync()).GetProperty("data");
        using var list = await client.GetAtAsync($"{Root}?base=eur&quote=chf&rate_type=mid&from=2026-03-01&to=2026-03-31");
        using var csv = await client.GetAtAsync($"{Root}/export?from=2026-03-01&to=2026-03-31");
        using var xlsx = await client.GetAtAsync($"{Root}/export?from=2026-03-01&to=2026-03-31&format=xlsx");

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(stored.Id(), repeated.Id());
        Assert.Equal((2, "0.960000"), (next.GetProperty("version").GetInt32(), next.GetProperty("rate").GetString()));
        Assert.Equal(1, (await list.ReadJsonAsync()).GetProperty("data").GetArrayLength());
        Assert.Contains("0.950000", await csv.Content.ReadAsStringAsync(), StringComparison.Ordinal);
        Assert.Equal(HttpStatusCode.OK, xlsx.StatusCode);
    }

    [Fact]
    public async Task Resolve_UsesDirectInverseCrossAndContractRates()
    {
        var world = await factory.SeedPurchasesWorldAsync("FxResolve");
        await factory.ClearExchangeRatesAsync(world.Tenant);
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        await StoreAsync(client, "EUR", "CHF", 0.95m, "mid");
        await StoreAsync(client, "EUR", "USD", 1.10m, "mid");
        await StoreAsync(client, "EUR", "CHF", 0.90m, "contract");

        var direct = await ResolveAsync(client, "base=EUR&quote=CHF&date=2026-03-12");
        var inverse = await ResolveAsync(client, "base=CHF&quote=EUR&date=2026-03-10");
        var cross = await ResolveAsync(client, "base=CHF&quote=USD&date=2026-03-10");
        var contract = await ResolveAsync(client, "base=EUR&quote=CHF&date=2026-12-01&rate_type=contract");
        var identity = await ResolveAsync(client, "base=EUR&quote=EUR&date=2026-03-10");
        using var missing = await client.GetAtAsync($"{Root}/resolve?base=EUR&quote=CHF&date=2026-04-30");

        Assert.Equal(("0.950000", true), (direct.GetProperty("rate").GetString(), direct.GetProperty("is_fallback_date").GetBoolean()));
        Assert.True(inverse.GetProperty("is_derived").GetBoolean());
        Assert.Equal("1.157895", cross.GetProperty("rate").GetString());
        Assert.Equal("0.900000", contract.GetProperty("rate").GetString());
        Assert.Equal("1.000000", identity.GetProperty("rate").GetString());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
    }

    [Fact]
    public async Task Refusals_CoverValidationAndAccess()
    {
        var world = await factory.SeedPurchasesWorldAsync("FxBad");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var empty = await client.PostAsJsonAsync(Root, new { });
        using var same = await client.PostAsJsonAsync(Root, new { @base = "EUR", quote = "eur", rate = 1.0000001m, valid_on = "2026-03-10", rate_type = "contract" });
        using var resolve = await client.GetAtAsync($"{Root}/resolve?base=E&quote=1&date=x&rate_type=bad");
        using var list = await client.GetAtAsync($"{Root}?base=E&from=2026-03-02&to=2026-03-01");
        using var export = await client.GetAtAsync($"{Root}/export?format=pdf");
        using var forbidden = await reader.PostAsJsonAsync(Root, new { });

        (await empty.ReadJsonAsync()).AssertErrors("base", "quote", "rate", "valid_on");
        (await same.ReadJsonAsync()).AssertErrors("quote", "rate", "reason");
        (await resolve.ReadJsonAsync()).AssertErrors("base", "quote", "date", "rate_type");
        (await list.ReadJsonAsync()).AssertErrors("base", "to");
        (await export.ReadJsonAsync()).AssertErrors("from", "to", "format");
        Assert.Equal(HttpStatusCode.Forbidden, forbidden.StatusCode);
    }

    private static async Task StoreAsync(HttpClient client, string from, string to, decimal rate, string type)
    {
        using var response = await client.PostAsJsonAsync(Root, new { @base = from, quote = to, rate, valid_on = "2026-03-10", rate_type = type, reason = "agreed" });
        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
    }

    private static async Task<System.Text.Json.JsonElement> ResolveAsync(HttpClient client, string query)
    {
        using var response = await client.GetAtAsync($"{Root}/resolve?{query}");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.ReadJsonAsync()).GetProperty("data");
    }
}
