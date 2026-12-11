// <copyright file="CustomerShelfLifeRuleTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.UnitTests.Domain.Inventory;

public sealed class CustomerShelfLifeRuleTests
{
    [Fact]
    public void NewRule_WarnsAndMeasuresAtShipment_AndIsActive()
    {
        var rule = new CustomerShelfLifeRule();

        Assert.Equal((CustomerShelfLifeRule.WarnWithOverride, CustomerShelfLifeRule.ShipmentDate, 0, true), (rule.EnforcementMode, rule.ReferenceDateType, rule.Priority, rule.IsActive));
        Assert.Null(rule.CustomerId);
        Assert.Null(rule.SalesChannel);
        Assert.Null(rule.MinResidualDays);
        Assert.Equal(6, rule.SpecificityTier);
    }

    [Fact]
    public void Setters_StoreTheirValues()
    {
        var rule = new CustomerShelfLifeRule();
        var customer = Guid.CreateVersion7();
        var item = Guid.CreateVersion7();
        var category = Guid.CreateVersion7();
        var tenant = Guid.CreateVersion7();

        rule.AssignTenant(tenant);
        rule.ApplyTo(customer, "GDO");
        rule.Narrow(item, category);
        rule.Require(30, 12.5m);
        rule.Enforce(CustomerShelfLifeRule.HardBlock, CustomerShelfLifeRule.DeliveryDate);
        rule.Configure(-5, isActive: false, "note");

        Assert.Equal((tenant, customer, "GDO", item, category), (rule.TenantId, rule.CustomerId, rule.SalesChannel, rule.StockItemId, rule.StockItemCategoryId));
        Assert.Equal((30, 12.5m, "hard_block", "delivery_date", -5, false, "note"), (rule.MinResidualDays, rule.MinResidualPercent, rule.EnforcementMode, rule.ReferenceDateType, rule.Priority, rule.IsActive, rule.Notes));
    }

    [Theory]
    [InlineData(true, true, true, 1)]
    [InlineData(true, true, false, 1)]
    [InlineData(true, false, true, 2)]
    [InlineData(true, false, false, 3)]
    [InlineData(false, true, true, 4)]
    [InlineData(false, true, false, 4)]
    [InlineData(false, false, true, 5)]
    [InlineData(false, false, false, 6)]
    public void SpecificityTier_RanksTheMostSpecificRuleFirst(bool customer, bool item, bool category, int tier)
    {
        var rule = new CustomerShelfLifeRule();
        rule.ApplyTo(customer ? Guid.CreateVersion7() : null, customer ? null : "B2B");
        rule.Narrow(item ? Guid.CreateVersion7() : null, category ? Guid.CreateVersion7() : null);

        Assert.Equal(tier, rule.SpecificityTier);
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("  ")]
    public void Enforce_RefusesABlankMode(string? mode)
    {
        var rule = new CustomerShelfLifeRule();

        _ = Assert.ThrowsAny<ArgumentException>(() => rule.Enforce(mode!, CustomerShelfLifeRule.OrderDate));
        _ = Assert.ThrowsAny<ArgumentException>(() => rule.Enforce(CustomerShelfLifeRule.HardBlock, mode!));
    }
}
