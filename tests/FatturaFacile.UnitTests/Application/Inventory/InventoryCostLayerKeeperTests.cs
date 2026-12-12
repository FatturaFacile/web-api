// <copyright file="InventoryCostLayerKeeperTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Application.Inventory.Valuation;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Inventory;

public sealed class InventoryCostLayerKeeperTests
{
    private static readonly DateTime Start = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    private readonly StockItem _item = new(Guid.CreateVersion7(), "SKU", "Item");
    private readonly InMemoryRepository<InventoryCostLayer> _layers = new();
    private readonly InMemoryRepository<InventoryCostLayerConsumption> _consumptions = new();
    private readonly InMemoryRepository<StockItem> _items = new();
    private readonly InMemoryRepository<StockQuant> _quants = new();
    private readonly InMemoryRepository<StockMovement> _movements = new();

    public InventoryCostLayerKeeperTests()
    {
        _items.Items.Add(_item);
    }

    [Fact]
    public async Task ConsumeOutbound_TakesTheOldestLayersFirst()
    {
        var keeper = Keeper();
        _ = await keeper.RecordInboundAsync(_item, Movement(inbound: true, 10m, 5m, day: 1), warehouseId: null, CancellationToken.None);
        _ = await keeper.RecordInboundAsync(_item, Movement(inbound: true, 10m, 8m, day: 2), warehouseId: null, CancellationToken.None);

        var costing = await keeper.ConsumeOutboundAsync(_item, Movement(inbound: false, 12m, 0m, day: 3), warehouseId: null, CancellationToken.None);

        Assert.Equal((12m, 66m), (costing.Quantity, costing.CogsAmount));
        Assert.Equal([0m, 8m], _layers.Items.Select(l => l.RemainingQuantity));
        Assert.Equal(2, _consumptions.Items.Count);
    }

    [Fact]
    public async Task ConsumeOutbound_CoversStockWithoutALayerByAnOpeningBalance()
    {
        var quant = new StockQuant(Guid.CreateVersion7(), _item.Id, lotId: null);
        quant.Add(5m);
        _quants.Items.Add(quant);

        var costing = await Keeper().ConsumeOutboundAsync(_item, Movement(inbound: false, 2m, 0m, day: 3), warehouseId: null, CancellationToken.None);

        var layer = Assert.Single(_layers.Items);
        Assert.Equal((InventoryCostLayer.OpeningBalanceSource, 3m), (layer.SourceType, layer.RemainingQuantity));
        Assert.Equal(2m, costing.Quantity);
    }

    [Fact]
    public async Task Sync_CatchesUpTheLedgerOnce()
    {
        _movements.Items.Add(Movement(inbound: true, 10m, 5m, day: 1));
        _movements.Items.Add(Movement(inbound: false, 14m, 0m, day: 2));

        var first = await Keeper().SyncAsync(_item.Id, CancellationToken.None);
        var second = await Keeper().SyncAsync(itemId: null, CancellationToken.None);

        Assert.Equal((2, 0), (first, second));
        Assert.Equal(14m, _consumptions.Items.Sum(c => c.Quantity));
    }

    [Fact]
    public async Task Uplift_RaisesAndTakesBackTheLandedCost_NeverBelowZero()
    {
        var keeper = Keeper();
        var layer = await keeper.RecordInboundAsync(_item, Movement(inbound: true, 1m, 5m, day: 1), warehouseId: null, CancellationToken.None);

        await keeper.UpliftAsync(layer.Id, 2m, CancellationToken.None);
        var raised = layer.EffectiveUnitCost;
        await Keeper().UpliftAsync(layer.Id, -10m, CancellationToken.None);
        await keeper.UpliftAsync(Guid.CreateVersion7(), 1m, CancellationToken.None);

        Assert.Equal((7m, 0m), (raised, layer.LandedCostUnit));
    }

    [Fact]
    public void Layer_CannotBeConsumedBeyondWhatIsLeft()
    {
        var layer = new InventoryCostLayer(_item.Id, InventoryCostLayer.ReceiptSource, Start, 1L, 4m, 2m);

        layer.Consume(3m);

        Assert.Equal((1m, 3m), (layer.RemainingQuantity, layer.ConsumedQuantity));
        _ = Assert.Throws<ArgumentOutOfRangeException>(() => layer.Consume(2m));
    }

    private StockMovement Movement(bool inbound, decimal quantity, decimal unitCost, int day)
    {
        var movement = new StockMovement(productId: null, inbound ? StockMovement.In : StockMovement.Out, quantity);
        var bin = Guid.CreateVersion7();
        movement.Document(unitCost, referenceType: null, referenceId: null, notes: null);
        movement.RecordDoubleEntry(_item.Id, inbound ? null : bin, inbound ? bin : null, lotId: null, "pcs", quantity * unitCost, inbound ? StockMovement.AdjustmentIn : StockMovement.AdjustmentOut);
        movement.Execute(originType: null, originId: null, userId: null, Start.AddDays(day));
        return movement;
    }

    private InventoryCostLayerKeeper Keeper()
    {
        var bins = new InMemoryRepository<WarehouseBin>();
        var locator = new BinLocator(bins, new InMemoryRepository<WarehouseRack>(), new InMemoryRepository<WarehouseAisle>(), new InMemoryRepository<WarehouseZone>());
        return new InventoryCostLayerKeeper(_layers, _consumptions, _items, new InMemoryRepository<StockItemCategory>(), _quants, _movements, locator);
    }
}
