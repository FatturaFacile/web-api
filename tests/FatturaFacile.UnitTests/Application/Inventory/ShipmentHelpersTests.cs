// <copyright file="ShipmentHelpersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Carriers;
using FatturaFacile.Application.Inventory.ShelfLife;
using FatturaFacile.Application.Inventory.Shipments;
using FatturaFacile.Domain.Inventory;

namespace FatturaFacile.UnitTests.Application.Inventory;

public sealed class ShipmentHelpersTests
{
    [Fact]
    public void Recipients_RoundTripWithTheKeysOfTheLegacyApi()
    {
        var recipient = new CarrierRecipient("Mario", "Via Verdi 2", "Torino", "10100", "IT", Phone: null, Email: null);

        var json = ShipmentRecipients.Write(recipient);

        Assert.Contains("\"postal_code\":\"10100\"", json, StringComparison.Ordinal);
        Assert.DoesNotContain("phone", json, StringComparison.Ordinal);
        Assert.Equal(recipient, ShipmentRecipients.Read(json));
        Assert.Equal(new CarrierRecipient(Name: null, Address: null, City: null, PostalCode: null, Country: null, Phone: null, Email: null), ShipmentRecipients.Read("null"));
        _ = Assert.Throws<ArgumentNullException>(() => ShipmentRecipients.Write(null!));
        _ = Assert.Throws<ArgumentNullException>(() => ShipmentRecipients.Read(null!));
    }

    [Fact]
    public void LocalBooking_MakesATrackingNumberAndAnEscapedHtmlLabel()
    {
        var carrier = new ShippingCarrier("own", "Own <vans>", "local");
        var parcel = new CarrierBookingRequest("SHP-1", 2, 3.5m, new CarrierRecipient("Mario <Rossi>", "Via Verdi 2", "Torino", "10100", "IT", Phone: null, Email: null), LabelFormat: null, ServiceCode: null);

        var booking = LocalCarrierBooking.Book(carrier, parcel);
        var withoutWeight = LocalCarrierBooking.Book(carrier, parcel with { GrossWeightKg = null });

        Assert.Matches("^OWN-[A-Z0-9]{12}$", booking.TrackingNumber);
        Assert.Equal("html", booking.LabelFormat);
        Assert.Null(booking.CarrierReference);
        Assert.Contains("Own &lt;vans&gt;", booking.LabelContent, StringComparison.Ordinal);
        Assert.Contains("Mario &lt;Rossi&gt;<br>Via Verdi 2<br>10100 Torino<br>IT", booking.LabelContent, StringComparison.Ordinal);
        Assert.Contains("2 pkg, 3.5 kg", booking.LabelContent, StringComparison.Ordinal);
        Assert.Contains("2 pkg,  kg", withoutWeight.LabelContent, StringComparison.Ordinal);
        Assert.NotEqual(booking.TrackingNumber, withoutWeight.TrackingNumber);
        _ = Assert.Throws<ArgumentNullException>(() => LocalCarrierBooking.Book(null!, parcel));
        _ = Assert.Throws<ArgumentNullException>(() => LocalCarrierBooking.Book(carrier, null!));
    }

    [Fact]
    public void Errors_CarryTheirCodesAndMessages()
    {
        var final = InventoryShipmentErrors.ShipmentNotCancellable("delivered");
        var unsupported = InventoryShipmentErrors.CarrierCannotCancel("DHL");

        Assert.Equal((InventoryShipmentErrors.NotCancellable, "A delivered shipment cannot be cancelled."), (final.Code, final.Message));
        Assert.Equal((InventoryShipmentErrors.CancelUnsupported, "Carrier [DHL] cannot cancel a shipment that has been picked up."), (unsupported.Code, unsupported.Message));
    }

    [Fact]
    public void StockReader_PicksTheMovingAverageCost_OrTheStandardCostWithoutIt()
    {
        var averaged = new ShelfLifeStockRow { MovingAverageCost = 3m, StandardCost = 2m };
        var standard = new ShelfLifeStockRow { MovingAverageCost = 0m, StandardCost = 2m };

        Assert.Equal((3m, 2m), (ShelfLifeStockReader.UnitCost(averaged), ShelfLifeStockReader.UnitCost(standard)));
        _ = Assert.Throws<ArgumentNullException>(() => ShelfLifeStockReader.UnitCost(null!));
        _ = Assert.Throws<ArgumentNullException>(() => ShelfLifeStockReader.Apply(null!, new ShelfLifeFilter(null, null, null, null, null), new DateOnly(2026, 1, 1), withTrafficLight: true));
        _ = Assert.Throws<ArgumentNullException>(() => ShelfLifeStockReader.Apply(Array.Empty<ShelfLifeStockRow>().AsQueryable(), null!, new DateOnly(2026, 1, 1), withTrafficLight: true));
    }

    [Fact]
    public void StockReader_FiltersByTrafficLight_AndTheOtherCriteria()
    {
        var today = new DateOnly(2026, 6, 15);
        var item = Guid.NewGuid();
        var warehouse = Guid.NewGuid();
        var rows = new[]
        {
            new ShelfLifeStockRow { LotNumber = "BLACK", GoverningDate = today.AddDays(-1), StockItemId = item, WarehouseId = warehouse, ComplianceStatus = "released", Sku = "S1", ItemName = "Milk" },
            new ShelfLifeStockRow { LotNumber = "RED", GoverningDate = today, ItemName = "Cream", Sku = "S2" },
            new ShelfLifeStockRow { LotNumber = "YELLOW", GoverningDate = today.AddDays(30), ItemName = "Cheese", Sku = "S3" },
            new ShelfLifeStockRow { LotNumber = "YELLOW-2", GoverningDate = today.AddDays(90), ItemName = "Cheese", Sku = "S3" },
            new ShelfLifeStockRow { LotNumber = "GREEN", GoverningDate = today.AddDays(91), ItemName = "Rice", Sku = "S4" },
        }.AsQueryable();

        string[] Lots(ShelfLifeFilter filter, bool light = true) => [.. ShelfLifeStockReader.Apply(rows, filter, today, light).Select(r => r.LotNumber)];
        var none = new ShelfLifeFilter(null, null, null, null, null);

        Assert.Equal(["BLACK"], Lots(none with { TrafficLight = "black" }));
        Assert.Equal(["RED"], Lots(none with { TrafficLight = "red" }));
        Assert.Equal(["YELLOW", "YELLOW-2"], Lots(none with { TrafficLight = "yellow" }));
        Assert.Equal(["GREEN"], Lots(none with { TrafficLight = "green" }));
        Assert.Equal(5, Lots(none with { TrafficLight = "green" }, light: false).Length);
        Assert.Equal(["BLACK"], Lots(none with { WarehouseId = warehouse }));
        Assert.Equal(["BLACK"], Lots(none with { StockItemId = item }));
        Assert.Equal(["BLACK"], Lots(none with { Status = "released" }));
        Assert.Equal(["YELLOW", "YELLOW-2"], Lots(none with { Search = "CHEESE" }));
        Assert.Equal(["RED"], Lots(none with { Search = "s2" }));
        Assert.Equal(["GREEN"], Lots(none with { Search = "gre" }));
    }
}
