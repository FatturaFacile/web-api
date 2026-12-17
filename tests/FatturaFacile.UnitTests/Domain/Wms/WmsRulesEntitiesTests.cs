// <copyright file="WmsRulesEntitiesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Wms;

namespace FatturaFacile.UnitTests.Domain.Wms;

public sealed class WmsRulesEntitiesTests
{
    private static readonly Guid Warehouse = Guid.CreateVersion7();

    [Fact]
    public void TheWaveRule_IsCreatedAndChanged()
    {
        var rule = new WaveRule(Warehouse, "Morning", new WaveRuleCriteria(5, 24, "SO-"), new WaveRuleSizing(2, 10, 7), isActive: true, "Notes");
        var tenant = Guid.CreateVersion7();
        var company = Guid.CreateVersion7();
        rule.AssignTenant(tenant);
        rule.AssignCompany(company);

        Assert.Equal((Warehouse, "Morning", 5, 24, "SO-", 2, 10, 7, true, "Notes", tenant, company), (rule.WarehouseId, rule.Name, rule.MinPriority, rule.DueWithinHours, rule.ReferencePrefix, rule.MinTasks, rule.MaxTasks, rule.Priority, rule.IsActive, rule.Notes, rule.TenantId, rule.CompanyId));

        rule.Change("Evening", new WaveRuleCriteria(null, null, null), new WaveRuleSizing(1, 1, 0), isActive: false, notes: null);

        Assert.Equal(("Evening", null, null, null, 1, 1, 0, false, null), (rule.Name, rule.MinPriority, rule.DueWithinHours, rule.ReferencePrefix, rule.MinTasks, rule.MaxTasks, rule.Priority, rule.IsActive, rule.Notes));
    }

    [Fact]
    public void TheWaveRule_RefusesBadValues()
    {
        var rule = new WaveRule(Warehouse, "Rule", new WaveRuleCriteria(null, null, null), new WaveRuleSizing(1, 50, 100), isActive: true, notes: null);

        Assert.Throws<ArgumentOutOfRangeException>(() => rule.Change("Rule", new WaveRuleCriteria(null, null, null), new WaveRuleSizing(5, 4, 100), isActive: true, notes: null));
        Assert.ThrowsAny<ArgumentException>(() => rule.Change(" ", new WaveRuleCriteria(null, null, null), new WaveRuleSizing(1, 50, 100), isActive: true, notes: null));
        Assert.ThrowsAny<ArgumentException>(() => rule.Change("Rule", new WaveRuleCriteria(null, null, new string('p', WaveRule.ReferencePrefixMaxLength + 1)), new WaveRuleSizing(1, 50, 100), isActive: true, notes: null));
        Assert.Throws<ArgumentNullException>(() => rule.Change("Rule", null!, new WaveRuleSizing(1, 50, 100), isActive: true, notes: null));
        Assert.Throws<ArgumentNullException>(() => rule.Change("Rule", new WaveRuleCriteria(null, null, null), null!, isActive: true, notes: null));
    }

    [Fact]
    public void TheSlottingRule_IsCreatedAndChanged()
    {
        var zone = Guid.CreateVersion7();
        var rule = new SlottingRule(Warehouse, "Fast", new SlottingRuleSelection("A", 1.5m, 9m), new SlottingRuleTarget("picking", zone, 5), isActive: true, "Notes");
        var tenant = Guid.CreateVersion7();
        var company = Guid.CreateVersion7();
        rule.AssignTenant(tenant);
        rule.AssignCompany(company);

        Assert.Equal((Warehouse, "Fast", "A", 1.5m, 9m, "picking", zone, 5, true, "Notes", tenant, company), (rule.WarehouseId, rule.Name, rule.AbcClass, rule.MinVelocity, rule.MaxVelocity, rule.TargetBinType, rule.TargetZoneId, rule.Priority, rule.IsActive, rule.Notes, tenant, company));

        rule.Change("Slow", new SlottingRuleSelection(null, null, 2m), new SlottingRuleTarget("bulk", null, 100), isActive: false, notes: null);

        Assert.Equal(("Slow", null, null, 2m, "bulk", null, 100, false, null), (rule.Name, rule.AbcClass, rule.MinVelocity, rule.MaxVelocity, rule.TargetBinType, rule.TargetZoneId, rule.Priority, rule.IsActive, rule.Notes));
    }

    [Fact]
    public void TheSlottingRule_RefusesBadValues()
    {
        var rule = new SlottingRule(Warehouse, "Rule", new SlottingRuleSelection(null, null, null), new SlottingRuleTarget("storage", null, 100), isActive: true, notes: null);

        Assert.Throws<ArgumentOutOfRangeException>(() => rule.Change("Rule", new SlottingRuleSelection("D", null, null), new SlottingRuleTarget("storage", null, 100), isActive: true, notes: null));
        Assert.Throws<ArgumentOutOfRangeException>(() => rule.Change("Rule", new SlottingRuleSelection(null, 5m, 4m), new SlottingRuleTarget("storage", null, 100), isActive: true, notes: null));
        Assert.Throws<ArgumentOutOfRangeException>(() => rule.Change("Rule", new SlottingRuleSelection(null, null, null), new SlottingRuleTarget("attic", null, 100), isActive: true, notes: null));
        Assert.ThrowsAny<ArgumentException>(() => rule.Change(" ", new SlottingRuleSelection(null, null, null), new SlottingRuleTarget("storage", null, 100), isActive: true, notes: null));
        Assert.Throws<ArgumentNullException>(() => rule.Change("Rule", null!, new SlottingRuleTarget("storage", null, 100), isActive: true, notes: null));
        Assert.Throws<ArgumentNullException>(() => rule.Change("Rule", new SlottingRuleSelection(null, null, null), null!, isActive: true, notes: null));
    }

    [Fact]
    public void TheSlottingLists_HoldEveryAcceptedValue()
    {
        Assert.Equal(["A", "B", "C"], WmsAbcClasses.All);
        Assert.Equal(["storage", "picking", "bulk", "receiving", "staging", "shipping", "quarantine", "transit"], WmsSlottingBinTypes.All);
    }
}
