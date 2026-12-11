// <copyright file="GoodsReceivingEntitiesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.GoodsReceiving;

namespace FatturaFacile.UnitTests.Domain.GoodsReceiving;

public sealed class GoodsReceivingEntitiesTests
{
    private static readonly DateOnly Day = new(2026, 6, 15);

    [Fact]
    public void Receipt_StartsAsADraftAndWritesItsHeader()
    {
        var order = Guid.NewGuid();
        var supplier = Guid.NewGuid();
        var warehouse = Guid.NewGuid();
        var receipt = new GoodsReceivingReceipt("GRN-2026-0001", order, supplier);
        receipt.AssignTenant(Guid.NewGuid());

        receipt.WriteHeader(order, supplier, warehouse, new GoodsReceivingHeader(" DDT-9 ", Day, Day, " DHL ", null, 3, PackageConditions.Wet, "Rain", "Notes"));
        receipt.SetWarnings("[]");

        Assert.Equal((ReceiptStatuses.Draft, "DDT-9", "DHL", 3, PackageConditions.Wet, warehouse), (receipt.Status, receipt.SupplierDdtNumber, receipt.CarrierName, receipt.PackageCount, receipt.PackageCondition, receipt.WarehouseId));
        Assert.Equal(("[]", "Rain", "Notes"), (receipt.ToleranceWarnings, receipt.PackageConditionNotes, receipt.Notes));
        Assert.Null(receipt.TrackingNumber);
        Assert.Null(receipt.ToleranceDecision);
        receipt.SetWarnings(" ");
        Assert.Null(receipt.ToleranceWarnings);
    }

    [Fact]
    public void Receipt_RefusesAnUnknownPackageConditionAndALongNumber()
    {
        var receipt = new GoodsReceivingReceipt("GRN-1", Guid.NewGuid(), Guid.NewGuid());

        Assert.Throws<ArgumentOutOfRangeException>(() => receipt.WriteHeader(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), new GoodsReceivingHeader("D", null, Day, null, null, 1, "broken", null, null)));
        Assert.Throws<ArgumentOutOfRangeException>(() => new GoodsReceivingReceipt(new string('n', 41), Guid.NewGuid(), Guid.NewGuid()));
        Assert.Throws<ArgumentNullException>(() => receipt.WriteHeader(Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid(), null!));
    }

    [Fact]
    public void Line_RoutesTheAcceptedGoodsToQuarantineWhenInspected()
    {
        var item = Guid.NewGuid();
        var line = new GoodsReceivingLine(Guid.NewGuid(), Guid.NewGuid(), 2);

        line.SetQuantities(item, 10m, 2m, 5m, 1m, quarantine: true, "PCE");
        line.SetTolerance(ToleranceStatuses.OverToleranceWarning, 12.5m, 5m, 1m, EnforcementModes.Warn, isFinalDelivery: true);
        line.SetPlacement(Guid.NewGuid(), "Dock");

        Assert.Equal((0m, 4m, 1m, QualityStatuses.PendingInspection, true), (line.AcceptedQuantity, line.QuarantinedQuantity, line.RejectedQuantity, line.QualityStatus, line.RequiresQualityControl));
        Assert.Equal((ToleranceStatuses.OverToleranceWarning, 12.5m, true, "Dock", 2), (line.ToleranceStatus, line.VariancePct, line.IsFinalDelivery, line.Notes, line.LineNumber));

        line.SetQuantities(null, 10m, 0m, 5m, 0m, quarantine: false, null);

        Assert.Equal((5m, 0m, QualityStatuses.NotRequired, false), (line.AcceptedQuantity, line.QuarantinedQuantity, line.QualityStatus, line.RequiresQualityControl));
        Assert.Null(line.ItemId);
    }

    [Fact]
    public void Line_RefusesAnUnknownToleranceStatusAndMode()
    {
        var line = new GoodsReceivingLine(Guid.NewGuid(), Guid.NewGuid(), 1);

        Assert.Throws<ArgumentOutOfRangeException>(() => line.SetTolerance("broken", 0m, 0m, 0m, EnforcementModes.Warn, isFinalDelivery: false));
        Assert.Throws<ArgumentOutOfRangeException>(() => line.SetTolerance(ToleranceStatuses.WithinTolerance, 0m, 0m, 0m, "broken", isFinalDelivery: false));
    }

    [Fact]
    public void Tracking_TrimsAndStoresTheCharacteristics()
    {
        var part = new GoodsReceivingTracking(Guid.NewGuid(), 3m);
        var location = Guid.NewGuid();

        part.Describe(" L1 ", " ", Day, Day.AddDays(-1), location);

        Assert.Equal(("L1", null, Day, Day.AddDays(-1), location, 3m), (part.LotNumber, part.SerialNumber, part.ExpirationDate, part.ManufacturingDate, part.StorageLocationId, part.Quantity));
        Assert.Throws<ArgumentOutOfRangeException>(() => part.Describe(new string('l', 81), null, null, null, null));
    }

    [Fact]
    public void ToleranceSetting_SetsTheValuesAndRefusesAnUnknownScopeOrMode()
    {
        var setting = new GoodsReceivingToleranceSetting(DeliveryToleranceScopes.Supplier, Guid.NewGuid());

        setting.Set(5m, 2m, EnforcementModes.BlockRequireBuyerApproval);

        Assert.Equal((5m, 2m, EnforcementModes.BlockRequireBuyerApproval), (setting.OverDeliveryTolerancePct, setting.UnderDeliveryTolerancePct, setting.EnforcementMode));
        Assert.Throws<ArgumentOutOfRangeException>(() => setting.Set(1m, 1m, "broken"));
        Assert.Throws<ArgumentOutOfRangeException>(() => new GoodsReceivingToleranceSetting("broken", null));
    }

    [Fact]
    public void QcRule_StartsRequiredAndRefusesAnUnknownScope()
    {
        var rule = new GoodsReceivingQcRule(QcScopes.ItemCategory, Guid.NewGuid());

        Assert.True(rule.IsRequired);
        rule.Set(isRequired: false, " Skip ");
        Assert.Equal((false, "Skip"), (rule.IsRequired, rule.Notes));
        Assert.Throws<ArgumentOutOfRangeException>(() => new GoodsReceivingQcRule("broken", Guid.NewGuid()));
    }

    [Fact]
    public void Vocabularies_KnowTheirValues()
    {
        Assert.True(ReceiptStatuses.IsValid("draft"));
        Assert.False(ReceiptStatuses.IsValid(null));
        Assert.True(PackageConditions.IsValid("tampered"));
        Assert.False(QualityStatuses.IsValid("x"));
        Assert.True(EnforcementModes.IsValid("warn"));
        Assert.True(DeliveryToleranceScopes.IsValid("tenant"));
        Assert.True(QcScopes.IsValid("supplier"));
        Assert.Equal(6, ToleranceStatuses.All.Count);
    }

    [Theory]
    [InlineData(ToleranceStatuses.OverToleranceBlocked, true, false, true)]
    [InlineData(ToleranceStatuses.UnderToleranceBlocked, true, false, false)]
    [InlineData(ToleranceStatuses.OverToleranceWarning, false, true, true)]
    [InlineData(ToleranceStatuses.UnderToleranceWarning, false, true, false)]
    [InlineData(ToleranceStatuses.WithinTolerance, false, false, false)]
    [InlineData(ToleranceStatuses.ApprovedOverride, false, false, false)]
    public void ToleranceStatuses_ClassifyTheOutcome(string status, bool blocked, bool warning, bool over)
        => Assert.Equal((blocked, warning, over), (ToleranceStatuses.IsBlocked(status), ToleranceStatuses.IsWarning(status), ToleranceStatuses.IsOver(status)));
}
