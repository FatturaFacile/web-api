// <copyright file="SalesOrderShipperTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Sales.DeliveryNotes;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.DeliveryNotes;

public sealed class SalesOrderShipperTests
{
    private readonly DeliveryNoteHarness _notes = new();

    [Fact]
    public async Task Ship_WithoutLines_ShipsEveryOpenQuantityAndShipsTheOrder()
    {
        var order = _notes.ConfirmedOrderWithLines(5m, 2m);

        var note = await _notes.Shipper.ShipAsync(order, null, new DeliveryNoteTransport(), CancellationToken.None);

        Assert.Equal(("DDT-2026-0001", DeliveryNoteStatus.Issued, DeliveryShippingStatus.Dispatched), (note.DdtNumber, note.Status, note.ShippingStatus));
        Assert.Equal((order.Id, order.ContactId, SalesFixtures.Today), (note.SalesOrderId, note.ContactId, note.Date));
        Assert.Equal((SalesFixtures.Now, DeliveryNoteHarness.LocalNow), (note.ShippedAt, note.DepartureTime));
        Assert.Same(note, Assert.Single(_notes.Notes.Added));
        var lines = _notes.NoteItems.Added.ToList();
        Assert.Equal([5m, 2m], lines.Select(l => l.Quantity));
        Assert.Equal([0, 1], lines.Select(l => l.Position));
        Assert.All(lines, l => Assert.Equal((10m, 22m, "EA"), (l.UnitPrice, l.TaxRate, l.Uom)));
        Assert.Equal(_notes.Sales.Items.Items.Select(i => (Guid?)i.Id), lines.Select(l => l.SalesOrderItemId));
        Assert.All(_notes.Sales.Items.Items, i => Assert.Equal(i.Quantity, i.QuantityDelivered));
        Assert.Equal((SalesOrderStatus.Shipped, SalesOrder.FulfillmentFulfilled), (order.Status, order.FulfillmentStatus));
        _notes.Sales.Events.Verify(
            e => e.RecordAsync(
                DocumentTypes.SalesOrder,
                order.Id,
                "delivery_note_created",
                It.Is<IReadOnlyDictionary<string, object?>>(p => Equals(p["delivery_note_id"], note.Id)),
                It.IsAny<CancellationToken>()),
            Times.Once);
    }

    [Fact]
    public async Task Ship_ARequestedPartialQuantity_PutsTheOrderInFulfillmentAndKeepsTheBackorder()
    {
        var order = _notes.ConfirmedOrderWithLines(5m, 2m);
        var first = _notes.Sales.Items.Items[0];
        var lines = new Dictionary<string, decimal>(StringComparer.Ordinal) { [first.Id.ToString()] = 3m };

        var note = await _notes.Shipper.ShipAsync(order, lines, new DeliveryNoteTransport(), CancellationToken.None);

        Assert.Equal([3m], _notes.NoteItems.Added.Select(l => l.Quantity));
        Assert.Equal((2m, 3m), (first.OpenQuantity, first.QuantityDelivered));
        Assert.Equal((SalesOrderStatus.InFulfillment, SalesOrder.FulfillmentPartial), (order.Status, order.FulfillmentStatus));
        Assert.Equal(DeliveryNoteStatus.Issued, note.Status);
    }

    [Fact]
    public async Task Ship_TheRestInASecondNote_ShipsTheOrder()
    {
        var order = _notes.ConfirmedOrderWithLines(5m);
        var line = _notes.Sales.Items.Items[0];
        _ = await _notes.Shipper.ShipAsync(order, new Dictionary<string, decimal>(StringComparer.Ordinal) { [line.Id.ToString()] = 2m }, new DeliveryNoteTransport(), CancellationToken.None);

        var second = await _notes.Shipper.ShipAsync(order, null, new DeliveryNoteTransport(), CancellationToken.None);

        Assert.Equal("DDT-2026-0002", second.DdtNumber);
        Assert.Equal(3m, _notes.NoteItems.Added[^1].Quantity);
        Assert.Equal((SalesOrderStatus.Shipped, 5m), (order.Status, line.QuantityDelivered));
    }

    [Fact]
    public async Task Ship_RequestedQuantitiesOfTheSameLine_AreAdded()
    {
        var order = _notes.ConfirmedOrderWithLines(5m);
        var line = _notes.Sales.Items.Items[0];
        var lines = new Dictionary<string, decimal>(StringComparer.Ordinal)
        {
            [line.Id.ToString().ToUpperInvariant()] = 1m,
            [line.Id.ToString().ToLowerInvariant()] = 2m,
        };

        _ = await _notes.Shipper.ShipAsync(order, lines, new DeliveryNoteTransport(), CancellationToken.None);

        Assert.Equal(3m, Assert.Single(_notes.NoteItems.Added).Quantity);
    }

    [Fact]
    public async Task Ship_AppliesTheTransportData()
    {
        var order = _notes.ConfirmedOrderWithLines(1m);
        var transport = new DeliveryNoteTransport(
            TransportReason: "Reso",
            PackagesCount: 4,
            CarrierName: "DHL",
            DepartureTime: new DateTime(2026, 6, 16, 8, 0, 0, DateTimeKind.Unspecified),
            ShippingAddress: "Via Roma 1",
            ShowPrices: true,
            Notes: "Fragile");

        var note = await _notes.Shipper.ShipAsync(order, new Dictionary<string, decimal>(StringComparer.Ordinal), transport, CancellationToken.None);

        Assert.Equal(("Reso", 4, "DHL", "Via Roma 1", true, "Fragile"), (note.TransportReason, note.PackagesCount, note.CarrierName, note.ShippingAddress, note.ShowPrices, note.Notes));
        Assert.Equal(transport.DepartureTime, note.DepartureTime);
    }

    [Fact]
    public async Task Ship_AQuantityOverTheOpenOne_IsRefusedWithoutChangingAnything()
    {
        var order = _notes.ConfirmedOrderWithLines(5m);
        var line = _notes.Sales.Items.Items[0];
        var lines = new Dictionary<string, decimal>(StringComparer.Ordinal) { [line.Id.ToString()] = 5.0001m };

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _notes.Shipper.ShipAsync(order, lines, new DeliveryNoteTransport(), CancellationToken.None));

        Assert.Contains("lines", error.Errors.Keys);
        Assert.Empty(_notes.Notes.Added);
        Assert.Equal(0m, line.QuantityDelivered);
        Assert.Equal(SalesOrderStatus.Confirmed, order.Status);
    }

    [Theory]
    [InlineData("not-a-guid")]
    [InlineData("018f0000-0000-7000-8000-000000000000")]
    public async Task Ship_ALineThatIsNotOfTheOrder_IsRefused(string key)
    {
        var order = _notes.ConfirmedOrderWithLines(5m);
        var lines = new Dictionary<string, decimal>(StringComparer.Ordinal) { [key] = 1m };

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _notes.Shipper.ShipAsync(order, lines, new DeliveryNoteTransport(), CancellationToken.None));

        Assert.Contains("items.0.sales_order_item_id", error.Errors.Keys);
    }

    [Fact]
    public async Task Ship_WhenEverythingWasDelivered_HasNothingToDeliver()
    {
        var order = _notes.Sales.AddOrder(status: SalesOrderStatus.Confirmed);
        _ = _notes.Sales.AddItem(order, quantity: 2m, delivered: 2m);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _notes.Shipper.ShipAsync(order, null, new DeliveryNoteTransport(), CancellationToken.None));

        Assert.Contains("lines", error.Errors.Keys);
    }

    [Fact]
    public async Task Ship_AQuantityThatRoundsToZero_HasNothingToDeliver()
    {
        var order = _notes.ConfirmedOrderWithLines(2m);
        var lines = new Dictionary<string, decimal>(StringComparer.Ordinal) { [_notes.Sales.Items.Items[0].Id.ToString()] = 0.00001m };

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _notes.Shipper.ShipAsync(order, lines, new DeliveryNoteTransport(), CancellationToken.None));

        Assert.Contains("lines", error.Errors.Keys);
    }

    [Fact]
    public async Task Ship_AnOrderWithoutLines_HasNothingToDeliver()
    {
        var order = _notes.ConfirmedOrderWithLines();

        await Assert.ThrowsAsync<RequestValidationException>(() => _notes.Shipper.ShipAsync(order, null, new DeliveryNoteTransport(), CancellationToken.None));
    }

    [Theory]
    [InlineData(SalesOrderStatus.Draft)]
    [InlineData(SalesOrderStatus.OnHold)]
    [InlineData(SalesOrderStatus.Cancelled)]
    [InlineData(SalesOrderStatus.Completed)]
    public async Task Ship_AnOrderThatCannotBeDelivered_IsRefused(string status)
    {
        var order = _notes.Sales.AddOrder(status: status);
        _ = _notes.Sales.AddItem(order, quantity: 2m);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => _notes.Shipper.ShipAsync(order, null, new DeliveryNoteTransport(), CancellationToken.None));

        Assert.Contains("sales_order_id", error.Errors.Keys);
        Assert.Empty(_notes.Notes.Added);
    }

    [Fact]
    public async Task Ship_RejectsNullArguments()
    {
        var order = _notes.ConfirmedOrderWithLines(1m);

        await Assert.ThrowsAsync<ArgumentNullException>(() => _notes.Shipper.ShipAsync(null!, null, new DeliveryNoteTransport(), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => _notes.Shipper.ShipAsync(order, null, null!, CancellationToken.None));
    }
}
