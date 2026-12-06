// <copyright file="ProcurementToleranceRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using FatturaFacile.IntegrationTests.Support;
using static FatturaFacile.IntegrationTests.Support.ProcurementMatchingTestSupport;
using static FatturaFacile.IntegrationTests.Support.ProcurementOrdersTestSupport;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class ProcurementToleranceRulesTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    [Fact]
    public async Task Store_CreatesTheRuleWithItsDefaults()
    {
        var world = await factory.SeedProcurementWorldAsync("RuleStore");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var rule = await http.PostForDataAsync(RulesRoot, TenantRule(), HttpStatusCode.Created);

        Assert.Equal("Tenant default", rule.GetProperty("name").GetString());
        Assert.Equal("tenant", rule.GetProperty("scope").GetString());
        Assert.Equal("5.00", rule.GetProperty("price_tolerance_percent").GetString());
        Assert.True(rule.GetProperty("is_active").GetBoolean());
        Assert.Equal(1, await factory.RuleCountAsync(world.Tenant));
    }

    [Fact]
    public async Task Store_AcceptsASupplierRuleWithEveryField()
    {
        var world = await factory.SeedProcurementWorldAsync("RuleSupplier");
        var supplier = await factory.AddSupplierAsync(world.Tenant, "RULE-SUP");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var rule = await http.PostForDataAsync(
            RulesRoot,
            new
            {
                name = "Supplier",
                scope = "supplier",
                supplier_id = supplier,
                match_type = "3_way",
                priority = 5,
                price_tolerance_percent = 2.5,
                price_tolerance_amount = 3,
                quantity_tolerance_percent = 1,
                quantity_tolerance_amount = 0.5,
                currency = "eur",
                is_active = false,
                notes = "Agreed with the supplier",
            },
            HttpStatusCode.Created);

        Assert.Equal(supplier.ToString(), rule.GetProperty("supplier_id").GetString());
        Assert.Equal(5, rule.GetProperty("priority").GetInt32());
        Assert.False(rule.GetProperty("is_active").GetBoolean());
        Assert.Equal("Agreed with the supplier", rule.GetProperty("notes").GetString());
    }

    [Fact]
    public async Task Store_WithInvalidValues_Returns422()
    {
        var world = await factory.SeedProcurementWorldAsync("RuleStore422");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        var empty = await http.PostAsJsonBodyAsync(RulesRoot, new { });
        var supplierWithoutId = await http.PostAsJsonBodyAsync(RulesRoot, new { name = "S", scope = "supplier", price_tolerance_percent = 1, price_tolerance_amount = 1 });
        var categoryWithoutName = await http.PostAsJsonBodyAsync(RulesRoot, new { name = "C", scope = "item_category", price_tolerance_percent = 1, price_tolerance_amount = 1 });
        var tooHigh = await http.PostAsJsonBodyAsync(RulesRoot, TenantRule(percent: 101m));
        var badType = await http.PostAsJsonBodyAsync(RulesRoot, new { name = 5, scope = "tenant", price_tolerance_percent = 1, price_tolerance_amount = 1 });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, empty.StatusCode);
        Assert.Equal(["name", "price_tolerance_amount", "price_tolerance_percent", "scope"], await empty.ErrorKeysAsync());
        Assert.Contains("supplier_id", await supplierWithoutId.ErrorKeysAsync());
        Assert.Contains("item_category", await categoryWithoutName.ErrorKeysAsync());
        Assert.Contains("price_tolerance_percent", await tooHigh.ErrorKeysAsync());
        Assert.Contains("name", await badType.ErrorKeysAsync());
        Assert.Equal(0, await factory.RuleCountAsync(world.Tenant));
    }

    [Fact]
    public async Task Store_WithTheSameIdempotencyKey_CreatesOneRule()
    {
        var world = await factory.SeedProcurementWorldAsync("RuleIdem");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);

        using var first = await http.PostIdempotentAsync(RulesRoot, TenantRule(), "rule-key-1");
        using var second = await http.PostIdempotentAsync(RulesRoot, TenantRule(), "rule-key-1");

        Assert.Equal(HttpStatusCode.Created, first.StatusCode);
        Assert.Equal(HttpStatusCode.Created, second.StatusCode);
        Assert.Equal(1, await factory.RuleCountAsync(world.Tenant));
    }

    [Fact]
    public async Task Index_ListsTheRulesOfTheTenantOnly()
    {
        var world = await factory.SeedProcurementWorldAsync("RuleIndex");
        var foreign = await factory.SeedProcurementWorldAsync("RuleIndexForeign");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreignHttp = await factory.CreateBearerClientAsync(foreign.OwnerEmail);
        _ = await http.PostForDataAsync(RulesRoot, TenantRule("Own"), HttpStatusCode.Created);
        _ = await foreignHttp.PostForDataAsync(RulesRoot, TenantRule("Foreign"), HttpStatusCode.Created);

        var rules = await http.ReadDataAsync(RulesRoot);

        Assert.Equal("Own", Assert.Single(rules.EnumerateArray()).GetProperty("name").GetString());
    }

    [Fact]
    public async Task Update_ReplacesTheRule()
    {
        var world = await factory.SeedProcurementWorldAsync("RuleUpdate");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var rule = await http.PostForDataAsync(RulesRoot, TenantRule(), HttpStatusCode.Created);

        using var response = await http.PutBodyAsync($"{RulesRoot}/{rule.IdOf()}", TenantRule("Renamed", 3m));
        var updated = (await response.ReadJsonAsync()).GetProperty("data");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        Assert.Equal("Renamed", updated.GetProperty("name").GetString());
        Assert.Equal("3.00", updated.GetProperty("price_tolerance_percent").GetString());
    }

    [Fact]
    public async Task Update_WithInvalidValuesOrAnUnknownRule_ReturnsTheErrors()
    {
        var world = await factory.SeedProcurementWorldAsync("RuleUpdate422");
        var foreign = await factory.SeedProcurementWorldAsync("RuleUpdate404");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreignHttp = await factory.CreateBearerClientAsync(foreign.OwnerEmail);
        var rule = await http.PostForDataAsync(RulesRoot, TenantRule(), HttpStatusCode.Created);
        var foreignRule = await foreignHttp.PostForDataAsync(RulesRoot, TenantRule(), HttpStatusCode.Created);

        using var invalid = await http.PutBodyAsync($"{RulesRoot}/{rule.IdOf()}", new { });
        using var unknown = await http.PutBodyAsync($"{RulesRoot}/{Guid.NewGuid()}", TenantRule());
        using var other = await http.PutBodyAsync($"{RulesRoot}/{foreignRule.IdOf()}", TenantRule("Hijack"));

        Assert.Equal(HttpStatusCode.UnprocessableEntity, invalid.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, other.StatusCode);
    }

    [Fact]
    public async Task Destroy_DeletesTheRuleAndHidesIt()
    {
        var world = await factory.SeedProcurementWorldAsync("RuleDelete");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        var rule = await http.PostForDataAsync(RulesRoot, TenantRule(), HttpStatusCode.Created);

        using var deleted = await http.DeleteAtAsync($"{RulesRoot}/{rule.IdOf()}");
        using var again = await http.DeleteAtAsync($"{RulesRoot}/{rule.IdOf()}");
        var rules = await http.ReadDataAsync(RulesRoot);

        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, again.StatusCode);
        Assert.Equal(0, rules.GetArrayLength());
    }

    [Fact]
    public async Task Destroy_OfAnotherTenant_Returns404()
    {
        var world = await factory.SeedProcurementWorldAsync("RuleDelete404");
        var foreign = await factory.SeedProcurementWorldAsync("RuleDelete404Foreign");
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        using var foreignHttp = await factory.CreateBearerClientAsync(foreign.OwnerEmail);
        var foreignRule = await foreignHttp.PostForDataAsync(RulesRoot, TenantRule(), HttpStatusCode.Created);

        using var response = await http.DeleteAtAsync($"{RulesRoot}/{foreignRule.IdOf()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
        Assert.Equal(1, (await foreignHttp.ReadDataAsync(RulesRoot)).GetArrayLength());
    }

    [Fact]
    public async Task ARule_ChangesTheOutcomeOfTheMatching()
    {
        var world = await factory.SeedProcurementWorldAsync("RuleEffect");
        var scenario = await factory.AddMatchScenarioAsync(world.Tenant, invoicePrice: 10.5m);
        using var http = await factory.CreateBearerClientAsync(world.OwnerEmail);
        _ = await http.PostForDataAsync(RulesRoot, TenantRule("Generous", 10m), HttpStatusCode.Created);

        var run = await http.RunMatchAsync(scenario);

        Assert.False(run.GetProperty("is_blocking").GetBoolean());
    }

    private static object TenantRule(string name = "Tenant default", decimal percent = 5m) => new
    {
        name,
        scope = "tenant",
        price_tolerance_percent = percent,
        price_tolerance_amount = 10,
    };
}
