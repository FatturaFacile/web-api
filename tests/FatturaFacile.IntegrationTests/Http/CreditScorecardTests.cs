// <copyright file="CreditScorecardTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

/// <summary>The scorecard factors and rating bands of the credit management.</summary>
/// <param name="factory">The API host.</param>
public sealed class CreditScorecardTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Root = "/api/v1/credit-management/scorecard";
    private const string Factors = Root + "/factors";
    private const string Bands = Root + "/bands";

    [Fact]
    public async Task Factors_AreAdded_Changed_Listed_AndDeleted()
    {
        var world = await factory.SeedPurchasesWorldAsync("CmFactors");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var created = await client.PostAsJsonAsync(Factors, new { code = "payment_history", name = "Payment history", source = "manual", weight = 25m, is_active = true, sort_order = 3 });
        var factor = (await created.ReadJsonAsync()).GetProperty("data");
        var path = $"{Factors}/{factor.Id()}";
        using var duplicate = await client.PostAsJsonAsync(Factors, new { code = "payment_history", name = "Again", source = "manual", weight = 10m });
        using var second = await client.PostAsJsonAsync(Factors, new { code = "alpha", name = "Alpha", source = "overdue_ratio", weight = 5m, sort_order = 1 });
        var alpha = (await second.ReadJsonAsync()).GetProperty("data");
        using var listed = await client.GetAtAsync(Factors);
        using var changed = await client.PutAtAsync(path, new { weight = 40m, name = "History" });
        using var sameCode = await client.PutAtAsync(path, new { code = "payment_history", is_active = false });
        using var taken = await client.PutAtAsync(path, new { code = "alpha" });
        using var deleted = await client.DeleteAtAsync(path);
        using var again = await client.DeleteAtAsync(path);
        using var missing = await client.PutAtAsync(path, new { name = "Gone" });
        using var after = await client.GetAtAsync(Factors);
        using var reused = await client.PostAsJsonAsync(Factors, new { code = "payment_history", name = "Back", source = "manual", weight = 1m });

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal(("payment_history", "manual", 25m, true, 3), (Text(factor, "code"), Text(factor, "source"), factor.GetProperty("weight").AsDecimal(), factor.GetProperty("is_active").GetBoolean(), factor.GetProperty("sort_order").GetInt32()));
        Assert.Equal("credit_management_factor_code_taken", (await duplicate.ReadJsonAsync()).RuleCode());
        Assert.Equal("alpha", Text(alpha, "code"));
        Assert.Equal(["alpha", "payment_history"], (await listed.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(f => Text(f, "code")));
        var edited = (await changed.ReadJsonAsync()).GetProperty("data");
        Assert.Equal((40m, "History", "payment_history"), (edited.GetProperty("weight").AsDecimal(), Text(edited, "name"), Text(edited, "code")));
        Assert.False((await sameCode.ReadJsonAsync()).GetProperty("data").GetProperty("is_active").GetBoolean());
        Assert.Equal("credit_management_factor_code_taken", (await taken.ReadJsonAsync()).RuleCode());
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.Equal("credit_management_factor_not_found", (await missing.ReadJsonAsync()).RuleCode());
        Assert.Equal("alpha", Text(Assert.Single((await after.ReadJsonAsync()).GetProperty("data").EnumerateArray()), "code"));
        Assert.Equal(HttpStatusCode.Created, reused.StatusCode);
    }

    [Fact]
    public async Task Factors_RefuseInvalidForms_AndAreReadOnlyForTheRolesWithoutWriteAccess()
    {
        var world = await factory.SeedPurchasesWorldAsync("CmFactorRules");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var sales = await factory.CreateBearerClientAsync(await factory.AddUserWithRoleAsync(world.Tenant, "cm", CreditManagementTestSupport.SalesRole));

        using var empty = await client.PostAsJsonAsync(Factors, new { });
        using var invalid = await client.PostAsJsonAsync(Factors, new { code = "Bad Code", name = "n", source = "x", weight = 0m, sort_order = 70_000 });
        using var wrongTypes = await client.PostAsJsonAsync(Factors, new { code = "ok", name = "n", source = "manual", weight = "heavy", is_active = "maybe" });
        using var cleared = await client.PutAtAsync($"{Factors}/{Guid.NewGuid()}", new { name = (string?)null });
        using var deniedWrite = await reader.PostAsJsonAsync(Factors, new { });
        using var deniedDelete = await sales.DeleteAtAsync($"{Factors}/{Guid.NewGuid()}");
        using var readerList = await reader.GetAtAsync(Factors);
        using var salesList = await sales.GetAtAsync(Bands);

        (await empty.ReadJsonAsync()).AssertErrors("code", "name", "source", "weight");
        (await invalid.ReadJsonAsync()).AssertErrors("code", "source", "weight", "sort_order");
        (await wrongTypes.ReadJsonAsync()).AssertErrors("weight", "is_active");
        (await cleared.ReadJsonAsync()).AssertErrors("name");
        Assert.Equal(HttpStatusCode.Forbidden, deniedWrite.StatusCode);
        Assert.Equal(HttpStatusCode.Forbidden, deniedDelete.StatusCode);
        Assert.Equal(HttpStatusCode.OK, readerList.StatusCode);
        Assert.Equal(HttpStatusCode.OK, salesList.StatusCode);
    }

    [Fact]
    public async Task Bands_AreAdded_Changed_Listed_AndDeleted()
    {
        var world = await factory.SeedPurchasesWorldAsync("CmBands");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var top = await client.PostAsJsonAsync(Bands, Band("A", 80m, 100m));
        var topBand = (await top.ReadJsonAsync()).GetProperty("data");
        var path = $"{Bands}/{topBand.Id()}";
        using var low = await client.PostAsJsonAsync(Bands, Band("B", 0m, 79.99m, "high", 0.25m, 5000m));
        using var listed = await client.GetAtAsync(Bands);
        using var renamed = await client.PutAtAsync(path, new { name = "Best" });
        using var raised = await client.PutAtAsync(path, new { min_score = 85m });
        using var collides = await client.PutAtAsync(path, new { min_score = 70m });
        using var sameCode = await client.PutAtAsync(path, new { code = "B" });
        using var deleted = await client.DeleteAtAsync(path);
        using var again = await client.DeleteAtAsync(path);
        using var missing = await client.PutAtAsync(path, new { name = "Gone" });
        using var after = await client.GetAtAsync(Bands);

        Assert.Equal(HttpStatusCode.Created, top.StatusCode);
        Assert.Equal(("A", 80m, 100m, "low", 1.5m, 50_000m), (Text(topBand, "code"), topBand.GetProperty("min_score").AsDecimal(), topBand.GetProperty("max_score").AsDecimal(), Text(topBand, "risk_level"), topBand.GetProperty("limit_multiplier").AsDecimal(), topBand.GetProperty("limit_ceiling").AsDecimal()));
        Assert.Equal(HttpStatusCode.Created, low.StatusCode);
        Assert.Equal(["B", "A"], (await listed.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(b => Text(b, "code")));
        Assert.Equal("Best", Text((await renamed.ReadJsonAsync()).GetProperty("data"), "name"));
        Assert.Equal(85m, (await raised.ReadJsonAsync()).GetProperty("data").GetProperty("min_score").AsDecimal());
        Assert.Equal("credit_management_band_overlap", (await collides.ReadJsonAsync()).RuleCode());
        Assert.Equal("credit_management_band_code_taken", (await sameCode.ReadJsonAsync()).RuleCode());
        Assert.Equal(HttpStatusCode.NoContent, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.Equal("credit_management_band_not_found", (await missing.ReadJsonAsync()).RuleCode());
        Assert.Equal("B", Text(Assert.Single((await after.ReadJsonAsync()).GetProperty("data").EnumerateArray()), "code"));
    }

    [Fact]
    public async Task Bands_RefuseOverlapsAndInvalidForms()
    {
        var world = await factory.SeedPurchasesWorldAsync("CmBandRules");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        using var first = await client.PostAsJsonAsync(Bands, Band("A", 50m, 100m));

        using var overlap = await client.PostAsJsonAsync(Bands, Band("B", 90m, 95m));
        using var sameCode = await client.PostAsJsonAsync(Bands, Band("A", 0m, 10m));
        using var empty = await client.PostAsJsonAsync(Bands, new { });
        using var reversed = await client.PostAsJsonAsync(Bands, Band("C", 60m, 50m));
        using var invalid = await client.PostAsJsonAsync(Bands, new { code = "TOOLONGCODE1", name = "n", min_score = -1m, max_score = 101m, risk_level = "x", limit_multiplier = 101m, limit_ceiling = -1m });
        using var denied = await reader.PostAsJsonAsync(Bands, Band("D", 0m, 10m));

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal("credit_management_band_overlap", (await overlap.ReadJsonAsync()).RuleCode());
        Assert.Equal("credit_management_band_code_taken", (await sameCode.ReadJsonAsync()).RuleCode());
        (await empty.ReadJsonAsync()).AssertErrors("code", "name", "min_score", "max_score", "risk_level", "limit_multiplier", "limit_ceiling");
        (await reversed.ReadJsonAsync()).AssertErrors("max_score");
        (await invalid.ReadJsonAsync()).AssertErrors("code", "min_score", "max_score", "risk_level", "limit_multiplier", "limit_ceiling");
        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
    }

    [Fact]
    public async Task Defaults_CreateTheScorecardOnce()
    {
        var world = await factory.SeedPurchasesWorldAsync("CmDefaults");
        using var client = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);

        using var denied = await reader.PostEmptyAsync(Root + "/defaults");
        using var created = await client.PostEmptyAsync(Root + "/defaults");
        using var again = await client.PostEmptyAsync(Root + "/defaults");
        using var factors = await client.GetAtAsync(Factors);
        using var bands = await client.GetAtAsync(Bands);

        Assert.Equal(HttpStatusCode.Forbidden, denied.StatusCode);
        var data = (await created.ReadJsonAsync()).GetProperty("data");
        Assert.Equal((HttpStatusCode.Created, 5, 5), (created.StatusCode, data.GetProperty("factors").GetInt32(), data.GetProperty("bands").GetInt32()));
        Assert.Equal("credit_management_scorecard_already_configured", (await again.ReadJsonAsync()).RuleCode());
        var rows = (await factors.ReadJsonAsync()).GetProperty("data").EnumerateArray().ToList();
        Assert.Equal(["overdue_ratio", "max_days_overdue", "limit_utilisation", "relationship_months", "analyst_opinion"], rows.Select(f => Text(f, "code")));
        Assert.Equal(100m, rows.Sum(f => f.GetProperty("weight").AsDecimal()));
        Assert.Equal(["E", "D", "C", "B", "A"], (await bands.ReadJsonAsync()).GetProperty("data").EnumerateArray().Select(b => Text(b, "code")));
    }

    private static object Band(string code, decimal min, decimal max, string risk = "low", decimal multiplier = 1.5m, decimal ceiling = 50_000m) =>
        new { code, name = "Band " + code, min_score = min, max_score = max, risk_level = risk, limit_multiplier = multiplier, limit_ceiling = ceiling };

    private static string Text(JsonElement row, string name) => row.GetProperty(name).GetString()!;
}
