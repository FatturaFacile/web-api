// <copyright file="StockLotTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.UnitTests.Domain.Inventory;

public sealed class StockLotTests
{
    private static readonly DateOnly Today = new(2026, 6, 1);

    [Fact]
    public void Renumber_ChangesTheNumber_AndRefusesABlankOne()
    {
        var lot = new StockLot(Guid.NewGuid(), "OLD");

        lot.Renumber("NEW");

        Assert.Equal("NEW", lot.LotNumber);
        _ = Assert.Throws<ArgumentException>(() => lot.Renumber(" "));
    }

    [Fact]
    public void SetProductionDates_FillsTheMissingOneFromTheOther()
    {
        var lot = new StockLot(Guid.NewGuid(), "L");

        lot.SetProductionDates(new DateOnly(2026, 1, 1), null, new DateOnly(2026, 5, 1));
        Assert.Equal(new DateOnly(2026, 1, 1), lot.ProductionDate);
        Assert.Equal(new DateOnly(2026, 5, 1), lot.RemovalAlertDate);

        lot.SetProductionDates(null, new DateOnly(2026, 2, 2), null);
        Assert.Equal(new DateOnly(2026, 2, 2), lot.ManufacturingDate);
        Assert.Null(lot.RemovalAlertDate);

        lot.SetProductionDates(new DateOnly(2026, 3, 3), new DateOnly(2026, 4, 4), null);
        Assert.Equal(new DateOnly(2026, 3, 3), lot.ManufacturingDate);
        Assert.Equal(new DateOnly(2026, 4, 4), lot.ProductionDate);
    }

    [Fact]
    public void SetDates_KeepsAnExistingProductionDate_AndFillsAnEmptyOne()
    {
        var lot = new StockLot(Guid.NewGuid(), "L");

        lot.SetDates("S-1", new DateOnly(2026, 1, 1), new DateOnly(2026, 8, 1), new DateOnly(2026, 7, 1), new DateTime(2026, 1, 5, 0, 0, 0, DateTimeKind.Utc));
        lot.SetDates("S-2", new DateOnly(2026, 2, 1), null, null, null);

        Assert.Equal("S-2", lot.SupplierLotNumber);
        Assert.Equal(new DateOnly(2026, 1, 1), lot.ProductionDate);
        Assert.Equal(new DateOnly(2026, 2, 1), lot.ManufacturingDate);
        Assert.Null(lot.ExpirationDate);
        Assert.Null(lot.ReceivedAt);
    }

    [Fact]
    public void SetOrigin_RefusesABlankLevel()
    {
        var lot = new StockLot(Guid.NewGuid(), "L");
        var product = Guid.NewGuid();
        var supplier = Guid.NewGuid();

        lot.SetOrigin(product, supplier, StockLot.LevelPackaged, "SSCC");

        Assert.Equal(product, lot.ProductId);
        Assert.Equal(supplier, lot.SupplierId);
        Assert.Equal("packaged", lot.LotLevel);
        Assert.Equal("SSCC", lot.SerialOrSscc);
        _ = Assert.Throws<ArgumentException>(() => lot.SetOrigin(null, null, " ", null));
    }

    [Fact]
    public void SetCertification_StoresTheReferencesTheBlockReasonAndTheNotes()
    {
        var lot = new StockLot(Guid.NewGuid(), "L");

        lot.SetCertification("organic", "C-1", new DateOnly(2026, 1, 1), "COA-1", "why", "notes");

        Assert.Equal("organic", lot.CertificationScheme);
        Assert.Equal("C-1", lot.CertificationReference);
        Assert.Equal(new DateOnly(2026, 1, 1), lot.CertificationDate);
        Assert.Equal("COA-1", lot.CoaReference);
        Assert.Equal("why", lot.BlockReason);
        Assert.Equal("notes", lot.Notes);
    }

    [Theory]
    [InlineData(null, "quarantine", true, "quarantine")]
    [InlineData(null, "blocked", true, "blocked")]
    [InlineData(null, "released", false, "released")]
    [InlineData(null, "expired", true, "expired")]
    [InlineData(true, null, true, "quarantine")]
    [InlineData(false, null, false, "released")]
    [InlineData(null, null, false, "released")]
    public void Classify_KeepsTheStatusAndTheFlagInStep(bool? flag, string? status, bool expectedFlag, string expectedStatus)
    {
        var lot = new StockLot(Guid.NewGuid(), "L");

        lot.Classify(flag, status);

        Assert.Equal(expectedFlag, lot.IsQuarantined);
        Assert.Equal(expectedStatus, lot.ComplianceStatus);
    }

    [Fact]
    public void Classify_WithNothingSent_KeepsTheStatusOfALotThatHasOne_AndDerivesOneOtherwise()
    {
        var withStatus = new StockLot(Guid.NewGuid(), "A");
        withStatus.SetStatus(isQuarantined: false, StockLot.ComplianceRecalled);
        var flagOnly = new StockLot(Guid.NewGuid(), "B");
        flagOnly.SetStatus(isQuarantined: true, complianceStatus: null);

        withStatus.Classify(null, null);
        flagOnly.Classify(null, null);

        Assert.Equal("recalled", withStatus.ComplianceStatus);
        Assert.Equal("quarantine", flagOnly.ComplianceStatus);
    }

    [Fact]
    public void Block_AndRelease_ToggleTheRestriction()
    {
        var lot = new StockLot(Guid.NewGuid(), "L");
        var user = Guid.NewGuid();
        var now = new DateTime(2026, 6, 1, 8, 0, 0, DateTimeKind.Utc);

        lot.Block(StockLot.ComplianceBlocked, "recall", user, now);
        lot.Block(StockLot.ComplianceQuarantine, null, user, now);

        Assert.True(lot.IsQuarantined);
        Assert.Equal("quarantine", lot.ComplianceStatus);
        Assert.Equal("recall", lot.BlockReason);
        Assert.Equal(now, lot.BlockedAt);
        Assert.Equal(user, lot.BlockedBy);
        _ = Assert.Throws<ArgumentException>(() => lot.Block(" ", null, null, now));

        lot.Release("fine");
        lot.Release("again");

        Assert.False(lot.IsQuarantined);
        Assert.Equal("released", lot.ComplianceStatus);
        Assert.Null(lot.BlockReason);
        Assert.Null(lot.BlockedAt);
        Assert.Null(lot.BlockedBy);
        Assert.Equal("[Released] fine\n[Released] again", lot.Notes);
        lot.Release(null);
        Assert.Equal("[Released] fine\n[Released] again", lot.Notes);
    }

    [Fact]
    public void EffectiveComplianceStatus_TurnsAReleasedLotPastItsExpiryIntoAnExpiredOne()
    {
        var expired = new StockLot(Guid.NewGuid(), "A");
        expired.SetDates(null, null, Today.AddDays(-1), null, null);
        var fresh = new StockLot(Guid.NewGuid(), "B");
        fresh.SetDates(null, null, Today, null, null);
        var quarantined = new StockLot(Guid.NewGuid(), "C");
        quarantined.SetDates(null, null, Today.AddDays(-9), null, null);
        quarantined.Block(StockLot.ComplianceQuarantine, null, null, DateTime.UtcNow);
        var flagOnly = new StockLot(Guid.NewGuid(), "D");
        flagOnly.SetStatus(isQuarantined: true, complianceStatus: null);
        var unclassified = new StockLot(Guid.NewGuid(), "E");

        Assert.Equal("expired", expired.EffectiveComplianceStatus(Today));
        Assert.Equal("released", fresh.EffectiveComplianceStatus(Today));
        Assert.Equal("quarantine", quarantined.EffectiveComplianceStatus(Today));
        Assert.Equal("quarantine", flagOnly.EffectiveComplianceStatus(Today));
        Assert.Equal("released", unclassified.EffectiveComplianceStatus(Today));
    }

    [Fact]
    public void MoveToQuarantine_RecordsWhereAndWhy()
    {
        var lot = new StockLot(Guid.NewGuid(), "L");
        var bin = Guid.NewGuid();
        var now = DateTime.UtcNow;

        lot.MoveToQuarantine(bin, "lab", now);

        Assert.Equal(bin, lot.QuarantineLocationId);
        Assert.Equal("lab", lot.QuarantineReason);
        Assert.Equal(now, lot.QuarantinedAt);
    }

    [Fact]
    public void SerialNumber_RestrictsAndClearsItsCompliance_AndStoresTheWarranty()
    {
        var serial = new StockSerialNumber(Guid.NewGuid(), "SN-1");
        var user = Guid.NewGuid();
        var now = DateTime.UtcNow;

        serial.Restrict(StockLot.ComplianceBlocked, "recall", user, now);
        Assert.Equal("blocked", serial.ComplianceStatus);
        Assert.Equal("recall", serial.BlockReason);
        Assert.Equal(user, serial.BlockedBy);
        Assert.Equal(now, serial.BlockedAt);
        _ = Assert.Throws<ArgumentException>(() => serial.Restrict(" ", null, null, now));

        serial.ClearRestriction();
        serial.SetWarranty(new DateOnly(2026, 1, 1), new DateOnly(2027, 1, 1));

        Assert.Equal("released", serial.ComplianceStatus);
        Assert.Null(serial.BlockReason);
        Assert.Null(serial.BlockedAt);
        Assert.Null(serial.BlockedBy);
        Assert.Equal(new DateOnly(2027, 1, 1), serial.WarrantyEndDate);
        Assert.Equal(new DateOnly(2026, 1, 1), serial.WarrantyStartDate);
    }

    [Fact]
    public void LotLink_DescribesTheConsumption()
    {
        var lot = Guid.NewGuid();
        var component = Guid.NewGuid();
        var link = new StockLotLink(lot, component);
        var order = Guid.NewGuid();

        link.Describe(2.5m, order, "mixed");
        link.AssignTenant(Guid.NewGuid());

        Assert.Equal(lot, link.LotId);
        Assert.Equal(component, link.ComponentLotId);
        Assert.Equal(2.5m, link.QuantityConsumed);
        Assert.Equal(order, link.ProductionOrderId);
        Assert.Equal("mixed", link.Notes);
        Assert.NotNull(link.TenantId);
    }
}
