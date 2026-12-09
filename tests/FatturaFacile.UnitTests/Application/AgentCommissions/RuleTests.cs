// <copyright file="RuleTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.AgentCommissions.Common;
using FatturaFacile.Application.AgentCommissions.Rules;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Domain.AgentCommissions;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.AgentCommissions;

public sealed class RuleTests
{
    [Fact]
    public async Task Create_AFlatPercentageRule_UsesTheDefaults()
    {
        var h = new AgentCommissionsHarness();

        var rule = await Creator(h).Handle(Percentage("Flat", 5.55555m), default);

        var stored = Assert.Single(h.Rules.Added);
        Assert.Equal(stored.Id, rule.Id);
        Assert.Equal("Flat", rule.Name);
        Assert.Equal("percentage", rule.RateType);
        Assert.Equal("5.5556", rule.Rate);
        Assert.Null(rule.FixedAmount);
        Assert.Equal(100, rule.Priority);
        Assert.True(rule.IsActive);
        Assert.Empty(rule.Tiers);
        Assert.Null(rule.Zone);
        Assert.Null(rule.AgentProfileId);
        Assert.Equal(1, h.Saves);
        await Assert.ThrowsAsync<ArgumentNullException>(() => Creator(h).Handle(null!, default));
    }

    [Fact]
    public async Task Create_WithTiers_StoresThemInOrder_AndNeedsNoRate()
    {
        var h = new AgentCommissionsHarness();
        var command = Percentage("Tiered", rate: null) with
        {
            Tiers = Tiers(new CommissionTierInput(1000.005m, null, 5m), new CommissionTierInput(0m, 1000.005m, 3.12345m)),
        };

        var rule = await Creator(h).Handle(command, default);

        Assert.Equal(2, h.Tiers.Added.Count);
        Assert.All(h.Tiers.Added, t => Assert.Equal(h.Rules.Added[0].Id, t.RuleId));
        Assert.Equal(["0.00", "1000.01"], rule.Tiers.Select(t => t.ThresholdFrom));
        Assert.Equal(["1000.01", null], rule.Tiers.Select(t => t.ThresholdTo));
        Assert.Equal(["3.1235", "5.0000"], rule.Tiers.Select(t => t.Rate));
        Assert.Equal("0.0000", rule.Rate);
    }

    [Fact]
    public async Task Create_AFixedRule_KeepsItsAmount()
    {
        var h = new AgentCommissionsHarness();
        var command = new CreateRuleCommand
        {
            Name = Opt.S("Fixed"),
            RateType = Opt.S(RateTypes.Fixed),
            FixedAmount = new Optional<decimal?>(10.555m),
            Priority = Opt.I(7),
            AccrualBasis = Opt.S(AccrualBases.Collected),
            ValidFrom = new Optional<DateOnly?>(new DateOnly(2026, 1, 1)),
            ValidTo = new Optional<DateOnly?>(new DateOnly(2026, 12, 31)),
            IsActive = Opt.B(false),
        };

        var rule = await Creator(h).Handle(command, default);

        Assert.Equal("10.56", rule.FixedAmount);
        Assert.Equal("0.0000", rule.Rate);
        Assert.Equal(7, rule.Priority);
        Assert.Equal("collected", rule.AccrualBasis);
        Assert.Equal(new DateOnly(2026, 1, 1), rule.ValidFrom);
        Assert.Equal(new DateOnly(2026, 12, 31), rule.ValidTo);
        Assert.False(rule.IsActive);
    }

    [Fact]
    public async Task Create_RefusesARuleWithoutARate()
    {
        var h = new AgentCommissionsHarness();

        var noRate = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => Creator(h).Handle(Percentage(rate: null), default));
        var noAmount = await Assert.ThrowsAsync<BusinessRuleViolationException>(() =>
            Creator(h).Handle(new CreateRuleCommand { Name = Opt.S("Fixed"), RateType = Opt.S(RateTypes.Fixed) }, default));
        var badTiers = await Assert.ThrowsAsync<BusinessRuleViolationException>(() =>
            Creator(h).Handle(Percentage() with { Tiers = Tiers(new CommissionTierInput(10m, null, 5m)) }, default));
        var gap = await Assert.ThrowsAsync<BusinessRuleViolationException>(() =>
            Creator(h).Handle(Percentage() with { Tiers = Tiers(new CommissionTierInput(0m, 10m, 5m), new CommissionTierInput(20m, null, 6m)) }, default));

        Assert.Equal(AgentCommissionsErrors.RateRequired, noRate.Code);
        Assert.Equal("A percentage rule needs a rate.", noRate.Message);
        Assert.Equal(AgentCommissionsErrors.RateRequired, noAmount.Code);
        Assert.Equal("A fixed rule needs an amount.", noAmount.Message);
        Assert.Equal(AgentCommissionsErrors.InvalidTiers, badTiers.Code);
        Assert.Equal(AgentCommissionsErrors.InvalidTiers, gap.Code);
        Assert.Empty(h.Rules.Added);
        Assert.Empty(h.Tiers.Added);
    }

    [Fact]
    public async Task Create_ChecksEveryReference()
    {
        var h = new AgentCommissionsHarness();
        var agent = h.AddAgent(h.AddRepresentative("Anna"));
        var zone = h.AddZone("CH-TI");
        var category = h.AddCategory();
        var customer = h.AddContact();

        var ok = await Creator(h).Handle(
            Percentage() with
            {
                AgentProfileId = new Optional<Guid?>(agent.Id),
                ZoneId = new Optional<Guid?>(zone.Id),
                ProductCategoryId = new Optional<Guid?>(category.Id),
                CustomerId = new Optional<Guid?>(customer.Id),
            },
            default);
        var badAgent = await Assert.ThrowsAsync<FieldRuleViolationException>(() => Creator(h).Handle(Percentage() with { AgentProfileId = new Optional<Guid?>(Guid.CreateVersion7()) }, default));
        var badCategory = await Assert.ThrowsAsync<FieldRuleViolationException>(() => Creator(h).Handle(Percentage() with { ProductCategoryId = new Optional<Guid?>(Guid.CreateVersion7()) }, default));
        var badCustomer = await Assert.ThrowsAsync<FieldRuleViolationException>(() => Creator(h).Handle(Percentage() with { CustomerId = new Optional<Guid?>(Guid.CreateVersion7()) }, default));
        var badZone = await Assert.ThrowsAsync<FieldRuleViolationException>(() => Creator(h).Handle(Percentage() with { ZoneId = new Optional<Guid?>(Guid.CreateVersion7()) }, default));

        Assert.Equal(agent.Id, ok.AgentProfileId);
        Assert.Equal(zone.Id, ok.Zone!.Id);
        Assert.Equal("CH-TI", ok.Zone.Code);
        Assert.Equal(category.Id, ok.ProductCategoryId);
        Assert.Equal(customer.Id, ok.CustomerId);
        Assert.Equal((AgentCommissionsErrors.RuleAgentInvalid, "agent_profile_id"), (badAgent.Code, badAgent.Field));
        Assert.Equal((AgentCommissionsErrors.CategoryInvalid, "product_category_id"), (badCategory.Code, badCategory.Field));
        Assert.Equal((AgentCommissionsErrors.CustomerInvalid, "customer_id"), (badCustomer.Code, badCustomer.Field));
        Assert.Equal((AgentCommissionsErrors.ZoneInvalid, "zone_id"), (badZone.Code, badZone.Field));
        Assert.Single(h.Rules.Added);
    }

    [Fact]
    public async Task Update_ChangesTheFieldsSent_AndReplacesTheTiers()
    {
        var h = new AgentCommissionsHarness();
        var agent = h.AddAgent(h.AddRepresentative("Anna"));
        var zone = h.AddZone("CH-TI");
        var category = h.AddCategory();
        var customer = h.AddContact();
        var rule = h.AddRule("Old", r => r.Priority = 20, new CommissionTierBand(0m, null, 1m));
        var oldTier = h.Tiers.Items.Single();
        var update = new UpdateRuleCommand
        {
            Id = rule.Id,
            AgentProfileId = new Optional<Guid?>(agent.Id),
            Name = Opt.S("New"),
            ProductCategoryId = new Optional<Guid?>(category.Id),
            CustomerId = new Optional<Guid?>(customer.Id),
            ZoneId = new Optional<Guid?>(zone.Id),
            RateType = Opt.S(RateTypes.Percentage),
            Rate = new Optional<decimal?>(2m),
            FixedAmount = new Optional<decimal?>(3m),
            AccrualBasis = Opt.S(AccrualBases.Collected),
            Priority = Opt.I(5),
            ValidFrom = new Optional<DateOnly?>(new DateOnly(2026, 1, 1)),
            ValidTo = new Optional<DateOnly?>(new DateOnly(2026, 2, 1)),
            IsActive = Opt.B(false),
            Tiers = Tiers(new CommissionTierInput(0m, 100m, 1m), new CommissionTierInput(100m, null, 2m)),
        };

        var changed = await Updater(h).Handle(update, default);
        var kept = await Updater(h).Handle(new UpdateRuleCommand { Id = rule.Id, Name = Opt.S("Renamed") }, default);

        Assert.Equal("New", changed.Name);
        Assert.Equal(agent.Id, changed.AgentProfileId);
        Assert.Equal(category.Id, changed.ProductCategoryId);
        Assert.Equal(customer.Id, changed.CustomerId);
        Assert.Equal("CH-TI", changed.Zone!.Code);
        Assert.Equal("2.0000", changed.Rate);
        Assert.Equal("3.00", changed.FixedAmount);
        Assert.Equal("collected", changed.AccrualBasis);
        Assert.Equal(5, changed.Priority);
        Assert.Equal(new DateOnly(2026, 2, 1), changed.ValidTo);
        Assert.False(changed.IsActive);
        Assert.Equal(["0.00", "100.00"], changed.Tiers.Select(t => t.ThresholdFrom));
        Assert.DoesNotContain(oldTier, h.Tiers.Items);
        Assert.Equal(2, h.Tiers.Items.Count);
        Assert.Equal("Renamed", kept.Name);
        Assert.Equal(2, kept.Tiers.Count);
        Assert.Equal(2, h.Saves);
        await Assert.ThrowsAsync<ArgumentNullException>(() => Updater(h).Handle(null!, default));
    }

    [Fact]
    public async Task Update_ClearsTheFieldsSentAsNull_AndTheTiers()
    {
        var h = new AgentCommissionsHarness();
        var zone = h.AddZone("CH-TI");
        var rule = h.AddRule("Rule", Configure, new CommissionTierBand(0m, null, 1m));
        void Configure(CommissionRule r)
        {
            r.ZoneId = zone.Id;
            r.AccrualBasis = AccrualBases.Collected;
            r.FixedAmount = 4m;
            r.ValidFrom = new DateOnly(2026, 1, 1);
        }

        var cleared = await Updater(h).Handle(
            new UpdateRuleCommand
            {
                Id = rule.Id,
                ZoneId = new Optional<Guid?>(value: null),
                AccrualBasis = Opt.S(null),
                FixedAmount = new Optional<decimal?>(value: null),
                ValidFrom = new Optional<DateOnly?>(value: null),
                Tiers = new Optional<IReadOnlyList<CommissionTierInput>?>(value: null),
            },
            default);

        Assert.Null(cleared.ZoneId);
        Assert.Null(cleared.Zone);
        Assert.Null(cleared.AccrualBasis);
        Assert.Null(cleared.FixedAmount);
        Assert.Null(cleared.ValidFrom);
        Assert.Empty(cleared.Tiers);
        Assert.Empty(h.Tiers.Items);
    }

    [Fact]
    public async Task Update_ChecksTheRateAgainstTheValuesTheRuleWillHave()
    {
        var h = new AgentCommissionsHarness();
        var flat = h.AddRule("Flat");
        var withTiers = h.AddRule("Tiers", configure: null, new CommissionTierBand(0m, null, 1m));
        var brokenTiers = h.AddRule("Broken", configure: null, new CommissionTierBand(5m, null, 1m));

        var toFixed = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => Updater(h).Handle(new UpdateRuleCommand { Id = flat.Id, RateType = Opt.S(RateTypes.Fixed) }, default));
        var noRate = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => Updater(h).Handle(new UpdateRuleCommand { Id = flat.Id, Rate = new Optional<decimal?>(value: null) }, default));
        var stored = await Assert.ThrowsAsync<BusinessRuleViolationException>(() => Updater(h).Handle(new UpdateRuleCommand { Id = brokenTiers.Id, Name = Opt.S("x") }, default));
        var tiersCoverTheRate = await Updater(h).Handle(new UpdateRuleCommand { Id = withTiers.Id, Rate = new Optional<decimal?>(value: null) }, default);
        flat.FixedAmount = 9m;
        var fixedNow = await Updater(h).Handle(new UpdateRuleCommand { Id = flat.Id, RateType = Opt.S(RateTypes.Fixed) }, default);
        var missing = await Assert.ThrowsAsync<EntityNotFoundException>(() => Updater(h).Handle(new UpdateRuleCommand { Id = Guid.CreateVersion7() }, default));
        var badReference = await Assert.ThrowsAsync<FieldRuleViolationException>(() => Updater(h).Handle(new UpdateRuleCommand { Id = flat.Id, ZoneId = new Optional<Guid?>(Guid.CreateVersion7()) }, default));

        Assert.Equal(AgentCommissionsErrors.RateRequired, toFixed.Code);
        Assert.Equal(AgentCommissionsErrors.RateRequired, noRate.Code);
        Assert.Equal(AgentCommissionsErrors.InvalidTiers, stored.Code);
        Assert.Equal("0.0000", tiersCoverTheRate.Rate);
        Assert.Equal("fixed", fixedNow.RateType);
        Assert.Equal(AgentCommissionsErrors.RuleNotFound, missing.Code);
        Assert.Equal(AgentCommissionsErrors.ZoneInvalid, badReference.Code);
    }

    [Fact]
    public async Task Delete_RemovesTheRuleAndItsTiers()
    {
        var h = new AgentCommissionsHarness();
        var rule = h.AddRule("Rule", configure: null, new CommissionTierBand(0m, null, 1m));
        var other = h.AddRule("Other", configure: null, new CommissionTierBand(0m, null, 2m));
        var handler = new DeleteRuleCommandHandler(h.RuleReads, h.Rules, h.TierWriter, h.UnitOfWork.Object);

        Assert.True(await handler.Handle(new DeleteRuleCommand(rule.Id), default));

        Assert.Equal([other], h.Rules.Items);
        Assert.Equal([other.Id], h.Tiers.Items.Select(t => t.RuleId));
        Assert.Equal(1, h.Saves);
        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new DeleteRuleCommand(rule.Id), default));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
    }

    [Fact]
    public async Task List_OrdersByPriorityThenName_AndFiltersByAgent()
    {
        var h = new AgentCommissionsHarness();
        var agent = h.AddAgent(h.AddRepresentative("Anna"));
        var zone = h.AddZone("CH-TI");
        var b = h.AddRule("B", r => r.Priority = 10);
        var a = h.AddRule("A", r => r.Priority = 10);
        var late = h.AddRule("Late", r => r.Priority = 5, new CommissionTierBand(0m, 10m, 1m), new CommissionTierBand(10m, null, 2m));
        var own = h.AddRule("Own", r =>
        {
            r.Priority = 200;
            r.AgentProfileId = agent.Id;
            r.ZoneId = zone.Id;
        });
        var handler = new ListRulesQueryHandler(h.RuleReads);

        var all = await handler.Handle(new ListRulesQuery(null), default);
        var blank = await handler.Handle(new ListRulesQuery(" "), default);
        var mine = await handler.Handle(new ListRulesQuery(agent.Id.ToString()), default);
        var invalid = await handler.Handle(new ListRulesQuery("not-a-uuid"), default);

        Assert.Equal([late.Id, a.Id, b.Id, own.Id], all.Select(r => r.Id));
        Assert.Equal(4, blank.Count);
        Assert.Equal([own.Id], mine.Select(r => r.Id));
        Assert.Equal("Zone CH-TI", mine[0].Zone!.Name);
        Assert.Equal(2, all[0].Tiers.Count);
        Assert.Empty(invalid);
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, default));
    }

    [Fact]
    public async Task Create_IsValidated()
    {
        var validator = new CreateRuleCommandValidator();

        var empty = await AgentCommissionsKit.FailuresAsync(validator, new CreateRuleCommand());
        var invalid = await AgentCommissionsKit.FailuresAsync(validator, new CreateRuleCommand
        {
            Name = Opt.S(new string('x', 161)),
            RateType = Opt.S("flat"),
            Rate = new Optional<decimal?>(100.5m),
            FixedAmount = new Optional<decimal?>(-1m),
            AccrualBasis = Opt.S("never"),
            Priority = Opt.I(0),
            IsActive = Opt.B(null),
            ValidFrom = new Optional<DateOnly?>(new DateOnly(2026, 5, 1)),
            ValidTo = new Optional<DateOnly?>(new DateOnly(2026, 1, 1)),
        });
        var limits = await AgentCommissionsKit.FailuresAsync(validator, new CreateRuleCommand
        {
            Name = Opt.S(new string('x', 160)),
            RateType = Opt.S(RateTypes.Fixed),
            Rate = new Optional<decimal?>(0m),
            FixedAmount = new Optional<decimal?>(0m),
            AccrualBasis = Opt.S(null),
            Priority = Opt.I(CommissionRule.MaxPriority),
            ValidFrom = new Optional<DateOnly?>(new DateOnly(2026, 1, 1)),
            ValidTo = new Optional<DateOnly?>(new DateOnly(2026, 1, 1)),
        });
        var tooLong = await AgentCommissionsKit.FailuresAsync(validator, new CreateRuleCommand
        {
            Name = Opt.S("x"),
            RateType = Opt.S(RateTypes.Percentage),
            Priority = Opt.I(CommissionRule.MaxPriority + 1),
        });

        Assert.Equal(["name", "rate_type"], empty);
        Assert.Equal(["accrual_basis", "fixed_amount", "is_active", "name", "priority", "rate", "rate_type", "valid_to"], invalid);
        Assert.Empty(limits);
        Assert.Equal(["priority"], tooLong);
    }

    [Fact]
    public async Task TheTiers_AreValidated()
    {
        var validator = new CreateRuleCommandValidator();
        var baseCommand = Percentage();

        var none = await AgentCommissionsKit.FailuresAsync(validator, baseCommand with { Tiers = new Optional<IReadOnlyList<CommissionTierInput>?>(value: null) });
        var empty = await AgentCommissionsKit.FailuresAsync(validator, baseCommand with { Tiers = Tiers() });
        var missing = await AgentCommissionsKit.FailuresAsync(validator, baseCommand with { Tiers = Tiers(new CommissionTierInput(null, null, null)) });
        var negative = await AgentCommissionsKit.FailuresAsync(validator, baseCommand with { Tiers = Tiers(new CommissionTierInput(-1m, -2m, 101m), new CommissionTierInput(0m, 0m, -1m)) });
        var noStart = await AgentCommissionsKit.FailuresAsync(validator, baseCommand with { Tiers = Tiers(new CommissionTierInput(null, 5m, 1m)) });
        var tooMany = await AgentCommissionsKit.FailuresAsync(validator, baseCommand with { Tiers = Tiers([.. Enumerable.Range(0, 21).Select(i => new CommissionTierInput(i, i + 1, 1m))]) });
        var valid = await AgentCommissionsKit.FailuresAsync(validator, baseCommand with { Tiers = Tiers([.. Enumerable.Range(0, 20).Select(i => new CommissionTierInput(i, i + 1, 100m))]) });

        Assert.Empty(none);
        Assert.Empty(empty);
        Assert.Equal(["tiers.0.rate", "tiers.0.threshold_from"], missing);
        Assert.Equal(["tiers.0.rate", "tiers.0.threshold_from", "tiers.0.threshold_to", "tiers.1.rate", "tiers.1.threshold_to"], negative);
        Assert.Equal(["tiers.0.threshold_from", "tiers.0.threshold_to"], noStart);
        Assert.Equal(["tiers"], tooMany);
        Assert.Empty(valid);
    }

    [Fact]
    public async Task Update_IsValidated()
    {
        var validator = new UpdateRuleCommandValidator();

        var nothing = await AgentCommissionsKit.FailuresAsync(validator, new UpdateRuleCommand());
        var nulls = await AgentCommissionsKit.FailuresAsync(validator, new UpdateRuleCommand { Name = Opt.S(null), RateType = Opt.S(null), Priority = Opt.I(null) });
        var clears = await AgentCommissionsKit.FailuresAsync(validator, new UpdateRuleCommand { Rate = new Optional<decimal?>(value: null), FixedAmount = new Optional<decimal?>(value: null) });

        Assert.Empty(nothing);
        Assert.Equal(["name", "priority", "rate_type"], nulls);
        Assert.Empty(clears);
    }

    [Fact]
    public void TheFields_ExposeTheirTiersAsOrderedBands()
    {
        var command = Percentage() with { Tiers = Tiers(new CommissionTierInput(10m, null, 2m), new CommissionTierInput(null, 10m, null)) };

        var bands = command.Bands();

        Assert.Equal([new CommissionTierBand(0m, 10m, 0m), new CommissionTierBand(10m, null, 2m)], bands);
        Assert.Empty(Percentage().Bands());
        Assert.Throws<ArgumentNullException>(() => command.ApplyTo(null!));
        Assert.Throws<ArgumentNullException>(() => RuleDto.From(null!, zone: null, []));
        Assert.Throws<ArgumentNullException>(() => RuleDto.From(new CommissionRule("x", RateTypes.Fixed), zone: null, null!));
        Assert.Throws<ArgumentNullException>(() => RuleZoneDto.From(null!));
        Assert.Throws<ArgumentNullException>(() => CommissionTierDto.From(null!));
        Assert.Throws<ArgumentNullException>(() => RuleTierWriter.Assert(RateTypes.Fixed, rate: null, fixedAmount: 1m, null!));
    }

    [Fact]
    public async Task TheWriter_RejectsNullBands()
    {
        var h = new AgentCommissionsHarness();

        await Assert.ThrowsAsync<ArgumentNullException>(() => h.TierWriter.ReplaceAsync(Guid.CreateVersion7(), null!, default));
        await Assert.ThrowsAsync<ArgumentNullException>(() => h.RuleReads.AssembleAsync(null!, default));
    }

    private static CreateRuleCommand Percentage(string name = "Rule", decimal? rate = 5m) => new()
    {
        Name = Opt.S(name),
        RateType = Opt.S(RateTypes.Percentage),
        Rate = new Optional<decimal?>(rate),
    };

    private static Optional<IReadOnlyList<CommissionTierInput>?> Tiers(params CommissionTierInput[]? items) => new(items);

    private static CreateRuleCommandHandler Creator(AgentCommissionsHarness h) =>
        new(h.Rules, h.References, h.TierWriter, h.RuleReads, h.UnitOfWork.Object);

    private static UpdateRuleCommandHandler Updater(AgentCommissionsHarness h) =>
        new(h.References, h.TierWriter, h.RuleReads, h.UnitOfWork.Object);
}
