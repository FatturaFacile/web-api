// <copyright file="ShipmentLinePlannerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Picking;
using FatturaFacile.Application.Inventory.Shared;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.UnitTests.Application.Inventory;

public sealed class ShipmentLinePlannerTests
{
    private static readonly Guid OrderId = Guid.NewGuid();

    [Fact]
    public void Plan_SpreadsThePickedQuantityOverTheOpenLinesInLineOrder()
    {
        var product = Guid.NewGuid();
        var first = Line(product, 10m, delivered: 4m);
        var second = Line(product, 10m);
        var other = Line(Guid.NewGuid(), 5m);
        var plan = ShipmentLinePlanner.Plan([first, other, second], new Dictionary<Guid, decimal> { [product] = 9m });

        Assert.Equal(2, plan.Count);
        Assert.Equal((first.Id, 6m), (plan[0].Item.Id, plan[0].Quantity));
        Assert.Equal((second.Id, 3m), (plan[1].Item.Id, plan[1].Quantity));
    }

    [Fact]
    public void Plan_SkipsLinesThatAreDeliveredAlready_AndLinesWithoutProduct()
    {
        var product = Guid.NewGuid();
        var done = Line(product, 3m, delivered: 3m);
        var free = new SalesOrderItem(OrderId, "Free text", 2m, 1m, 22m);
        var open = Line(product, 5m);

        var plan = ShipmentLinePlanner.Plan([done, free, open], new Dictionary<Guid, decimal> { [product] = 2m });

        var (item, quantity) = Assert.Single(plan);
        Assert.Equal((open.Id, 2m), (item.Id, quantity));
    }

    [Fact]
    public void Plan_RefusesMoreThanTheOrderHasOpen()
    {
        var product = Guid.NewGuid();

        var failure = Assert.Throws<BusinessRuleViolationException>(() => ShipmentLinePlanner.Plan([Line(product, 2m)], new Dictionary<Guid, decimal> { [product] = 3m }));

        Assert.Equal(InventoryShipmentErrors.MoreThanOrdered, failure.Code);
    }

    [Fact]
    public void Plan_RefusesAPickedProductThatNoLineSells()
    {
        var failure = Assert.Throws<BusinessRuleViolationException>(() => ShipmentLinePlanner.Plan([Line(Guid.NewGuid(), 2m)], new Dictionary<Guid, decimal> { [Guid.NewGuid()] = 1m }));

        Assert.Equal(InventoryShipmentErrors.MoreThanOrdered, failure.Code);
    }

    [Fact]
    public void Errors_CarryTheirCodeAndTheValuesOfTheirMessage()
    {
        Assert.Equal("[P-1]", Between(InventoryShipmentErrors.AlreadyPackedList("P-1").Message));
        Assert.Equal("[P-2]", Between(InventoryShipmentErrors.NothingPickedOn("P-2").Message));
        Assert.Equal("[open]", Between(InventoryShipmentErrors.ListNotShippable("open").Message));
        Assert.Equal("[draft]", Between(InventoryShipmentErrors.NotFinished("draft").Message));
        Assert.Equal("[Fuse]", Between(InventoryShipmentErrors.PartWithoutPrice("Fuse").Message));
        Assert.Equal(InventoryShipmentErrors.PackageTooMuch, InventoryShipmentErrors.PackageHoldsTooMuch().Code);
        Assert.Equal(InventoryShipmentErrors.GoodsUnpacked, InventoryShipmentErrors.GoodsInNoPackage().Code);
        Assert.Equal(InventoryShipmentErrors.NotSalesOrder, InventoryShipmentErrors.ListNotOfSalesOrder().Code);
        Assert.Equal(InventoryShipmentErrors.PicksNotStaged, InventoryShipmentErrors.PicksWithoutStaging().Code);
        Assert.Equal(InventoryShipmentErrors.ItemNotProduct, InventoryShipmentErrors.ItemIsNoProduct().Code);
        Assert.Equal(InventoryShipmentErrors.RepairUnderWarranty, InventoryShipmentErrors.UnderWarranty().Code);
        Assert.Equal(InventoryShipmentErrors.RepairPartNotIssued, InventoryShipmentErrors.PartNeverIssued().Code);
        Assert.Equal(InventoryShipmentErrors.RepairNothingToInvoice, InventoryShipmentErrors.NothingToInvoice().Code);
    }

    [Fact]
    public void Packages_WeighTheirContentsAndAddTheTare()
    {
        var package = new StockPackage(Guid.NewGuid(), null, "C-1", StockPackage.Carton, 0.5m);

        package.SetNetWeight(12m);

        Assert.Equal((12m, 12.5m), (package.NetWeightKg, package.GrossWeightKg));
        Assert.Contains(StockPackage.Pallet, StockPackage.Types);
    }

    [Fact]
    public void PackingList_RecordsItsTotals_AndTheDeliveryNoteItBelongsTo()
    {
        var packing = new StockPackingList(Guid.NewGuid(), "PACK-1", null, DateTime.UtcNow);
        var note = Guid.NewGuid();

        packing.SetTotals(2, 66.5m, 25m, 0.25m, 3, 2);
        packing.LinkDeliveryNote(note);

        Assert.Equal((2, 66.5m, 25m, 0.25m, 3, 2, note), (packing.TotalPackages, packing.TotalWeightKg, packing.NetWeightKg, packing.TotalVolumeM3, packing.CartonsCount, packing.PalletsCount, packing.DeliveryNoteId));
    }

    [Fact]
    public void Reservation_IsFulfilledOnceItsGoodsShip()
    {
        var reservation = new StockReservation(Guid.NewGuid(), Guid.NewGuid(), 5m);

        reservation.Fulfil();

        Assert.Equal(StockReservation.Fulfilled, reservation.Status);
        Assert.False(reservation.IsActive);
    }

    private static string Between(string message) => message[message.IndexOf('[', StringComparison.Ordinal)..(message.IndexOf(']', StringComparison.Ordinal) + 1)];

    private static SalesOrderItem Line(Guid product, decimal quantity, decimal delivered = 0m)
    {
        var line = new SalesOrderItem(OrderId, "Line", quantity, 1m, 22m);
        line.SetProduct(product);
        line.SetFulfillment(delivered, 0m, 0m);
        return line;
    }
}
