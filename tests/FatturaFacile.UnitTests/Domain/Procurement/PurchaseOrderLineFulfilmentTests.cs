// <copyright file="PurchaseOrderLineFulfilmentTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Procurement;

namespace FatturaFacile.UnitTests.Domain.Procurement;

public sealed class PurchaseOrderLineFulfilmentTests
{
    [Fact]
    public void ApplyConfirmation_StoresTheConfirmedQuantityAndTheDay()
    {
        var line = Line();
        var day = new DateOnly(2026, 12, 15);

        line.ApplyConfirmation(8m, day);

        Assert.Equal((8m, day, day), (line.QuantityConfirmed, line.ConfirmedDeliveryDate, line.PromisedDeliveryDate));
    }

    [Fact]
    public void Reprice_ReplacesThePriceAndDropsTheCascade()
    {
        var line = Line();

        line.Reprice(6m, 60m, 13.2m);

        Assert.Equal((6m, 6m, null, 0m, 60m, 13.2m, 73.2m), (line.UnitPrice, line.ListUnitPrice, line.DiscountCascade, line.DiscountPercentEffective, line.LineNetAmount, line.LineTaxAmount, line.LineTotalAmount));
    }

    [Fact]
    public void RecordReceived_StoresTheQuantitiesAndTheClosedFlag()
    {
        var line = Line();

        line.RecordReceived(4m, 8m, closed: false);
        Assert.Equal((4m, 8m, false), (line.QuantityReceived, line.QuantityBaseReceived, line.IsClosed));

        line.RecordReceived(10m, 20m, closed: true);
        Assert.Equal((10m, 20m, true), (line.QuantityReceived, line.QuantityBaseReceived, line.IsClosed));
    }

    [Fact]
    public void RecordReturned_ACreditReturnCountsAsReturned()
    {
        var line = Line();
        line.RecordReceived(10m, 10m, closed: true);

        line.RecordReturned(3m, credit: true);

        Assert.Equal((3m, 10m, true), (line.QuantityReturned, line.QuantityReceived, line.IsClosed));
    }

    [Fact]
    public void RecordReturned_AReplacementReturnReopensTheQuantity()
    {
        var line = Line();
        line.RecordReceived(10m, 10m, closed: true);

        line.RecordReturned(3m, credit: false);

        Assert.Equal((0m, 7m, false), (line.QuantityReturned, line.QuantityReceived, line.IsClosed));
    }

    private static PurchaseOrderLine Line() => new(Guid.NewGuid(), 1, "Bolts", 10m);
}
