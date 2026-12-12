// <copyright file="ShipmentTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.UnitTests.Domain.Inventory;

public sealed class ShipmentTests
{
    private static readonly DateTime Moment = new(2026, 6, 15, 10, 0, 0, DateTimeKind.Utc);

    [Fact]
    public void NewShipment_IsBookedWithOnePackage()
    {
        var carrier = Guid.NewGuid();

        var shipment = new Shipment(carrier, "SHP-1", "{}");
        shipment.AssignTenant(Guid.Empty);

        Assert.Equal((carrier, "SHP-1", "{}", Shipment.Booked, 1), (shipment.ShippingCarrierId, shipment.ShipmentNumber, shipment.RecipientJson, shipment.Status, shipment.PackagesCount));
        Assert.False(shipment.IsFinal);
        Assert.Null(shipment.DeliveredAt);
    }

    [Fact]
    public void PackAndBook_StoreTheParcelAndTheAnswerOfTheCarrier()
    {
        var packing = Guid.NewGuid();
        var note = Guid.NewGuid();
        var shipment = new Shipment(Guid.NewGuid(), "SHP-2", "{}");

        shipment.Pack(packing, note, 3, 12.5m);
        shipment.Book("TRK", "REF", "pdf", "QUJD");

        Assert.Equal((packing, note, 3, 12.5m), (shipment.StockPackingListId, shipment.DeliveryNoteId, shipment.PackagesCount, shipment.GrossWeightKg));
        Assert.Equal(("TRK", "REF", "pdf", "QUJD"), (shipment.TrackingNumber, shipment.CarrierReference, shipment.LabelFormat, shipment.LabelContent));
    }

    [Fact]
    public void MoveTo_FollowsTheCarrier_UntilTheShipmentIsDelivered()
    {
        var shipment = new Shipment(Guid.NewGuid(), "SHP-3", "{}");

        Assert.True(shipment.MoveTo(Shipment.InTransit, Moment));
        Assert.True(shipment.MoveTo(Shipment.Delivered, Moment.AddDays(1)));
        Assert.False(shipment.MoveTo(Shipment.Failed, Moment.AddDays(2)));

        Assert.Equal((Shipment.Delivered, (DateTime?)Moment.AddDays(1), true), (shipment.Status, shipment.DeliveredAt, shipment.IsFinal));
    }

    [Fact]
    public void MoveTo_ClearsTheDeliveryDate_WhenAnotherStatusFollows_AndStopsAtCancelled()
    {
        var shipment = new Shipment(Guid.NewGuid(), "SHP-4", "{}");

        _ = shipment.MoveTo(Shipment.OutForDelivery, Moment);
        Assert.Null(shipment.DeliveredAt);
        Assert.True(shipment.MoveTo(Shipment.Cancelled, Moment));
        Assert.False(shipment.MoveTo(Shipment.Booked, Moment));
        _ = Assert.Throws<ArgumentException>(() => new Shipment(Guid.NewGuid(), "SHP-5", "{}").MoveTo(" ", Moment));

        Assert.Equal((Shipment.Cancelled, true), (shipment.Status, shipment.IsFinal));
        Assert.Contains(Shipment.Returned, Shipment.Statuses);
    }

    [Fact]
    public void TrackingEvent_KeepsItsFieldsAndDescription()
    {
        var shipmentId = Guid.NewGuid();

        var entry = new ShipmentTrackingEvent(shipmentId, Shipment.InTransit, Moment, ShipmentTrackingEvent.CarrierSource);
        entry.Describe("Left the hub", "Milano");
        entry.AssignTenant(Guid.Empty);

        Assert.Equal((shipmentId, Shipment.InTransit, Moment, "carrier", "Left the hub", "Milano"), (entry.ShipmentId, entry.Status, entry.OccurredAt, entry.Source, entry.Description, entry.Location));
    }

    [Fact]
    public void OverrideLog_KeepsWhatItWasBuiltWith_AndWhatWasReferred()
    {
        var user = Guid.NewGuid();
        var log = new AllocationOverrideLog(AllocationOverrideLog.ShelfLifeViolation, "warn_with_override", "manager_exception", "Urgent", user, Moment);
        var order = Guid.NewGuid();
        var item = Guid.NewGuid();
        var picked = Guid.NewGuid();

        log.ReferToDocuments(order, salesOrderLineId: null, pickListId: null, pickLineId: null);
        log.ReferToStock(item, productId: null, picked, recommendedFefoLotId: null);
        log.Measure(10, 20m, 30, 40m);
        log.Request(user, "10.0.0.1");
        log.AssignTenant(Guid.Empty);

        Assert.Equal(("shelf_life", "warn_with_override", "manager_exception", "Urgent", user, Moment), (log.ViolationType, log.EnforcementMode, log.OverrideReasonCode, log.JustificationNotes, log.AuthorizedByUserId, log.AuthorizedAt));
        Assert.Equal((order, item, picked), (log.SalesOrderId, log.StockItemId, log.SelectedLotId));
        Assert.Equal((10, 20m, 30, 40m, user, "10.0.0.1"), (log.CalculatedResidualDays, log.CalculatedResidualPercent, log.RequiredResidualDays, log.RequiredResidualPercent, log.RequestedByUserId, log.IpAddress));
        Assert.Contains(AllocationOverrideLog.FefoSequenceViolation, AllocationOverrideLog.ViolationTypes);
        Assert.Contains("sample_request", AllocationOverrideLog.ReasonCodes);
    }

    [Fact]
    public void Lot_Expire_MarksItExpiredAndQuarantined_KeepingTheFirstQuarantine()
    {
        var lot = new StockLot(Guid.NewGuid(), "L1");
        var bin = Guid.NewGuid();

        lot.Expire(bin, "first", Moment);
        lot.Expire(locationId: null, "second", Moment.AddDays(1));

        Assert.Equal((StockLot.ComplianceExpired, true, (DateTime?)Moment, "first", (Guid?)bin), (lot.ComplianceStatus, lot.IsQuarantined, lot.QuarantinedAt, lot.QuarantineReason, lot.QuarantineLocationId));
    }
}
