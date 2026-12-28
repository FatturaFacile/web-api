// <copyright file="GroupLotTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.GroupConsolidation;
using FatturaFacile.Domain.GroupConsolidation;

namespace FatturaFacile.UnitTests.GroupConsolidation;

/// <summary>Tests of the lots and of their validation.</summary>
public sealed class GroupLotTests
{
    /// <summary>A fixed asset reverses the depreciation charged on the gain, at most for its life.</summary>
    [Fact]
    public void Apply_ComputesAFixedAsset()
    {
        var lot = new InventoryProfitLot { Kind = "fixed_asset", RemainingValue = 100m, SellerCarryingValue = 60m, UsefulLifeYears = 4, YearsElapsed = 9m, BuyerTaxRatePct = 25m };

        GroupLotCalculator.Apply(lot);

        Assert.Equal(40m, lot.UpiAmount);
        Assert.Equal(40m, lot.SellerMarginPct);
        Assert.Equal(40m, lot.DepreciationAdjustment);
        Assert.Equal(0m, lot.DtaAmount);
    }

    /// <summary>A margin stays within what can be stored.</summary>
    [Fact]
    public void ClampMargin_Bounds() => Assert.Equal(-999.9999m, GroupLotCalculator.ClampMargin(-5000m));

    /// <summary>A new lot needs its fields; a change only checks what is sent.</summary>
    [Fact]
    public void Validator_DependsOnCreation()
    {
        var validator = new SaveLotCommandValidator();

        var created = validator.Validate(new SaveLotCommand());
        var changed = validator.Validate(new SaveLotCommand { LotId = Guid.NewGuid() });
        var wrong = validator.Validate(new SaveLotCommand { LotId = Guid.NewGuid(), UsefulLifeYears = new(61), Kind = new("x") });

        Assert.Equal(["buyer_node_id", "item_reference", "kind", "seller_node_id"], created.Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
        Assert.True(changed.IsValid);
        Assert.Equal(["kind", "useful_life_years"], wrong.Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
    }

    /// <summary>A write-down needs an amount and a reason.</summary>
    [Fact]
    public void ImpairmentValidator_RequiresAmountAndReason()
    {
        var result = new RecordImpairmentCommandValidator().Validate(new RecordImpairmentCommand(Guid.NewGuid(), Guid.NewGuid(), Amount: null, Reason: " ", FiscalYear: 1900));

        Assert.Equal(["amount", "fiscal_year", "reason"], result.Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
    }
}
