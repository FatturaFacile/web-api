// <copyright file="DeliveryNoteTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.Domain.Sales;

public sealed class DeliveryNoteTests
{
    private static readonly DateOnly Day = new(2026, 3, 1);

    private static readonly DateTime Shipped = new(2026, 3, 1, 10, 0, 0, DateTimeKind.Utc);

    private static readonly DateTime Local = new(2026, 3, 1, 11, 0, 0, DateTimeKind.Unspecified);

    [Fact]
    public void New_StartsAsADraftWithTheStoredDefaults()
    {
        var contact = Guid.NewGuid();

        var note = new DeliveryNote(contact, " DDT-2026-0001 ", Day);

        Assert.Equal((contact, "DDT-2026-0001", Day), (note.ContactId, note.DdtNumber, note.Date));
        Assert.Equal((DeliveryNote.DefaultTransportReason, DeliveryNote.DefaultGoodsAppearance, 1), (note.TransportReason, note.GoodsAppearance, note.PackagesCount));
        Assert.Equal((DeliveryNoteStatus.Draft, DeliveryShippingStatus.Draft, DeliveryNote.OutboundSale), (note.Status, note.ShippingStatus, note.Type));
        Assert.False(note.ShowPrices);
        Assert.False(note.IsIssued);
        Assert.Null(note.TenantId);
        Assert.Null(note.SalesOrderId);
        Assert.Null(note.ShippedAt);
        Assert.Null(note.DeliveredAt);
    }

    [Theory]
    [InlineData("")]
    [InlineData("  ")]
    public void New_RequiresANumber(string number) =>
        Assert.Throws<ArgumentException>(() => new DeliveryNote(Guid.NewGuid(), number, Day));

    [Fact]
    public void Header_SettersChangeTheFields()
    {
        var note = NewNote();
        var order = Guid.NewGuid();
        var tenant = Guid.NewGuid();

        note.AssignTenant(tenant);
        note.LinkOrder(order);
        note.SetNotes("  Fragile ");
        note.SetShowPrices(showPrices: true);

        Assert.Equal((tenant, order, "Fragile", true), (note.TenantId, note.SalesOrderId, note.Notes, note.ShowPrices));
        note.SetNotes(" ");
        Assert.Null(note.Notes);
    }

    [Fact]
    public void SetTransportDetails_ChangesTheGivenValuesAndKeepsTheOthers()
    {
        var note = NewNote();

        note.SetTransportDetails(" Reso ", null, 3);

        Assert.Equal(("Reso", DeliveryNote.DefaultGoodsAppearance, 3), (note.TransportReason, note.GoodsAppearance, note.PackagesCount));
        note.SetTransportDetails(null, "Box", null);
        Assert.Equal(("Reso", "Box", 3), (note.TransportReason, note.GoodsAppearance, note.PackagesCount));
    }

    [Fact]
    public void SetTransportDetails_RejectsAPackagesCountBelowOne() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => NewNote().SetTransportDetails(null, null, 0));

    [Fact]
    public void SetWeights_StoresTheWeightsAndAcceptsNothing()
    {
        var note = NewNote();

        note.SetWeights(12.5m, 10.125m);
        Assert.Equal((12.5m, 10.125m), (note.GrossWeightKg, note.NetWeightKg));

        note.SetWeights(null, null);
        Assert.Null(note.GrossWeightKg);
        Assert.Null(note.NetWeightKg);
    }

    [Fact]
    public void SetWeights_RejectsNegativeWeights()
    {
        var note = NewNote();

        Assert.Throws<ArgumentOutOfRangeException>(() => note.SetWeights(-1m, null));
        Assert.Throws<ArgumentOutOfRangeException>(() => note.SetWeights(null, -0.001m));
    }

    [Fact]
    public void SetCarrier_TrimsTheValuesAndTurnsBlanksIntoNull()
    {
        var note = NewNote();

        note.SetCarrier(" DHL ", "AB123CD", " ", "TRK-1");

        Assert.Equal(("DHL", "AB123CD", null, "TRK-1"), (note.CarrierName, note.CarrierLicensePlate, note.Courier, note.TrackingNumber));
    }

    [Fact]
    public void SetShipping_StoresTheShippingData()
    {
        var note = NewNote();
        var warehouse = Guid.NewGuid();

        note.SetShipping(Local, " EXW ", DeliveryNote.TransportByCarrier, " Via Roma 1 ", warehouse);

        Assert.Equal((Local, "EXW", "carrier", "Via Roma 1", warehouse), (note.DepartureTime, note.ShippingTerms, note.TransportBy, note.ShippingAddress, note.WarehouseId));
        note.SetShipping(null, null, null, null, null);
        Assert.Null(note.TransportBy);
        Assert.Null(note.WarehouseId);
    }

    [Fact]
    public void SetShipping_RejectsAnUnknownTransportParty() =>
        Assert.Throws<ArgumentOutOfRangeException>(() => NewNote().SetShipping(null, null, "drone", null, null));

    [Theory]
    [InlineData("sender", true)]
    [InlineData("recipient", true)]
    [InlineData("carrier", true)]
    [InlineData("Carrier", false)]
    [InlineData("drone", false)]
    public void IsTransportParty_AcceptsTheThreeParties(string value, bool expected) =>
        Assert.Equal(expected, DeliveryNote.IsTransportParty(value));

    [Fact]
    public void ChangeStatus_FollowsTheStateMachine()
    {
        var note = NewNote();

        note.ChangeStatus(DeliveryNoteStatus.Draft);
        note.ChangeStatus(DeliveryNoteStatus.Invoiced);

        Assert.Equal(DeliveryNoteStatus.Invoiced, note.Status);
        var error = Assert.Throws<BusinessRuleViolationException>(() => note.ChangeStatus(DeliveryNoteStatus.Issued));
        Assert.Equal(DeliveryNote.InvalidStatusTransitionCode, error.Code);
        Assert.Throws<ArgumentNullException>(() => note.ChangeStatus(null!));
    }

    [Fact]
    public void Issue_DispatchesTheGoodsAndKeepsAnExplicitDeparture()
    {
        var note = NewNote();
        note.SetShipping(Local.AddHours(-5), null, null, null, null);

        note.Issue(Shipped, Local);

        Assert.Equal((DeliveryNoteStatus.Issued, DeliveryShippingStatus.Dispatched, Shipped), (note.Status, note.ShippingStatus, note.ShippedAt));
        Assert.Equal(Local.AddHours(-5), note.DepartureTime);
        Assert.True(note.IsIssued);
    }

    [Fact]
    public void Issue_WithoutADepartureUsesTheGivenTime()
    {
        var note = NewNote();

        note.Issue(Shipped, Local);

        Assert.Equal(Local, note.DepartureTime);
    }

    [Fact]
    public void Issue_Twice_IsRefused()
    {
        var note = NewNote();
        note.Issue(Shipped, Local);

        var error = Assert.Throws<BusinessRuleViolationException>(() => note.Issue(Shipped, Local));

        Assert.Equal(DeliveryNote.AlreadyDispatchedCode, error.Code);
    }

    private static DeliveryNote NewNote() => new(Guid.NewGuid(), "DDT-1", Day);
}
