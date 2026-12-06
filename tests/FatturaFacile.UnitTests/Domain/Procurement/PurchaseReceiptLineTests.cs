// <copyright file="PurchaseReceiptLineTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.UnitTests.Domain.Procurement;

public sealed class PurchaseReceiptLineTests
{
    [Fact]
    public void Constructor_KeepsTheQuantitiesAndStartsWithoutInspection()
    {
        var receipt = Guid.NewGuid();
        var line = Guid.NewGuid();

        var row = new PurchaseReceiptLine(receipt, line, 10m, 8m, 2m);

        Assert.Equal((receipt, line, 10m, 8m, 2m), (row.PurchaseReceiptId, row.PurchaseOrderLineId, row.QuantityReceived, row.QuantityAccepted, row.QuantityRejected));
        Assert.Equal(PurchaseReceiptLine.NotRequiredInspection, row.InspectionStatus);
        Assert.Equal(8m, row.Returnable);
    }

    [Fact]
    public void AssignTenant_StoresTheTenant()
    {
        var row = new PurchaseReceiptLine(Guid.NewGuid(), Guid.NewGuid(), 1m, 1m, 0m);
        var tenant = Guid.NewGuid();

        row.AssignTenant(tenant);

        Assert.Equal(tenant, row.TenantId);
    }

    [Fact]
    public void Trace_StoresTheTraceabilityAndTrimsTheTexts()
    {
        var row = new PurchaseReceiptLine(Guid.NewGuid(), Guid.NewGuid(), 1m, 1m, 0m);
        var location = Guid.NewGuid();

        row.Trace(" L1 ", " S1 ", "[\"S1\",\"S2\"]", location, " Damaged ");

        Assert.Equal(("L1", "S1", "[\"S1\",\"S2\"]", location, "Damaged"), (row.LotNumber, row.SerialNumber, row.SerialNumbers, row.WarehouseLocationId, row.RejectionReason));
        row.Trace(" ", null, null, null, null);
        Assert.Null(row.LotNumber);
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => row.Trace(new string('x', PurchaseReceiptLine.IdentifierMaxLength + 1), null, null, null, null));
    }

    [Theory]
    [InlineData(true, "pending")]
    [InlineData(false, "not_required")]
    public void Value_StoresTheCostAndTheInspectionState(bool inspection, string expected)
    {
        var row = new PurchaseReceiptLine(Guid.NewGuid(), Guid.NewGuid(), 1m, 1m, 0m);

        row.Value(7.5m, inspection);

        Assert.Equal((7.5m, expected), (row.UnitCost, row.InspectionStatus));
    }

    [Fact]
    public void RecordReturned_AddsToTheReturnedQuantityAndLowersWhatCanBeReturned()
    {
        var row = new PurchaseReceiptLine(Guid.NewGuid(), Guid.NewGuid(), 10m, 10m, 0m);

        row.RecordReturned(4m);
        row.RecordReturned(1m);

        Assert.Equal((5m, 5m), (row.QuantityReturned, row.Returnable));
    }
}
