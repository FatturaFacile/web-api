// <copyright file="ReturnsEntitiesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Returns;

namespace FatturaFacile.UnitTests.Domain.Returns;

public sealed class ReturnsEntitiesTests
{
    private static readonly DateOnly Start = new(2026, 1, 10);
    private static readonly DateOnly End = new(2027, 1, 9);

    [Fact]
    public void Setting_StartsWithTheDefaultsAndChangesTheWindow()
    {
        var setting = new ReturnsSetting();
        var warehouse = Guid.NewGuid();
        setting.AssignTenant(Guid.NewGuid());

        setting.SetWindow(90);
        setting.SetOutletWarehouse(warehouse);
        setting.MarkReasonCodesSeeded();

        Assert.Equal((90, 730, 10m, 15, 20m, 35m), (setting.ReturnWindowDays, setting.WarrantyWindowDays, setting.DefaultRestockingFeePercent, setting.AdvanceReplacementSlaDays, setting.OutletDevaluationGradeBPercent, setting.OutletDevaluationGradeCPercent));
        Assert.Equal((warehouse, true), (setting.OutletWarehouseId, setting.ReasonCodesSeeded));
        setting.SetOutletWarehouse(null);
        Assert.Null(setting.OutletWarehouseId);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(3651)]
    public void Setting_RefusesAWindowOutOfRange(int days) =>
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => new ReturnsSetting().SetWindow(days));

    [Fact]
    public void Setting_AcceptsTheBoundsOfTheWindow()
    {
        var setting = new ReturnsSetting();

        setting.SetWindow(0);
        Assert.Equal(0, setting.ReturnWindowDays);
        setting.SetWindow(ReturnsSetting.MaxWindowDays);
        Assert.Equal(3650, setting.ReturnWindowDays);
    }

    [Fact]
    public void Reason_StartsActiveAndChangesItsLabelAndFlags()
    {
        var reason = new ReturnReasonCode(" broken ", " Broken ");
        reason.AssignTenant(Guid.NewGuid());

        Assert.Equal(("broken", "Broken", false, true), (reason.Code, reason.Label, reason.IsDefect, reason.IsActive));
        reason.Set("Broken parts", isDefect: true, isActive: true);
        Assert.Equal(("Broken parts", true), (reason.Label, reason.IsDefect));
        reason.Deactivate();
        Assert.False(reason.IsActive);
    }

    [Fact]
    public void Reason_RefusesABlankOrALongText()
    {
        _ = Assert.Throws<ArgumentException>(() => new ReturnReasonCode(" ", "Label"));
        _ = Assert.Throws<ArgumentException>(() => new ReturnReasonCode("code", string.Empty));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => new ReturnReasonCode(new string('a', 41), "Label"));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => new ReturnReasonCode("code", new string('a', 121)));
        _ = Assert.Throws<ArgumentException>(() => new ReturnReasonCode("code", "Label").Set(" ", isDefect: false, isActive: true));
    }

    [Fact]
    public void Warranty_StartsActiveWithFullCoverageAndWritesItsUnit()
    {
        var product = Guid.NewGuid();
        var contact = Guid.NewGuid();
        var invoice = Guid.NewGuid();
        var warranty = new Warranty(product, contact, Start, End);
        warranty.AssignTenant(Guid.NewGuid());

        warranty.SetUnit(invoice, " SN-1 ", " ");

        Assert.Equal((product, contact, Start, End), (warranty.ProductId, warranty.ContactId, warranty.StartsOn, warranty.EndsOn));
        Assert.Equal((invoice, "SN-1", null, WarrantyStatuses.Active, WarrantyCoverageTypes.Full, false), (warranty.InvoiceId, warranty.SerialNumber, warranty.LotNumber, warranty.Status, warranty.CoverageType, warranty.IsVoid));
    }

    [Fact]
    public void Warranty_ChangesCoverageAndPeriodAndIsVoided()
    {
        var warranty = new Warranty(Guid.NewGuid(), Guid.NewGuid(), Start, End);

        warranty.SetCoverage(WarrantyCoverageTypes.Parts, " Parts only ");
        warranty.Reschedule(Start.AddDays(1), End.AddDays(30));
        warranty.Void(" Sold unit returned ");

        Assert.Equal((WarrantyCoverageTypes.Parts, "Parts only", Start.AddDays(1), End.AddDays(30)), (warranty.CoverageType, warranty.CoverageTerms, warranty.StartsOn, warranty.EndsOn));
        Assert.Equal((WarrantyStatuses.Void, "Sold unit returned", true), (warranty.Status, warranty.VoidReason, warranty.IsVoid));
    }

    [Fact]
    public void Warranty_RefusesAnImpossiblePeriodAnUnknownCoverageAndABlankReason()
    {
        _ = Assert.Throws<ArgumentException>(() => new Warranty(Guid.NewGuid(), Guid.NewGuid(), End, Start));
        var warranty = new Warranty(Guid.NewGuid(), Guid.NewGuid(), Start, End);

        _ = Assert.Throws<ArgumentException>(() => warranty.Reschedule(End, Start));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => warranty.SetCoverage("everything", null));
        _ = Assert.Throws<ArgumentException>(() => warranty.Void(" "));
    }

    [Fact]
    public void Vocabularies_ListTheirValuesAndRecogniseThem()
    {
        Assert.Equal(["active", "void"], WarrantyStatuses.All);
        Assert.Equal(["full", "parts", "labor", "limited"], WarrantyCoverageTypes.All);
        Assert.True(WarrantyStatuses.IsValid("void"));
        Assert.False(WarrantyStatuses.IsValid("gone"));
        Assert.False(WarrantyStatuses.IsValid(null));
        Assert.True(WarrantyCoverageTypes.IsValid("limited"));
        Assert.False(WarrantyCoverageTypes.IsValid("all"));
        Assert.False(WarrantyCoverageTypes.IsValid(null));
    }

    [Fact]
    public void DefaultReasons_AreElevenUniqueCodes()
    {
        Assert.Equal(11, ReturnReasonDefaults.All.Count);
        Assert.Equal(11, ReturnReasonDefaults.All.Select(r => r.Code).Distinct(StringComparer.Ordinal).Count());
        Assert.Equal(["damaged_in_transit", "defective", "doa", "warranty_defect"], ReturnReasonDefaults.All.Where(r => r.IsDefect).Select(r => r.Code).Order(StringComparer.Ordinal));
    }
}
