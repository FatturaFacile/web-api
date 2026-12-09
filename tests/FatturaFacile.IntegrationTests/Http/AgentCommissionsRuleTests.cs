// <copyright file="AgentCommissionsRuleTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Net;
using System.Text.Json;
using FatturaFacile.IntegrationTests.Support;

namespace FatturaFacile.IntegrationTests.Http;

public sealed class AgentCommissionsRuleTests(ApiFactory factory) : IClassFixture<ApiFactory>
{
    private const string Rules = AgentCommissionsTestSupport.Root + "/rules";

    private const string Zones = AgentCommissionsTestSupport.Root + "/zones";

    [Fact]
    public async Task ARuleIsCreatedWithItsReferencesAndTiers_ChangedListedAndDeleted()
    {
        var world = await factory.SeedAgentCommissionsWorldAsync("RuleFlow");
        using var sales = await factory.CreateBearerClientAsync(world.SalesEmail);
        using var reader = await factory.CreateBearerClientAsync(world.ReaderEmail);
        var agent = await sales.CreateAgentAsync(world.Anna);
        var zone = await sales.CreateAsync(Zones, new { code = "CH", name = "Switzerland", country = "CH" });
        var customer = await sales.CreateCustomerAsync();

        using var created = await sales.PostAsJsonAsync(Rules, new
        {
            agent_profile_id = agent.Id(),
            name = "Tiered",
            rate_type = "percentage",
            product_category_id = world.Category,
            customer_id = customer,
            zone_id = zone.Id(),
            priority = 10,
            valid_from = "2026-01-01",
            tiers = new object[]
            {
                new { threshold_from = 1000, threshold_to = (object?)null, rate = 5 },
                new { threshold_from = 0, threshold_to = 1000, rate = 3 },
            },
        });
        var rule = (await created.ReadJsonAsync()).GetProperty("data");
        var path = $"{Rules}/{rule.Id()}";
        var flat = await sales.CreateRuleAsync("General", ("priority", 50), ("rate", 4.5));
        var fixedRule = await sales.CreateRuleAsync("Fixed", ("rate_type", "fixed"), ("fixed_amount", 10.555), ("rate", null));
        var listed = await (await reader.GetAtAsync(Rules)).ReadJsonAsync();
        var mine = await (await reader.GetAtAsync($"{Rules}?agent_profile_id={agent.Id()}")).ReadJsonAsync();
        var unknownAgent = await (await reader.GetAtAsync($"{Rules}?agent_profile_id=not-a-uuid")).ReadJsonAsync();
        using var replaced = await sales.PutAsJsonAsync(path, new { priority = 5, tiers = new[] { new { threshold_from = 0, threshold_to = (int?)null, rate = 2 } } });
        using var cleared = await sales.PutAsJsonAsync(path, new { tiers = (object?)null, rate = 7, valid_from = (string?)null, zone_id = (Guid?)null, accrual_basis = "collected" });
        using var deleted = await sales.DeleteAtAsync(path);
        using var deletedAgain = await sales.DeleteAtAsync(path);
        using var missingUpdate = await sales.PutAsJsonAsync($"{Rules}/{Guid.CreateVersion7()}", new { priority = 2 });

        Assert.Equal(HttpStatusCode.Created, created.StatusCode);
        Assert.Equal("CH", rule.GetProperty("zone").GetProperty("code").GetString());
        Assert.Equal("0.0000", rule.GetProperty("rate").GetString());
        Assert.Equal(["0.00", "1000.00"], rule.GetProperty("tiers").EnumerateArray().Select(t => t.GetProperty("threshold_from").GetString()));
        Assert.Equal(["3.0000", "5.0000"], rule.GetProperty("tiers").EnumerateArray().Select(t => t.GetProperty("rate").GetString()));
        Assert.Equal(JsonValueKind.Null, rule.GetProperty("tiers")[1].GetProperty("threshold_to").ValueKind);
        Assert.Equal("4.5000", flat.GetProperty("rate").GetString());
        Assert.Equal(50, flat.GetProperty("priority").GetInt32());
        Assert.Equal("10.56", fixedRule.GetProperty("fixed_amount").GetString());
        Assert.Equal("0.0000", fixedRule.GetProperty("rate").GetString());
        Assert.Equal([rule.Id(), flat.Id(), fixedRule.Id()], listed.Ids());
        Assert.Equal([rule.Id()], mine.Ids());
        Assert.Empty(unknownAgent.Ids());
        Assert.Equal(["2.0000"], (await replaced.ReadJsonAsync()).GetProperty("data").GetProperty("tiers").EnumerateArray().Select(t => t.GetProperty("rate").GetString()));
        var clearedRule = (await cleared.ReadJsonAsync()).GetProperty("data");
        Assert.Empty(clearedRule.GetProperty("tiers").EnumerateArray());
        Assert.Equal("7.0000", clearedRule.GetProperty("rate").GetString());
        Assert.Equal(JsonValueKind.Null, clearedRule.GetProperty("valid_from").ValueKind);
        Assert.Equal(JsonValueKind.Null, clearedRule.GetProperty("zone_id").ValueKind);
        Assert.Equal("collected", clearedRule.GetProperty("accrual_basis").GetString());
        Assert.Equal(HttpStatusCode.OK, deleted.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, deletedAgain.StatusCode);
        Assert.Equal("agent_commissions_rule_not_found", await deletedAgain.ProblemCodeAsync());
        Assert.Equal(HttpStatusCode.NotFound, missingUpdate.StatusCode);
    }

    [Fact]
    public async Task ARuleNeedsARate_AndItsTiersMustBeContiguous()
    {
        var world = await factory.SeedAgentCommissionsWorldAsync("RuleRate");
        using var sales = await factory.CreateBearerClientAsync(world.SalesEmail);
        var flat = await sales.CreateRuleAsync("Flat");
        var flatPath = $"{Rules}/{flat.Id()}";

        using var noRate = await sales.PostAsJsonAsync(Rules, new { name = "NoRate", rate_type = "percentage" });
        using var noAmount = await sales.PostAsJsonAsync(Rules, new { name = "Fixed", rate_type = "fixed" });
        using var badStart = await sales.PostAsJsonAsync(Rules, new { name = "Bad", rate_type = "percentage", tiers = new[] { new { threshold_from = 5, threshold_to = (int?)null, rate = 5 } } });
        using var gap = await sales.PostAsJsonAsync(Rules, new
        {
            name = "Gap",
            rate_type = "percentage",
            tiers = new[] { new { threshold_from = 0, threshold_to = (int?)10, rate = 5 }, new { threshold_from = 20, threshold_to = (int?)null, rate = 6 } },
        });
        using var toFixed = await sales.PutAsJsonAsync(flatPath, new { rate_type = "fixed" });
        using var nullRate = await sales.PutAsJsonAsync(flatPath, new { rate = (int?)null });
        using var fixedNow = await sales.PutAsJsonAsync(flatPath, new { rate_type = "fixed", fixed_amount = 9 });

        Assert.Equal("rate_required", await noRate.ProblemCodeAsync());
        Assert.Equal("rate_required", await noAmount.ProblemCodeAsync());
        Assert.Equal("invalid_tiers", await badStart.ProblemCodeAsync());
        Assert.Equal("invalid_tiers", await gap.ProblemCodeAsync());
        Assert.Equal(HttpStatusCode.UnprocessableEntity, toFixed.StatusCode);
        Assert.Equal("rate_required", await toFixed.ProblemCodeAsync());
        Assert.Equal("rate_required", await nullRate.ProblemCodeAsync());
        Assert.Equal(HttpStatusCode.OK, fixedNow.StatusCode);
        Assert.Equal("fixed", (await fixedNow.ReadJsonAsync()).GetProperty("data").GetProperty("rate_type").GetString());
    }

    [Fact]
    public async Task TheReferencesOfARuleMustBelongToTheCompany()
    {
        var world = await factory.SeedAgentCommissionsWorldAsync("RuleReferences");
        using var sales = await factory.CreateBearerClientAsync(world.SalesEmail);
        using var foreign = await factory.CreateBearerClientAsync(world.ForeignOwnerEmail);
        var foreignAgent = await foreign.CreateAgentAsync(world.ForeignRepresentative);
        var foreignZone = await foreign.CreateAsync(Zones, new { code = "F", name = "Foreign" });
        var foreignCustomer = await foreign.CreateCustomerAsync();

        using var agent = await sales.PostAsJsonAsync(Rules, new { name = "x", rate_type = "fixed", fixed_amount = 1, agent_profile_id = foreignAgent.Id() });
        using var zone = await sales.PostAsJsonAsync(Rules, new { name = "x", rate_type = "fixed", fixed_amount = 1, zone_id = foreignZone.Id() });
        using var customer = await sales.PostAsJsonAsync(Rules, new { name = "x", rate_type = "fixed", fixed_amount = 1, customer_id = foreignCustomer });
        using var category = await sales.PostAsJsonAsync(Rules, new { name = "x", rate_type = "fixed", fixed_amount = 1, product_category_id = Guid.CreateVersion7() });
        var own = await sales.CreateRuleAsync("Own");
        using var update = await sales.PutAsJsonAsync($"{Rules}/{own.Id()}", new { zone_id = foreignZone.Id() });

        Assert.Equal("agent_commissions_rule_agent_invalid", await agent.ProblemCodeAsync());
        Assert.True((await agent.ReadJsonAsync()).HasError("agent_profile_id"));
        Assert.Equal("agent_commissions_zone_invalid", await zone.ProblemCodeAsync());
        Assert.Equal("agent_commissions_customer_invalid", await customer.ProblemCodeAsync());
        Assert.Equal("agent_commissions_category_invalid", await category.ProblemCodeAsync());
        Assert.Equal("agent_commissions_zone_invalid", await update.ProblemCodeAsync());
    }

    [Fact]
    public async Task TheRulesOfACompanyAreInvisibleToTheOthers()
    {
        var world = await factory.SeedAgentCommissionsWorldAsync("RuleTenancy");
        using var sales = await factory.CreateBearerClientAsync(world.SalesEmail);
        using var foreign = await factory.CreateBearerClientAsync(world.ForeignOwnerEmail);
        var rule = await sales.CreateRuleAsync("Mine");
        var path = $"{Rules}/{rule.Id()}";

        var theirs = await (await foreign.GetAtAsync(Rules)).ReadJsonAsync();
        using var update = await foreign.PutAsJsonAsync(path, new { priority = 2 });
        using var delete = await foreign.DeleteAtAsync(path);

        Assert.Empty(theirs.Ids());
        Assert.Equal(HttpStatusCode.NotFound, update.StatusCode);
        Assert.Equal(HttpStatusCode.NotFound, delete.StatusCode);
    }

    [Fact]
    public async Task Resolve_PicksTheWinningRule_OrTheFallbackRate()
    {
        var world = await factory.SeedAgentCommissionsWorldAsync("RuleResolve");
        using var sales = await factory.CreateBearerClientAsync(world.SalesEmail);
        var agent = await sales.CreateAgentAsync(world.Anna);
        var other = await sales.CreateAgentAsync(world.Bruno, ("default_rate", 2.5));
        var plain = await sales.CreateAgentAsync(world.Carla);
        var zone = await sales.CreateAsync(Zones, new { code = "CH", name = "Switzerland", country = "CH" });
        var customer = await sales.CreateCustomerAsync();
        var specific = await sales.CreateRuleAsync("Specific", ("agent_profile_id", agent.Id()), ("customer_id", customer), ("zone_id", zone.Id()), ("priority", 10));
        _ = await sales.CreateRuleAsync("General", ("agent_profile_id", agent.Id()), ("priority", 50));
        _ = await sales.CreateRuleAsync("Future", ("agent_profile_id", other.Id()), ("valid_from", "2999-01-01"));
        var path = $"{Rules}/resolve";

        var won = (await (await sales.GetAtAsync($"{path}?agent_profile_id={agent.Id()}&customer_id={customer}&date=2026-03-01")).ReadJsonAsync()).GetProperty("data");
        var general = (await (await sales.GetAtAsync($"{path}?agent_profile_id={agent.Id()}")).ReadJsonAsync()).GetProperty("data");
        var fallback = (await (await sales.GetAtAsync($"{path}?agent_profile_id={other.Id()}")).ReadJsonAsync()).GetProperty("data");
        var future = (await (await sales.GetAtAsync($"{path}?agent_profile_id={other.Id()}&date=2999-06-01")).ReadJsonAsync()).GetProperty("data");
        var inherited = (await (await sales.GetAtAsync($"{path}?agent_profile_id={plain.Id()}")).ReadJsonAsync()).GetProperty("data");

        Assert.Equal(specific.Id(), won.GetProperty("rule").Id());
        Assert.Equal(JsonValueKind.Null, won.GetProperty("fallback_rate").ValueKind);
        Assert.Equal([zone.Id()], won.GetProperty("zone_ids").EnumerateArray().Select(z => z.GetString()));
        Assert.Equal("General", general.GetProperty("rule").GetProperty("name").GetString());
        Assert.Empty(general.GetProperty("zone_ids").EnumerateArray());
        Assert.Equal(JsonValueKind.Null, fallback.GetProperty("rule").ValueKind);
        Assert.Equal("2.5000", fallback.GetProperty("fallback_rate").GetString());
        Assert.Equal("Future", future.GetProperty("rule").GetProperty("name").GetString());
        Assert.Equal("3.00", inherited.GetProperty("fallback_rate").GetString());
    }

    [Fact]
    public async Task Resolve_IsValidated_AndOnlySeesTheOwnAgents()
    {
        var world = await factory.SeedAgentCommissionsWorldAsync("ResolveInvalid");
        using var sales = await factory.CreateBearerClientAsync(world.SalesEmail);
        using var foreign = await factory.CreateBearerClientAsync(world.ForeignOwnerEmail);
        var agent = await sales.CreateAgentAsync(world.Anna);
        var path = $"{Rules}/resolve";

        using var missing = await sales.GetAtAsync(path);
        using var invalid = await sales.GetAtAsync($"{path}?agent_profile_id=x&customer_id=y&product_category_id=z&date=15/06/2026");
        using var unknown = await sales.GetAtAsync($"{path}?agent_profile_id={Guid.CreateVersion7()}");
        using var theirs = await foreign.GetAtAsync($"{path}?agent_profile_id={agent.Id()}");

        Assert.Equal(HttpStatusCode.UnprocessableEntity, missing.StatusCode);
        Assert.True((await missing.ReadJsonAsync()).HasError("agent_profile_id"));
        var invalidBody = await invalid.ReadJsonAsync();
        Assert.All(new[] { "agent_profile_id", "customer_id", "product_category_id", "date" }, field => Assert.True(invalidBody.HasError(field), field));
        Assert.Equal(HttpStatusCode.NotFound, unknown.StatusCode);
        Assert.Equal("agent_commissions_agent_not_found", await unknown.ProblemCodeAsync());
        Assert.Equal(HttpStatusCode.NotFound, theirs.StatusCode);
    }

    [Fact]
    public async Task Rules_AreValidated()
    {
        var world = await factory.SeedAgentCommissionsWorldAsync("RuleInvalid");
        using var sales = await factory.CreateBearerClientAsync(world.SalesEmail);
        var rule = await sales.CreateRuleAsync("Own");
        var path = $"{Rules}/{rule.Id()}";

        using var empty = await sales.PostAsJsonAsync(Rules, new { });
        using var invalid = await sales.PostAsJsonAsync(Rules, new
        {
            name = new string('x', 161),
            rate_type = "flat",
            rate = 120,
            fixed_amount = -1,
            accrual_basis = "never",
            priority = 0,
            valid_from = "2026-05-01",
            valid_to = "2026-01-01",
            tiers = new object[] { new { threshold_from = -1, threshold_to = -2, rate = 101 }, new { } },
        });
        using var typed = await sales.PostAsJsonAsync(Rules, new { name = 5, rate_type = "percentage", tiers = "none", is_active = "maybe" });
        using var tierTypes = await sales.PostAsJsonAsync(Rules, new { name = "x", rate_type = "percentage", tiers = new object[] { new { threshold_from = "a", rate = "b" } } });
        using var nulls = await sales.PutAsJsonAsync(path, new { name = (string?)null, rate_type = (string?)null, priority = (int?)null });

        var emptyBody = await empty.ReadJsonAsync();
        Assert.True(emptyBody.HasError("name"));
        Assert.True(emptyBody.HasError("rate_type"));
        var invalidBody = await invalid.ReadJsonAsync();
        Assert.All(
            new[] { "name", "rate_type", "rate", "fixed_amount", "accrual_basis", "priority", "valid_to", "tiers.0.threshold_from", "tiers.0.threshold_to", "tiers.0.rate", "tiers.1.threshold_from", "tiers.1.rate" },
            field => Assert.True(invalidBody.HasError(field), field));
        var typedBody = await typed.ReadJsonAsync();
        Assert.All(new[] { "name", "tiers", "is_active" }, field => Assert.True(typedBody.HasError(field), field));
        var tierBody = await tierTypes.ReadJsonAsync();
        Assert.True(tierBody.HasError("tiers.0.threshold_from"));
        Assert.True(tierBody.HasError("tiers.0.rate"));
        var nullBody = await nulls.ReadJsonAsync();
        Assert.All(new[] { "name", "rate_type", "priority" }, field => Assert.True(nullBody.HasError(field), field));
    }
}
