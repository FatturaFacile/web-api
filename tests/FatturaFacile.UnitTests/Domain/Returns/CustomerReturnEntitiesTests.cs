// <copyright file="CustomerReturnEntitiesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Returns;

namespace FatturaFacile.UnitTests.Domain.Returns;

public sealed class CustomerReturnEntitiesTests
{
    private static readonly DateOnly Day = new(2026, 3, 1);

    [Fact]
    public void Return_StartsRequestedAndFollowsItsWorkflow()
    {
        var customerReturn = new CustomerReturn(Guid.NewGuid(), "CRMA-2026-0001", "RMA-BC-X", "defective", Day);
        var warehouse = Guid.NewGuid();
        var at = new DateTime(2026, 3, 2, 10, 0, 0, DateTimeKind.Utc);
        var invoice = Guid.NewGuid();
        customerReturn.AssignTenant(Guid.NewGuid());
        customerReturn.SetSources(invoice, null, null, null);
        customerReturn.SetShipment(CustomerReturnChannels.PortalB2C, "DHL", "TRK-1");
        customerReturn.SetNotes("Broken", null, ["https://photos/1.jpg"]);
        customerReturn.RecordEligibility(new ReturnEligibilityFacts(true, true, 5, false, 0m, 0m, 100m, 100m), windowOverridden: false);

        Assert.Equal((CustomerReturnStatuses.Requested, invoice, "DHL", "TRK-1", CustomerReturnChannels.PortalB2C), (customerReturn.Status, customerReturn.InvoiceId, customerReturn.Carrier, customerReturn.ReturnTrackingNumber, customerReturn.Channel));
        Assert.Equal((5, 100m, "Broken"), (customerReturn.DaysSincePurchase, customerReturn.NetRefundableAmount, customerReturn.CustomerNotes));
        Assert.Equal(["https://photos/1.jpg"], customerReturn.PhotoUrls);

        customerReturn.Approve(at, Guid.NewGuid(), null);
        Assert.Equal((CustomerReturnStatuses.Approved, at, null), (customerReturn.Status, customerReturn.ApprovedAt, customerReturn.WarehouseId));
        customerReturn.Receive(at, warehouse);
        Assert.Equal((CustomerReturnStatuses.Received, warehouse), (customerReturn.Status, customerReturn.WarehouseId));
        customerReturn.Approve(at, null, null);
        Assert.Equal(warehouse, customerReturn.WarehouseId);
        var credit = Guid.NewGuid();
        customerReturn.ResolveWithCreditNote(credit, "NC-1", at);
        Assert.Equal((CustomerReturnStatuses.Resolved, credit, "NC-1", CustomerReturn.CreditNoteResolution), (customerReturn.Status, customerReturn.CreditNoteId, customerReturn.CreditNoteReference, customerReturn.ResolutionType));
    }

    [Fact]
    public void Return_RefusesAnUnknownChannelAndNoEligibility()
    {
        var customerReturn = new CustomerReturn(Guid.NewGuid(), "CRMA-2026-0002", "RMA-BC-Y", "other", Day);

        _ = Assert.Throws<ArgumentOutOfRangeException>(() => customerReturn.SetShipment("fax", "DHL", "T"));
        _ = Assert.Throws<ArgumentNullException>(() => customerReturn.RecordEligibility(null!, windowOverridden: false));
        Assert.Empty(customerReturn.PhotoUrls);
    }

    [Fact]
    public void Line_KeepsItsQuantitiesAndPhotos()
    {
        var line = new CustomerReturnLine(Guid.NewGuid(), Guid.NewGuid(), "Router", 2m, 10m, 22m);
        var item = Guid.NewGuid();
        line.AssignTenant(Guid.NewGuid());
        line.SetSources(item, null, null);
        line.SetDetails("SN", "LOT", "defective", ["a", "b"]);
        line.RecordReceipt(1.5m);

        Assert.Equal((item, "SN", "LOT", "defective", 1.5m), (line.InvoiceItemId, line.SerialNumber, line.LotNumber, line.ReasonCode, line.QuantityReceived));
        Assert.Equal(["a", "b"], line.PhotoUrls);
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => line.RecordReceipt(-1m));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => line.RecordReceipt(2.5m));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => new CustomerReturnLine(Guid.NewGuid(), Guid.NewGuid(), "X", 0m, 1m, 22m));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => new CustomerReturnLine(Guid.NewGuid(), Guid.NewGuid(), "X", 1m, -1m, 22m));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => new CustomerReturnLine(Guid.NewGuid(), Guid.NewGuid(), "X", 1m, 1m, 101m));
    }

    [Fact]
    public void StatusesAndChannels_RecogniseTheirValues()
    {
        Assert.True(CustomerReturnStatuses.IsValid("received"));
        Assert.False(CustomerReturnStatuses.IsValid("lost"));
        Assert.False(CustomerReturnStatuses.IsValid(null));
        Assert.True(CustomerReturnChannels.IsValid("portal_b2b"));
        Assert.False(CustomerReturnChannels.IsValid("phone"));
        Assert.False(CustomerReturnChannels.IsValid(null));
        Assert.Equal(["a"], ReturnPhotoUrls.Read(ReturnPhotoUrls.Write(["a"])));
        Assert.Equal("[]", ReturnPhotoUrls.Write(null));
        Assert.Empty(ReturnPhotoUrls.Read(" "));
    }
}
