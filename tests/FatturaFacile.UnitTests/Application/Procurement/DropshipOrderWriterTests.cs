// <copyright file="DropshipOrderWriterTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Procurement.Dropshipments;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class DropshipOrderWriterTests : IDisposable
{
    private static readonly DateOnly Today = new(2026, 12, 1);
    private static readonly Dictionary<string, string> Address = new(StringComparer.Ordinal) { ["name"] = "Final Customer", ["street"] = "Via Roma", ["postal_code"] = "6900", ["city"] = "Lugano", ["country_code"] = "CH" };

    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task WriteAsync_OrdersEveryItemWhenNoLineIsRequested()
    {
        var supplier = _harness.AddSupplier();
        var sales = _harness.AddDropshipSalesOrder("IT", true, ("Widget", 5m), ("Gadget", 2m));
        var input = _harness.DropshipInput(sales, supplier) with { Lines = null };

        var order = await Write(sales, input);

        var lines = _harness.Repository<PurchaseOrderLine>().Items.Where(l => l.PurchaseOrderId == order.Id).OrderBy(l => l.LineNumber).ToList();
        Assert.Equal([5m, 2m], lines.Select(l => l.QuantityOrdered));
        Assert.Equal(("dropship", true, sales.Id), (order.OrderType, order.IsDropship, order.SalesOrderId));
    }

    [Fact]
    public async Task WriteAsync_LastRequestOfAnItemWins()
    {
        var supplier = _harness.AddSupplier();
        var sales = _harness.AddDropshipSalesOrder("IT", true, ("Widget", 5m));
        var item = _harness.Repository<SalesOrderItem>().Items.Single();
        var input = _harness.DropshipInput(sales, supplier) with
        {
            Lines = [new DropshipLineInput { SalesOrderItemId = item.Id, UnitPrice = 10m }, new DropshipLineInput { SalesOrderItemId = item.Id, UnitPrice = 12m }],
        };

        var order = await Write(sales, input);

        var line = Assert.Single(_harness.Repository<PurchaseOrderLine>().Items, l => l.PurchaseOrderId == order.Id);
        Assert.Equal(12m, line.UnitPrice);
    }

    [Fact]
    public async Task WriteAsync_ExpectsTheGoodsOnTheRequestedDateOrAWeekAfterTheOrder()
    {
        var supplier = _harness.AddSupplier();
        var sales = _harness.AddDropshipSalesOrder("IT", true, ("Widget", 5m));
        var requested = _harness.DropshipInput(sales, supplier) with { ExpectedDeliveryDate = new DateOnly(2026, 12, 20) };

        var withDate = await Write(sales, requested);
        var withoutDate = await Write(sales, requested with { ExpectedDeliveryDate = null });

        Assert.Equal(new DateOnly(2026, 12, 20), withDate.ExpectedDeliveryDate);
        Assert.Equal(Today.AddDays(7), withoutDate.ExpectedDeliveryDate);
    }

    [Fact]
    public async Task WriteAsync_KeepsTheAddressAndTheNotesOnTheOrder()
    {
        var supplier = _harness.AddSupplier();
        var sales = _harness.AddDropshipSalesOrder("IT", true, ("Widget", 5m));

        var order = await Write(sales, _harness.DropshipInput(sales, supplier));

        Assert.Contains("Lugano", order.ShippingAddress, StringComparison.Ordinal);
        Assert.Equal("Ship fast", order.Notes);
    }

    [Fact]
    public async Task WriteAsync_RefusesAnItemOfAnotherSalesOrder()
    {
        var supplier = _harness.AddSupplier();
        var sales = _harness.AddDropshipSalesOrder("IT", true, ("Widget", 5m));
        var input = _harness.DropshipInput(sales, supplier) with { Lines = [new DropshipLineInput { SalesOrderItemId = Guid.NewGuid(), UnitPrice = 1m }] };

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Write(sales, input));

        Assert.Equal(["lines"], error.Errors.Keys);
        Assert.Empty(_harness.Repository<PurchaseOrder>().Items);
    }

    [Fact]
    public async Task WriteAsync_RefusesASalesOrderWithoutLines()
    {
        var supplier = _harness.AddSupplier();
        var sales = _harness.AddDropshipSalesOrder("IT", true, ("Widget", 5m));
        foreach (var item in _harness.Repository<SalesOrderItem>().Items.Where(i => i.SalesOrderId == sales.Id).ToList())
        {
            _ = _harness.Repository<SalesOrderItem>().Items.Remove(item);
        }

        var input = _harness.DropshipInput(sales, supplier) with { Lines = null };

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => Write(sales, input));

        Assert.Equal(["lines"], error.Errors.Keys);
    }

    [Fact]
    public async Task WriteAsync_RefusesMissingArguments()
    {
        var supplier = _harness.AddSupplier();
        var sales = _harness.AddDropshipSalesOrder();
        var input = _harness.DropshipInput(sales, supplier);
        var writer = _harness.Service<DropshipOrderWriter>();

        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => writer.WriteAsync(null!, input, Address, Today, CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => writer.WriteAsync(sales, null!, Address, Today, CancellationToken.None));
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => writer.WriteAsync(sales, input, null!, Today, CancellationToken.None));
    }

    private Task<PurchaseOrder> Write(SalesOrder sales, DropshipmentInput input) =>
        _harness.Service<DropshipOrderWriter>().WriteAsync(sales, input, Address, Today, CancellationToken.None);
}
