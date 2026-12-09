// <copyright file="RuleResolutionTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AgentCommissions.Common;
using FatturaFacile.Application.AgentCommissions.Rules;
using FatturaFacile.Domain.AgentCommissions;
using FatturaFacile.Domain.Crm;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.AgentCommissions;

public sealed class RuleResolutionTests
{
    private static readonly DateOnly On = AgentCommissionsHarness.Today;

    [Fact]
    public async Task TheLowestPriorityNumberWins()
    {
        var h = new AgentCommissionsHarness();
        var agent = h.AddAgent(h.AddRepresentative("Anna"));
        var customer = Guid.CreateVersion7();
        var general = h.AddRule("General", r => r.Priority = 10);
        _ = h.AddRule("Specific", r =>
        {
            r.Priority = 20;
            r.CustomerId = customer;
        });

        var winner = await ResolveAsync(h, agent, customer);

        Assert.Same(general, winner);
    }

    [Fact]
    public async Task OnEqualPriority_TheMostSpecificRuleWins()
    {
        var h = new AgentCommissionsHarness();
        var agent = h.AddAgent(h.AddRepresentative("Anna"));
        var customer = Guid.CreateVersion7();
        var category = Guid.CreateVersion7();
        var zone = Guid.CreateVersion7();
        _ = h.AddRule("Zone", r => r.ZoneId = zone);
        _ = h.AddRule("Category", r => r.ProductCategoryId = category);
        var byCustomer = h.AddRule("Customer", r => r.CustomerId = customer);

        var winner = await ResolveAsync(h, agent, customer, category, [zone]);

        Assert.Same(byCustomer, winner);
    }

    [Fact]
    public async Task OnEqualPriorityAndSpecificity_TheRuleOfTheAgentBeatsAGeneralOne()
    {
        var h = new AgentCommissionsHarness();
        var agent = h.AddAgent(h.AddRepresentative("Anna"));
        _ = h.AddRule("General");
        var own = h.AddRule("Own", r => r.AgentProfileId = agent.Id);

        var winner = await ResolveAsync(h, agent);

        Assert.Same(own, winner);
    }

    [Fact]
    public async Task TheLowestIdBreaksTheLastTie()
    {
        var h = new AgentCommissionsHarness();
        var agent = h.AddAgent(h.AddRepresentative("Anna"));
        var first = h.AddRule("One");
        var second = h.AddRule("Two");
        var expected = new[] { first, second }.OrderBy(r => r.Id.ToString(), StringComparer.Ordinal).First();

        var winner = await ResolveAsync(h, agent);

        Assert.Same(expected, winner);
    }

    [Fact]
    public async Task ARuleMustMatchEveryDimensionItSets()
    {
        var h = new AgentCommissionsHarness();
        var agent = h.AddAgent(h.AddRepresentative("Anna"));
        var customer = Guid.CreateVersion7();
        var category = Guid.CreateVersion7();
        var zone = Guid.CreateVersion7();
        _ = h.AddRule("Customer", r => r.CustomerId = customer);
        _ = h.AddRule("Category", r => r.ProductCategoryId = category);
        _ = h.AddRule("Zone", r => r.ZoneId = zone);

        Assert.Null(await ResolveAsync(h, agent, Guid.CreateVersion7(), Guid.CreateVersion7(), [Guid.CreateVersion7()]));
        Assert.Null(await ResolveAsync(h, agent));
        Assert.Equal("Customer", (await ResolveAsync(h, agent, customer))!.Name);
        Assert.Equal("Category", (await ResolveAsync(h, agent, category: category))!.Name);
        Assert.Equal("Zone", (await ResolveAsync(h, agent, zones: [zone]))!.Name);
    }

    [Fact]
    public async Task InactiveRulesAndRulesOfOtherAgentsAreIgnored()
    {
        var h = new AgentCommissionsHarness();
        var agent = h.AddAgent(h.AddRepresentative("Anna"));
        var other = h.AddAgent(h.AddRepresentative("Bruno"));
        _ = h.AddRule("Inactive", r => r.IsActive = false);
        _ = h.AddRule("Other", r => r.AgentProfileId = other.Id);

        Assert.Null(await ResolveAsync(h, agent));
        Assert.Equal("Other", (await ResolveAsync(h, other))!.Name);
    }

    [Fact]
    public async Task TheValidityBoundaries_AreCheckedOneByOne()
    {
        var starts = new AgentCommissionsHarness();
        var startAgent = starts.AddAgent(starts.AddRepresentative("Anna"));
        _ = starts.AddRule("Starts", r => r.ValidFrom = On);
        var ends = new AgentCommissionsHarness();
        var endAgent = ends.AddAgent(ends.AddRepresentative("Anna"));
        _ = ends.AddRule("Ends", r => r.ValidTo = On);

        Assert.Null(await starts.RuleMatcher.ResolveAsync(startAgent, null, null, [], On.AddDays(-1), default));
        Assert.NotNull(await starts.RuleMatcher.ResolveAsync(startAgent, null, null, [], On, default));
        Assert.NotNull(await ends.RuleMatcher.ResolveAsync(endAgent, null, null, [], On, default));
        Assert.Null(await ends.RuleMatcher.ResolveAsync(endAgent, null, null, [], On.AddDays(1), default));
        await Assert.ThrowsAsync<ArgumentNullException>(() => starts.RuleMatcher.ResolveAsync(null!, null, null, [], On, default));
        await Assert.ThrowsAsync<ArgumentNullException>(() => starts.RuleMatcher.ResolveAsync(startAgent, null, null, null!, On, default));
    }

    [Fact]
    public async Task TheZonesOfACustomer_FollowItsCountryAndItsAddress()
    {
        var h = new AgentCommissionsHarness();
        var everywhere = h.AddZone("ALL");
        var swiss = h.AddZone("CH", "CH");
        var ticino = h.AddZone("CH-TI", "ch", [" ti ", "gr"]);
        var italy = h.AddZone("IT", "IT");
        _ = h.AddZone("OFF", "CH", active: false);
        var customer = h.AddContact("CH");
        _ = h.AddAddress(customer, "ZH", "CH", isDefault: false);
        _ = h.AddAddress(customer, " ti", "CH", isDefault: true, ContactAddressTypes.Shipping);
        var noAddress = h.AddContact("IT");

        var inTicino = await h.ZoneMatcher.ZoneIdsForAsync(customer.Id, default);
        var withoutAddress = await h.ZoneMatcher.ZoneIdsForAsync(noAddress.Id, default);
        var unknown = await h.ZoneMatcher.ZoneIdsForAsync(Guid.CreateVersion7(), default);
        var none = await h.ZoneMatcher.ZoneIdsForAsync(null, default);

        Assert.Equal([everywhere.Id, swiss.Id, ticino.Id], inTicino);
        Assert.Equal([everywhere.Id, italy.Id], withoutAddress);
        Assert.Equal([everywhere.Id], unknown);
        Assert.Empty(none);
    }

    [Fact]
    public async Task TheBillingAddressComesBeforeTheOthers_WhenNoneIsTheDefault()
    {
        var h = new AgentCommissionsHarness();
        var ticino = h.AddZone("CH-TI", "CH", ["TI"]);
        var zurich = h.AddZone("CH-ZH", "CH", ["ZH"]);
        var customer = h.AddContact("CH");
        _ = h.AddAddress(customer, "ZH", "CH", isDefault: false, ContactAddressTypes.Shipping);
        _ = h.AddAddress(customer, "TI", "CH", isDefault: false, ContactAddressTypes.Billing);

        var zones = await h.ZoneMatcher.ZoneIdsForAsync(customer.Id, default);

        Assert.Equal([ticino.Id], zones);
        Assert.NotEqual(zurich.Id, zones[0]);
    }

    [Fact]
    public async Task AZoneWithRegions_NeedsTheCustomerToHaveOne()
    {
        var h = new AgentCommissionsHarness();
        _ = h.AddZone("CH-TI", "CH", ["TI"]);
        var customer = h.AddContact("CH");
        _ = h.AddAddress(customer, state: null);

        var zones = await h.ZoneMatcher.ZoneIdsForAsync(customer.Id, default);

        Assert.Empty(zones);
    }

    [Fact]
    public async Task Resolve_ReturnsTheWinningRuleWithItsTiersAndTheZonesOfTheCustomer()
    {
        var h = new AgentCommissionsHarness();
        var agent = h.AddAgent(h.AddRepresentative("Anna"));
        var zone = h.AddZone("CH-TI", "CH");
        var customer = h.AddContact("CH");
        var category = h.AddCategory();
        var rule = h.AddRule("Tiered", Configure, new CommissionTierBand(0m, null, 3m));
        void Configure(CommissionRule r)
        {
            r.ZoneId = zone.Id;
            r.CustomerId = customer.Id;
            r.ProductCategoryId = category.Id;
        }

        var query = new ResolveRuleQuery(agent.Id.ToString(), customer.Id.ToString(), category.Id.ToString(), "2026-06-15");

        var result = await Resolver(h).Handle(query, default);

        Assert.Equal(rule.Id, result.Rule!.Id);
        Assert.Equal("CH-TI", result.Rule.Zone!.Code);
        Assert.Single(result.Rule.Tiers);
        Assert.Null(result.FallbackRate);
        Assert.Equal([zone.Id], result.ZoneIds);
        await Assert.ThrowsAsync<ArgumentNullException>(() => Resolver(h).Handle(null!, default));
    }

    [Fact]
    public async Task Resolve_UsesTodayWhenNoDateIsGiven()
    {
        var h = new AgentCommissionsHarness();
        var agent = h.AddAgent(h.AddRepresentative("Anna"));
        _ = h.AddRule("Tomorrow", r => r.ValidFrom = On.AddDays(1));

        var today = await Resolver(h).Handle(new ResolveRuleQuery(agent.Id.ToString(), null, null, null), default);
        var tomorrow = await Resolver(h).Handle(new ResolveRuleQuery(agent.Id.ToString(), " ", " ", "2026-06-16"), default);

        Assert.Null(today.Rule);
        Assert.Equal("Tomorrow", tomorrow.Rule!.Name);
        Assert.Empty(today.ZoneIds);
    }

    [Fact]
    public async Task Resolve_FallsBackToTheRateOfTheAgent_ThenOfTheRepresentative_ThenZero()
    {
        var h = new AgentCommissionsHarness();
        var withRate = h.AddAgent(h.AddRepresentative("Anna"), configure: p => p.DefaultRate = 5.5m);
        var viaRepresentative = h.AddAgent(h.AddRepresentative("Bruno", 3m));
        var orphan = h.AddAgent(h.AddRepresentative("Carla"));
        h.Representatives.Items.Remove(h.Representatives.Items.Single(r => string.Equals(r.Name, "Carla", StringComparison.Ordinal)));

        var own = await Resolver(h).Handle(new ResolveRuleQuery(withRate.Id.ToString(), null, null, null), default);
        var inherited = await Resolver(h).Handle(new ResolveRuleQuery(viaRepresentative.Id.ToString(), null, null, null), default);
        var zero = await Resolver(h).Handle(new ResolveRuleQuery(orphan.Id.ToString(), null, null, null), default);

        Assert.Null(own.Rule);
        Assert.Equal("5.5000", own.FallbackRate);
        Assert.Equal("3.00", inherited.FallbackRate);
        Assert.Equal("0", zero.FallbackRate);
    }

    [Fact]
    public async Task Resolve_OfAnUnknownAgent_IsNotFound()
    {
        var h = new AgentCommissionsHarness();

        var missing = await Assert.ThrowsAsync<EntityNotFoundException>(() => Resolver(h).Handle(new ResolveRuleQuery(Guid.CreateVersion7().ToString(), null, null, null), default));

        Assert.Equal(AgentCommissionsErrors.AgentNotFound, missing.Code);
    }

    [Fact]
    public async Task TheQuery_IsValidated()
    {
        var validator = new ResolveRuleQueryValidator();
        var id = Guid.CreateVersion7().ToString();

        var empty = await AgentCommissionsKit.FailuresAsync(validator, new ResolveRuleQuery(null, null, null, null));
        var invalid = await AgentCommissionsKit.FailuresAsync(validator, new ResolveRuleQuery("x", "y", "z", "15/06/2026"));
        var valid = await AgentCommissionsKit.FailuresAsync(validator, new ResolveRuleQuery(id, id, id, "2026-06-15"));
        var blanks = await AgentCommissionsKit.FailuresAsync(validator, new ResolveRuleQuery(id, " ", " ", " "));
        var result = await validator.ValidateAsync(new ResolveRuleQuery(" ", null, null, null));

        Assert.Equal(["agent_profile_id"], empty);
        Assert.Equal(["agent_profile_id", "customer_id", "date", "product_category_id"], invalid);
        Assert.Empty(valid);
        Assert.Empty(blanks);
        Assert.Equal("The agent profile id field is required.", result.Errors.Single().ErrorMessage);
    }

    private static Task<CommissionRule?> ResolveAsync(
        AgentCommissionsHarness h,
        AgentProfile agent,
        Guid? customer = null,
        Guid? category = null,
        IReadOnlyList<Guid>? zones = null,
        DateOnly? on = null) =>
        h.RuleMatcher.ResolveAsync(agent, customer, category, zones ?? [], on ?? On, default);

    private static ResolveRuleQueryHandler Resolver(AgentCommissionsHarness h) =>
        new(h.Reader, h.ZoneMatcher, h.RuleMatcher, h.RuleReads, h.Clock.Object);
}
