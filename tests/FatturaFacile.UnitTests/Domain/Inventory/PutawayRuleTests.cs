// <copyright file="PutawayRuleTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.UnitTests.Domain.Inventory;

public sealed class PutawayRuleTests
{
    [Fact]
    public void NewRule_IsActive_WithTheDefaultPriority()
    {
        var warehouse = Guid.CreateVersion7();

        var rule = new PutawayRule(warehouse, PutawayRule.Consolidate);

        Assert.Equal((warehouse, PutawayRule.Consolidate, PutawayRule.DefaultPriority, true), (rule.WarehouseId, rule.Strategy, rule.Priority, rule.IsActive));
        Assert.Null(rule.StockItemId);
    }

    [Fact]
    public void Specificity_RanksItemRulesBeforeCategoryRulesBeforeGenericOnes()
    {
        var item = new PutawayRule(Guid.CreateVersion7(), PutawayRule.FixedLocation);
        var category = new PutawayRule(Guid.CreateVersion7(), PutawayRule.FixedLocation);
        var generic = new PutawayRule(Guid.CreateVersion7(), PutawayRule.FixedLocation);
        var both = new PutawayRule(Guid.CreateVersion7(), PutawayRule.FixedLocation);
        item.Scope(Guid.CreateVersion7(), null, null, null, null);
        category.Scope(null, Guid.CreateVersion7(), null, null, null);
        both.Scope(Guid.CreateVersion7(), Guid.CreateVersion7(), null, null, null);

        Assert.Equal([0, 1, 2, 0], [item.Specificity, category.Specificity, generic.Specificity, both.Specificity]);
    }

    [Fact]
    public void ReviseScopeAndTarget_StoreTheirValues()
    {
        var rule = new PutawayRule(Guid.CreateVersion7(), PutawayRule.FixedLocation);
        var warehouse = Guid.CreateVersion7();
        var item = Guid.CreateVersion7();
        var category = Guid.CreateVersion7();
        var zone = Guid.CreateVersion7();
        var bin = Guid.CreateVersion7();
        var tenant = Guid.CreateVersion7();

        rule.Revise(warehouse, PutawayRule.EmptyBin, 7, isActive: false);
        rule.Scope(item, category, "A", "chilled", "pallet");
        rule.Target(zone, bin, "bulk");
        rule.AssignTenant(tenant);

        Assert.Equal((warehouse, PutawayRule.EmptyBin, 7, false), (rule.WarehouseId, rule.Strategy, rule.Priority, rule.IsActive));
        Assert.Equal((item, category, "A", "chilled", "pallet"), (rule.StockItemId, rule.CategoryId, rule.AbcClass, rule.TemperatureControl, rule.PackagingUnit));
        Assert.Equal((zone, bin, "bulk", tenant), (rule.TargetZoneId, rule.TargetBinId, rule.BinType, rule.TenantId));
    }

    [Fact]
    public void Revise_NeedsAStrategy()
    {
        var rule = new PutawayRule(Guid.CreateVersion7(), PutawayRule.FixedLocation);

        Assert.Throws<ArgumentException>(() => rule.Revise(Guid.CreateVersion7(), " ", 1, isActive: true));
    }
}
