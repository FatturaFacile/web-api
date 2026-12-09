// <copyright file="AgentCommissionEntitiesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AgentCommissions;

namespace FatturaFacile.UnitTests.Domain.AgentCommissions;

public sealed class AgentCommissionEntitiesTests
{
    [Fact]
    public void TheVocabularies_ListEveryValue()
    {
        Assert.Equal(["direct", "sub_agent", "multi_mandate", "single_mandate"], AgentTypes.All);
        Assert.Equal(["enasarco", "aec", "swiss_direct", "none"], FiscalRegimes.All);
        Assert.Equal(["single", "multi"], EnasarcoMandates.All);
        Assert.Equal(["invoiced", "collected"], AccrualBases.All);
        Assert.Equal(["invoice", "salary"], SettlementChannels.All);
        Assert.Equal(["additional_rate", "share_of_commission"], SplitModes.All);
        Assert.Equal(["percentage", "fixed"], RateTypes.All);
    }

    [Fact]
    public void AnAgentProfile_StartsWithTheLaravelDefaults()
    {
        var representative = Guid.CreateVersion7();
        var profile = new AgentProfile(representative, AgentTypes.Direct, FiscalRegimes.None);
        var tenant = Guid.CreateVersion7();

        profile.AssignTenant(tenant);

        Assert.Equal(representative, profile.SalesRepresentativeId);
        Assert.Equal(tenant, profile.TenantId);
        Assert.Equal(AccrualBases.Invoiced, profile.AccrualBasis);
        Assert.Equal(SettlementChannels.Invoice, profile.SettlementChannel);
        Assert.True(profile.HasOwnOrganization);
        Assert.True(profile.VatApplies);
        Assert.True(profile.FirrEnabled);
        Assert.True(profile.IsActive);
        Assert.Null(profile.ParentAgentProfileId);
        Assert.Throws<ArgumentException>(() => new AgentProfile(representative, " ", FiscalRegimes.None));
        Assert.Throws<ArgumentException>(() => new AgentProfile(representative, AgentTypes.Direct, string.Empty));
    }

    [Fact]
    public void AZone_NeedsACodeAndAName()
    {
        var zone = new CommissionZone("CH-TI", "Ticino");
        var tenant = Guid.CreateVersion7();

        zone.AssignTenant(tenant);

        Assert.Equal(tenant, zone.TenantId);
        Assert.True(zone.IsActive);
        Assert.Null(zone.Regions);
        Assert.Throws<ArgumentException>(() => new CommissionZone(string.Empty, "x"));
        Assert.Throws<ArgumentException>(() => new CommissionZone("x", " "));
    }

    [Theory]
    [InlineData(false, false, false, 0)]
    [InlineData(false, false, true, 1)]
    [InlineData(false, true, false, 2)]
    [InlineData(true, false, false, 4)]
    [InlineData(true, true, true, 7)]
    public void ARule_RanksItsTargetingBySpecificity(bool customer, bool category, bool zone, int expected)
    {
        var rule = new CommissionRule("Rule", RateTypes.Percentage)
        {
            CustomerId = customer ? Guid.CreateVersion7() : null,
            ProductCategoryId = category ? Guid.CreateVersion7() : null,
            ZoneId = zone ? Guid.CreateVersion7() : null,
        };

        Assert.Equal(expected, rule.Specificity());
    }

    [Fact]
    public void ARule_StartsActiveWithTheDefaultPriority_AndNeedsANameAndAKind()
    {
        var rule = new CommissionRule("Rule", RateTypes.Fixed);
        var tenant = Guid.CreateVersion7();

        rule.AssignTenant(tenant);

        Assert.Equal(CommissionRule.DefaultPriority, rule.Priority);
        Assert.True(rule.IsActive);
        Assert.Equal(0m, rule.Rate);
        Assert.Equal(tenant, rule.TenantId);
        Assert.Throws<ArgumentException>(() => new CommissionRule(" ", RateTypes.Fixed));
        Assert.Throws<ArgumentException>(() => new CommissionRule("x", string.Empty));
    }

    [Fact]
    public void ATier_KeepsItsBand()
    {
        var rule = Guid.CreateVersion7();
        var tier = new CommissionRuleTier(rule, 10m, null, 2.5m);
        var tenant = Guid.CreateVersion7();

        tier.AssignTenant(tenant);

        Assert.Equal(rule, tier.RuleId);
        Assert.Equal(10m, tier.ThresholdFrom);
        Assert.Null(tier.ThresholdTo);
        Assert.Equal(2.5m, tier.Rate);
        Assert.Equal(tenant, tier.TenantId);
    }
}
