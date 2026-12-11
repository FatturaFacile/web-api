// <copyright file="StockReorderRuleTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.UnitTests.Domain.Inventory;

public sealed class StockReorderRuleTests
{
    [Fact]
    public void NewRule_HasTheDefaultLeadTime_AndTriggersRequisitions()
    {
        var warehouse = Guid.CreateVersion7();
        var item = Guid.CreateVersion7();

        var rule = new StockReorderRule(warehouse, item);

        Assert.Equal((warehouse, item, StockReorderRule.DefaultLeadTimeDays, true), (rule.WarehouseId, rule.StockItemId, rule.LeadTimeDays, rule.AutoTriggerRequisition));
        Assert.Null(rule.PreferredSupplierId);
        Assert.Null(rule.BelowMinimumSince);
    }

    [Fact]
    public void Setters_StoreTheirValues()
    {
        var rule = new StockReorderRule(Guid.CreateVersion7(), Guid.CreateVersion7());
        var warehouse = Guid.CreateVersion7();
        var supplier = Guid.CreateVersion7();
        var tenant = Guid.CreateVersion7();
        var company = Guid.CreateVersion7();
        var since = new DateTime(2026, 12, 1, 8, 0, 0, DateTimeKind.Utc);

        rule.MoveTo(warehouse);
        rule.SetLevels(5m, 10m, 50m, 20m);
        rule.SetSupply(14, supplier, autoTriggerRequisition: false);
        rule.TrackBelowMinimum(since);
        rule.AssignTenant(tenant);
        rule.AssignCompany(company);

        Assert.Equal((warehouse, 5m, 10m, 50m, 20m), (rule.WarehouseId, rule.MinStockLevel, rule.ReorderPoint, rule.MaxStockLevel, rule.EconomicOrderQuantity));
        Assert.Equal((14, supplier, false, since), (rule.LeadTimeDays, rule.PreferredSupplierId, rule.AutoTriggerRequisition, rule.BelowMinimumSince));
        Assert.Equal((tenant, company), (rule.TenantId, rule.CompanyId));
        rule.TrackBelowMinimum(null);
        Assert.Null(rule.BelowMinimumSince);
    }
}
