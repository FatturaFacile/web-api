// <copyright file="InventoryShelfLifeErrorsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.ShelfLife;
using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.UnitTests.Application.Inventory;

public sealed class InventoryShelfLifeErrorsTests
{
    [Fact]
    public void Errors_CarryTheirCodesFieldsAndMessages()
    {
        var scope = InventoryShelfLifeErrors.NoScope();
        var minimum = InventoryShelfLifeErrors.NoMinimum();

        Assert.Equal((InventoryShelfLifeErrors.ScopeRequired, "customer_id", InventoryShelfLifeErrors.CustomerRequiredMessage), (scope.Code, scope.Field, scope.Message));
        Assert.Equal((InventoryShelfLifeErrors.MinimumRequired, "min_residual_days", InventoryShelfLifeErrors.DaysRequiredMessage), (minimum.Code, minimum.Field, minimum.Message));
    }

    [Fact]
    public void Applier_RefusesARuleWithoutScopeOrMinimum_AndChecksItsArguments()
    {
        var rule = new CustomerShelfLifeRule();

        _ = Assert.Throws<ArgumentNullException>(() => ShelfLifeRuleApplier.Apply(null!, new CreateShelfLifeRuleCommand()));
        _ = Assert.Throws<ArgumentNullException>(() => ShelfLifeRuleApplier.Apply(rule, null!));
        var noScope = Assert.Throws<FatturaFacile.Domain.Exceptions.FieldRuleViolationException>(() => ShelfLifeRuleApplier.Apply(rule, new CreateShelfLifeRuleCommand()));
        Assert.Equal(InventoryShelfLifeErrors.ScopeRequired, noScope.Code);
        var noMinimum = Assert.Throws<FatturaFacile.Domain.Exceptions.FieldRuleViolationException>(() => ShelfLifeRuleApplier.Apply(rule, new CreateShelfLifeRuleCommand { SalesChannel = new("B2B") }));
        Assert.Equal(InventoryShelfLifeErrors.MinimumRequired, noMinimum.Code);
    }

    [Fact]
    public void Applier_KeepsWhatWasNotSent_AndClearsWhatWasSentAsNull()
    {
        var rule = new CustomerShelfLifeRule();
        ShelfLifeRuleApplier.Apply(rule, new CreateShelfLifeRuleCommand { SalesChannel = new("GDO"), MinResidualDays = new(20), MinResidualPercent = new(10m), Notes = new("n") });

        ShelfLifeRuleApplier.Apply(rule, new UpdateShelfLifeRuleCommand(rule.Id) { MinResidualPercent = new(null), Notes = new(null), Priority = new(null), IsActive = new(null) });

        Assert.Equal((20, null, null, 0, true, "GDO"), (rule.MinResidualDays, rule.MinResidualPercent, rule.Notes, rule.Priority, rule.IsActive, rule.SalesChannel));
    }
}
