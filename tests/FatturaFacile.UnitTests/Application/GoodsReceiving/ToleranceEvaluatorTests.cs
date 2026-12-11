// <copyright file="ToleranceEvaluatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.GoodsReceiving.Common;
using FatturaFacile.Domain.GoodsReceiving;
using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.UnitTests.Application.GoodsReceiving;

public sealed class ToleranceEvaluatorTests
{
    [Fact]
    public void Evaluate_AcceptsAnExactDelivery()
    {
        var result = Check(new DeliveryQuantities(10m, 0m, 10m, 0m), 0m, 0m, EnforcementModes.Warn, final: true);

        Assert.Equal((ToleranceStatuses.WithinTolerance, 0m), (result.Status, result.VariancePct));
    }

    [Theory]
    [InlineData(EnforcementModes.Warn, ToleranceStatuses.OverToleranceWarning)]
    [InlineData(EnforcementModes.BlockRequireBuyerApproval, ToleranceStatuses.OverToleranceBlocked)]
    public void Evaluate_FlagsAnOverDeliveryByTheMode(string mode, string expected)
    {
        var result = Check(new DeliveryQuantities(10m, 0m, 12m, 0m), 5m, 0m, mode, final: false);

        Assert.Equal((expected, 20m), (result.Status, result.VariancePct));
    }

    [Fact]
    public void Evaluate_AllowsAnOverDeliveryInsideTheTolerance()
        => Assert.Equal(ToleranceStatuses.WithinTolerance, Check(new DeliveryQuantities(10m, 0m, 10.4m, 0m), 5m, 0m, EnforcementModes.Warn, final: false).Status);

    [Fact]
    public void Evaluate_CountsTheEarlierReceiptsAndTheRejectedQuantity()
    {
        var result = Check(new DeliveryQuantities(10m, 6m, 6m, 2m), 0m, 0m, EnforcementModes.Warn, final: false);

        Assert.Equal((ToleranceStatuses.WithinTolerance, 0m), (result.Status, result.VariancePct));
    }

    [Theory]
    [InlineData(EnforcementModes.Warn, ToleranceStatuses.UnderToleranceWarning)]
    [InlineData(EnforcementModes.BlockRequireBuyerApproval, ToleranceStatuses.UnderToleranceBlocked)]
    public void Evaluate_FlagsAShortfallOnlyForAFinalDelivery(string mode, string expected)
    {
        var final = Check(new DeliveryQuantities(10m, 0m, 7m, 0m), 0m, 10m, mode, final: true);
        var partial = Check(new DeliveryQuantities(10m, 0m, 7m, 0m), 0m, 10m, mode, final: false);

        Assert.Equal((expected, -30m, ToleranceStatuses.WithinTolerance), (final.Status, final.VariancePct, partial.Status));
    }

    [Fact]
    public void Evaluate_ReadsAnAuthorisedBlockedLineAsAnApprovedOverride()
    {
        Assert.Equal(ToleranceStatuses.ApprovedOverride, Check(new DeliveryQuantities(10m, 0m, 12m, 0m), 5m, 0m, EnforcementModes.BlockRequireBuyerApproval, final: false, authorised: true).Status);
        Assert.Equal(ToleranceStatuses.OverToleranceWarning, Check(new DeliveryQuantities(10m, 0m, 12m, 0m), 5m, 0m, EnforcementModes.Warn, final: false, authorised: true).Status);
    }

    [Fact]
    public void Evaluate_HasNoVarianceWithoutAnOrderedQuantity()
        => Assert.Equal((ToleranceStatuses.WithinTolerance, 0m), (Check(new DeliveryQuantities(0m, 0m, 4m, 0m), 0m, 0m, EnforcementModes.Warn, final: false).Status, Check(new DeliveryQuantities(0m, 0m, 4m, 0m), 0m, 0m, EnforcementModes.Warn, final: false).VariancePct));

    [Fact]
    public void Evaluate_RefusesMissingArguments()
    {
        var tolerance = new EffectiveTolerance(0m, 0m, EnforcementModes.Warn, "tenant");

        Assert.Throws<ArgumentNullException>(() => ToleranceEvaluator.Evaluate(null!, tolerance, isFinalDelivery: false));
        Assert.Throws<ArgumentNullException>(() => ToleranceEvaluator.Evaluate(new DeliveryQuantities(1m, 0m, 1m, 0m), null!, isFinalDelivery: false));
    }

    [Fact]
    public void Round_KeepsFourDecimalsHalfAwayFromZero()
        => Assert.Equal((1.2346m, -1.2346m), (ToleranceEvaluator.Round(1.23455m), ToleranceEvaluator.Round(-1.23455m)));

    [Fact]
    public void TrackingRequirements_FollowTheItem()
    {
        var category = Guid.NewGuid();
        var lot = new StockItem(category, "L", "Lot");
        lot.Describe(null, null, null, "PCE", "lot");
        var serial = new StockItem(category, "S", "Serial");
        serial.Describe(null, null, null, "PCE", "serial");
        serial.SetLogistics(new StockItemLogistics(30, null, null, null, null, null, null, null));

        Assert.Equal(new TrackingRequirements(false, false, false), TrackingRequirements.Of(null));
        Assert.Equal(new TrackingRequirements(true, false, false), TrackingRequirements.Of(lot));
        Assert.Equal(new TrackingRequirements(false, true, true), TrackingRequirements.Of(serial));
    }

    private static ToleranceEvaluation Check(DeliveryQuantities quantities, decimal over, decimal under, string mode, bool final, bool authorised = false) =>
        ToleranceEvaluator.Evaluate(quantities, new EffectiveTolerance(over, under, mode, "tenant"), final, authorised);
}
