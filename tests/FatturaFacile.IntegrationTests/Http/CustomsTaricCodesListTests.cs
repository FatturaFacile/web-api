// <copyright file="CustomsTaricCodesListTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class CustomsTaricCodesListTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Path = CatalogTestSupport.Root + "/customs-taric-codes";

    private static int _sequence = 1000;

    [Fact]
    public async Task Index_ListsTheMatchingCodesByCode_WithThePaginationMeta()
    {
        using var client = await NewClientAsync();
        var (token, rows) = await SeedAsync(client);

        using var response = await client.GetAtAsync($"{Path}?search={token}");
        var body = await response.ReadJsonAsync();
        var meta = body.GetProperty("meta");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.True(body.GetProperty("success").GetBoolean());
        Assert.Equal(rows.All.Order(StringComparer.Ordinal), body.Strings("code"));
        Assert.Equal(1, meta.GetProperty("current_page").GetInt32());
        Assert.Equal(15, meta.GetProperty("per_page").GetInt32());
        Assert.Equal(4, meta.GetProperty("total").GetInt32());
        Assert.Equal(1, meta.GetProperty("last_page").GetInt32());
        Assert.Equal(1, meta.GetProperty("from").GetInt32());
        Assert.Equal(4, meta.GetProperty("to").GetInt32());
    }

    [Fact]
    public async Task Search_MatchesCodesAndDescriptionsIgnoringCase_AndTreatsWildcardsLiterally()
    {
        using var client = await NewClientAsync();
        var (token, rows) = await SeedAsync(client);

        var byCode = await CodesAsync(client, $"search={rows.Taric}");
        var upper = await CodesAsync(client, $"search={token.ToUpperInvariant()}");
        var percent = await CodesAsync(client, $"search={token}%25");
        var underscore = await CodesAsync(client, $"search={token}%20delta_x");
        var nothing = await CodesAsync(client, $"search={token}-nothing");
        var blank = await CodesAsync(client, $"search=%20%20&filter_like[code]={rows.Plain}");

        Assert.Equal([rows.Taric], byCode);
        Assert.Equal(rows.All.Order(StringComparer.Ordinal), upper);
        Assert.Equal([rows.Inactive], percent);
        Assert.Equal([rows.Last], underscore);
        Assert.Empty(nothing);
        Assert.Contains(rows.Plain, blank);
    }

    [Fact]
    public async Task Filters_NarrowTheListByLevelAndValidity()
    {
        using var client = await NewClientAsync();
        var (token, rows) = await SeedAsync(client);

        var level = await CodesAsync(client, $"search={token}&level=HS6");
        var gridLevel = await CodesAsync(client, $"search={token}&filter[level][]=CN8&filter[level][]=TARIC10");
        var february = await CodesAsync(client, $"search={token}&valid_on=2026-02-01");
        var may = await CodesAsync(client, $"search={token}&valid_on=2026-05-01");
        var ignored = await CodesAsync(client, $"search={token}&valid_on=2026-13-45");
        var like = await CodesAsync(client, $"search={token}&filter_like[code]={rows.Inactive}");

        Assert.Equal(Sorted(rows.Plain, rows.Last), level);
        Assert.Equal(Sorted(rows.Inactive, rows.Taric), gridLevel);
        Assert.Equal(Sorted(rows.Plain, rows.Taric, rows.Last), february);
        Assert.Equal(Sorted(rows.Inactive, rows.Taric, rows.Last), may);
        Assert.Equal(rows.All.Order(StringComparer.Ordinal), ignored);
        Assert.Equal([rows.Inactive], like);
    }

    [Theory]
    [InlineData("1")]
    [InlineData("true")]
    [InlineData("on")]
    [InlineData("yes")]
    [InlineData("YES")]
    public async Task IsActive_TruthyFlagsSelectTheActiveCodes(string flag)
    {
        using var client = await NewClientAsync();
        var (token, rows) = await SeedAsync(client);

        var codes = await CodesAsync(client, $"search={token}&is_active={flag}");

        Assert.Equal(Sorted(rows.Plain, rows.Taric, rows.Last), codes);
    }

    [Theory]
    [InlineData("0")]
    [InlineData("false")]
    [InlineData("off")]
    [InlineData("no")]
    [InlineData("maybe")]
    public async Task IsActive_OtherFlagsSelectTheInactiveCodes(string flag)
    {
        using var client = await NewClientAsync();
        var (token, rows) = await SeedAsync(client);

        var codes = await CodesAsync(client, $"search={token}&is_active={flag}");
        var gridBoolean = await CodesAsync(client, $"search={token}&filter[is_active][]=0");

        Assert.Equal([rows.Inactive], codes);
        Assert.Equal([rows.Inactive], gridBoolean);
    }

    [Fact]
    public async Task Sort_OrdersByTheRequestedColumn_AndIgnoresUnknownOnes()
    {
        using var client = await NewClientAsync();
        var (token, rows) = await SeedAsync(client);

        var descending = await CodesAsync(client, $"search={token}&sort_by=code&sort_dir=desc");
        var ascending = await CodesAsync(client, $"search={token}&sort_by=code&sort_dir=asc");
        var unknown = await CodesAsync(client, $"search={token}&sort_by=nope&sort_dir=desc");
        var byActivity = await CodesAsync(client, $"search={token}&sort_by=is_active&sort_dir=asc");

        Assert.Equal(rows.All.OrderDescending(StringComparer.Ordinal), descending);
        Assert.Equal(rows.All.Order(StringComparer.Ordinal), ascending);
        Assert.Equal(rows.All.Order(StringComparer.Ordinal), unknown);
        Assert.Equal(rows.Inactive, byActivity[0]);
    }

    [Fact]
    public async Task Pagination_SlicesTheResultAndClampsThePageSize()
    {
        using var client = await NewClientAsync();
        var (token, rows) = await SeedAsync(client);

        using var first = await client.GetAtAsync($"{Path}?search={token}&per_page=3");
        using var second = await client.GetAtAsync($"{Path}?search={token}&per_page=3&page=2");
        using var beyond = await client.GetAtAsync($"{Path}?search={token}&per_page=3&page=99");
        using var clampedHigh = await client.GetAtAsync($"{Path}?search={token}&per_page=1000");
        using var fallback = await client.GetAtAsync($"{Path}?search={token}&per_page=0&page=0");
        var firstBody = await first.ReadJsonAsync();
        var secondBody = await second.ReadJsonAsync();
        var beyondBody = await beyond.ReadJsonAsync();
        var fallbackMeta = (await fallback.ReadJsonAsync()).GetProperty("meta");
        var sorted = rows.All.Order(StringComparer.Ordinal).ToArray();

        Assert.Equal(sorted[..3], firstBody.Strings("code"));
        Assert.Equal(sorted[3..], secondBody.Strings("code"));
        Assert.Equal(2, firstBody.GetProperty("meta").GetProperty("last_page").GetInt32());
        Assert.Equal(4, firstBody.GetProperty("meta").GetProperty("total").GetInt32());
        Assert.Equal(4, secondBody.GetProperty("meta").GetProperty("from").GetInt32());
        Assert.Equal(4, secondBody.GetProperty("meta").GetProperty("to").GetInt32());
        Assert.Empty(beyondBody.Strings("code"));
        Assert.Equal(99, beyondBody.GetProperty("meta").GetProperty("current_page").GetInt32());
        Assert.Equal(200, (await clampedHigh.ReadJsonAsync()).GetProperty("meta").GetProperty("per_page").GetInt32());
        Assert.Equal(15, fallbackMeta.GetProperty("per_page").GetInt32());
        Assert.Equal(1, fallbackMeta.GetProperty("current_page").GetInt32());
    }

    [Fact]
    public async Task GridValues_ReturnTheDistinctValuesWithCounts()
    {
        using var client = await NewClientAsync();
        var (token, _) = await SeedAsync(client);

        using var levels = await client.GetAtAsync($"{Path}?search={token}&grid_values=level");
        using var activity = await client.GetAtAsync($"{Path}?search={token}&grid_values=is_active");
        using var unknown = await client.GetAtAsync($"{Path}?search={token}&grid_values=nope");
        var levelBody = await levels.ReadJsonAsync();
        var unknownBody = await unknown.ReadJsonAsync();

        Assert.Equal(HttpStatusCode.OK, levels.StatusCode);
        Assert.Equal("level", levelBody.GetProperty("meta").GetProperty("column").GetString());
        Assert.Equal(new Dictionary<string, int>(StringComparer.Ordinal) { ["CN8"] = 1, ["HS6"] = 2, ["TARIC10"] = 1 }, Counts(levelBody));
        Assert.Equal(new Dictionary<string, int>(StringComparer.Ordinal) { ["1"] = 3, ["0"] = 1 }, Counts(await activity.ReadJsonAsync()));
        Assert.Equal(JsonValueKind.Array, unknownBody.GetProperty("data").ValueKind);
        Assert.Equal(0, unknownBody.GetProperty("data").GetArrayLength());
    }

    private static string[] Sorted(params string[] codes) => [.. codes.Order(StringComparer.Ordinal)];

    private static Dictionary<string, int> Counts(JsonElement body) =>
        body.GetProperty("data").EnumerateArray().ToDictionary(v => v.GetProperty("value").GetString()!, v => v.GetProperty("count").GetInt32(), StringComparer.Ordinal);

    private static string Code(JsonElement row) => row.GetProperty("code").GetString()!;

    private static string NextCode(int length) =>
        "85" + Interlocked.Increment(ref _sequence).ToString("D" + (length - 2).ToString(CultureInfo.InvariantCulture), CultureInfo.InvariantCulture);

    private static async Task<string[]> CodesAsync(HttpClient client, string query)
    {
        using var response = await client.GetAtAsync($"{Path}?{query}&per_page=100");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        return (await response.ReadJsonAsync()).Strings("code");
    }

    private static async Task<(string Token, TaricRows Rows)> SeedAsync(HttpClient client)
    {
        var token = "zq" + Guid.NewGuid().ToString("N")[..10];
        var plain = await client.CreateAsync(Path, new { code = NextCode(6), description = new { en = $"{token} deltaYx" }, valid_from = "2026-01-01", valid_to = "2026-03-31" });
        var inactive = await client.CreateAsync(Path, new { code = NextCode(8), description = new { en = $"{token}% promo" }, is_active = false, valid_from = "2026-04-01" });
        var taric = await client.CreateAsync(Path, new { code = NextCode(10), description = new { it = $"Voce {token.ToUpperInvariant()} gamma" } });
        var last = await client.CreateAsync(Path, new { code = NextCode(6), description = new { en = $"{token} delta_x" } });
        return (token, new TaricRows(Code(plain), Code(inactive), Code(taric), Code(last)));
    }

    private async Task<HttpClient> NewClientAsync()
    {
        var world = await factory.SeedCatalogWorldAsync("TaricList");
        return await factory.CreateBearerClientAsync(world.OwnerEmail);
    }

    private sealed record TaricRows(string Plain, string Inactive, string Taric, string Last)
    {
        public string[] All => [Plain, Inactive, Taric, Last];
    }
}
