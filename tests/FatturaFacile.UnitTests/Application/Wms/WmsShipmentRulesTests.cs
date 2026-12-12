// <copyright file="WmsShipmentRulesTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Wms.LoadUnits;
using FatturaFacile.Application.Wms.Shipments;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.UnitTests.Application.Wms;

/// <summary>
/// Shipment rating, labels and state changes.
/// </summary>
public sealed class WmsShipmentRulesTests
{
    [Fact]
    public void Rating_TakesTheCheapestBandThatCarriesTheWeight()
    {
        CarrierRateBand[] card = [new("CH", 10m, 12m), new("CH", 100m, 30m), new("EU", 100m, 9m)];

        Assert.Equal(12m, ShipmentRating.Price(card, "CH", 10m));
        Assert.Equal(9m, ShipmentRating.Price(card, null, 50m));
        Assert.Null(ShipmentRating.Price(card, "CH", 101m));
        Assert.Equal(200m, ShipmentRating.VolumetricWeight(1m, 5000));
        Assert.Equal(0m, ShipmentRating.VolumetricWeight(1m, 0));
    }

    [Fact]
    public void Labels_CarryTheRecipientAndTheTrackingNumber()
    {
        var shipment = new WmsShipment(Guid.NewGuid(), Guid.NewGuid(), "SHP-1", new ShipmentDestination("Muster^AG", "Weg 1", "8001", "Zurich", null, "ch", null));
        shipment.Label("26010100000001");

        var zpl = ShipmentLabelRenderer.Zpl(shipment, "DHL - Standard");
        var pdf = ShipmentLabelRenderer.Pdf(shipment, "DHL - Standard", new ShipmentLabelTexts("Parcels", "Pallets", "Weight"));

        Assert.Contains("Muster AG", zpl, StringComparison.Ordinal);
        Assert.Contains("26010100000001", zpl, StringComparison.Ordinal);
        Assert.Equal("%PDF-1.4"u8.ToArray(), pdf[..8]);
        Assert.Equal((WmsShipmentStatuses.Labelled, "CH"), (shipment.Status, shipment.DestinationCountry));
    }

    [Fact]
    public void LoadUnit_SealsReopensDamagesAndLeaves()
    {
        var unit = new LoadUnit(Guid.NewGuid(), Guid.NewGuid(), new LoadUnitIdentity("LPN-1", "000000000000000001"), WmsContainerTypes.EuroPallet, new LoadUnitDimensions(25m, null, null, null, null));
        var at = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

        unit.Seal("S1", at);
        Assert.Equal((WmsLoadUnitStatuses.Sealed, "S1", at), (unit.Status, unit.SealNumber, unit.SealedAt!.Value));
        unit.Reopen();
        Assert.Null(unit.SealNumber);
        unit.MarkDamaged("Wet");
        unit.MarkDamaged(null);
        Assert.Equal((WmsLoadUnitStatuses.Damaged, "Wet"), (unit.Status, unit.Notes));
        unit.Ship(at);
        Assert.Equal((WmsLoadUnitStatuses.Shipped, null), (unit.Status, unit.BinId));
        unit.Consume();
        Assert.Equal(WmsLoadUnitStatuses.Consumed, unit.Status);
        Assert.NotEmpty(LabelPdfDocument.Write(string.Empty));
    }
}
