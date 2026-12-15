// <copyright file="SalesOrderStockHandlersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Catalog.PriceLists;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Sales.Orders;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Orders;

public sealed class SalesOrderStockHandlersTests
{
    private readonly SalesOrderHarness _sales = new();
    private readonly Mock<IProductLookup> _products = new();

    [Fact]
    public async Task Backorders_ListTheOpenLinesOfTheOpenOrdersOldestFirst()
    {
        var late = _sales.AddOrder("SO-2", SalesOrderStatus.Confirmed, date: new DateOnly(2026, 3, 1));
        var early = _sales.AddOrder("SO-1", SalesOrderStatus.InFulfillment, date: new DateOnly(2026, 2, 1));
        var closed = _sales.AddOrder("SO-3", SalesOrderStatus.Completed);
        _sales.AddItem(late, "Late", quantity: 2m, unitPrice: 10m);
        _sales.AddItem(early, "Early", quantity: 4m, unitPrice: 25m, delivered: 1m, reserved: 1m);
        _sales.AddItem(early, "Done", position: 1, quantity: 1m, delivered: 1m);
        _sales.AddItem(closed, "Closed");

        var result = await BackorderHandler().Handle(new ListBackordersQuery(GridRequest.Default), CancellationToken.None);

        var rows = result.Page!.Items;
        Assert.Equal(["Early", "Late"], rows.Select(r => r.Description));
        Assert.Equal(("SO-1", SalesOrderStatus.InFulfillment, 4m, 1m, 3m), (rows[0].OrderNumber, rows[0].OrderStatus, rows[0].QuantityOrdered, rows[0].QuantityDelivered, rows[0].QuantityOpen));
        Assert.Equal((1m, 75m), (rows[0].QuantityReserved, rows[0].OpenNetValue));
    }

    [Fact]
    public async Task Backorders_FilterByCustomerAndProduct()
    {
        var (acme, beta, product) = (Guid.NewGuid(), Guid.NewGuid(), Guid.NewGuid());
        var first = _sales.AddOrder("SO-1", SalesOrderStatus.Confirmed, acme);
        var second = _sales.AddOrder("SO-2", SalesOrderStatus.Confirmed, beta);
        _sales.AddItem(first, "Plain");
        _sales.AddItem(first, "Tagged", position: 1).SetProduct(product);
        _sales.AddItem(second, "Other");
        var handler = BackorderHandler();

        var byContact = await handler.Handle(new ListBackordersQuery(GridRequest.Default, ContactId: beta), CancellationToken.None);
        var byProduct = await handler.Handle(new ListBackordersQuery(GridRequest.Default, ProductId: product), CancellationToken.None);

        Assert.Equal(["Other"], byContact.Page!.Items.Select(r => r.Description));
        Assert.Equal(["Tagged"], byProduct.Page!.Items.Select(r => r.Description));
    }

    [Fact]
    public async Task Backorders_RequireAQuery() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => BackorderHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task BackorderValidator_ChecksTheReferencesAndThePageSize()
    {
        var contact = _sales.AddContact("Acme");
        _products.Setup(p => p.ExistsAsync(It.IsAny<Guid>(), It.IsAny<CancellationToken>())).ReturnsAsync(false);
        var validator = new ListBackordersQueryValidator(_sales.Contacts, _products.Object);

        var good = await validator.ValidateAsync(new ListBackordersQuery(GridRequest.Default, ContactId: contact.Id));
        var bad = await validator.ValidateAsync(new ListBackordersQuery(new GridRequest(page: 1, perPage: 4), Guid.NewGuid(), Guid.NewGuid()));

        Assert.True(good.IsValid);
        Assert.Equal(["contact_id", "per_page", "product_id"], bad.Errors.Select(e => e.PropertyName).Order(StringComparer.Ordinal));
    }

    [Fact]
    public void BackorderValidator_RequiresItsDependencies()
    {
        Assert.Throws<ArgumentNullException>(() => new ListBackordersQueryValidator(null!, _products.Object));
        Assert.Throws<ArgumentNullException>(() => new ListBackordersQueryValidator(_sales.Contacts, null!));
    }

    [Fact]
    public async Task Availability_TreatsEveryLineAsFullyAvailable()
    {
        var order = _sales.AddOrder("SO-1", SalesOrderStatus.Confirmed);
        _sales.AddItem(order, "Second", position: 1, quantity: 5m, delivered: 2m, reserved: 1m);
        _sales.AddItem(order, "First", quantity: 1m, delivered: 1m);

        var dto = await AvailabilityHandler().Handle(new GetSalesOrderAvailabilityQuery(order.Id), CancellationToken.None);

        Assert.Equal((order.Id, null, true), (dto.SalesOrderId, dto.WarehouseId, dto.FullyAvailable));
        Assert.Equal(["First", "Second"], dto.Lines.Select(l => l.Description));
        var second = dto.Lines[1];
        Assert.Equal((5m, 2m, 3m, 1m, 3m, 0m), (second.QuantityOrdered, second.QuantityDelivered, second.QuantityOpen, second.QuantityReserved, second.QuantityPromisable, second.Shortage));
        Assert.False(second.StockRelevant);
        Assert.True(second.FullyAvailable);
    }

    [Fact]
    public async Task Availability_OfAnUnknownOrderIsNotFound() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => AvailabilityHandler().Handle(new GetSalesOrderAvailabilityQuery(Guid.NewGuid()), CancellationToken.None));

    [Fact]
    public async Task Availability_RequiresAQuery() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => AvailabilityHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public async Task Availability_EchoesTheNamedWarehouse()
    {
        var order = _sales.AddOrder("SO-1", SalesOrderStatus.Confirmed);
        var warehouse = _sales.AddWarehouse();

        var dto = await AvailabilityHandler().Handle(new GetSalesOrderAvailabilityQuery(order.Id) { WarehouseId = new Optional<Guid?>(warehouse.Id) }, CancellationToken.None);

        Assert.Equal(warehouse.Id, dto.WarehouseId);
    }

    [Fact]
    public async Task WarehouseValidators_AcceptTheWarehousesOfTheTenantOnly()
    {
        var known = new Optional<Guid?>(_sales.AddWarehouse().Id);
        var unknown = new Optional<Guid?>(Guid.NewGuid());

        var availability = new GetSalesOrderAvailabilityQueryValidator(_sales.Warehouses);
        var reserve = new ReserveSalesOrderCommandValidator(_sales.Warehouses);

        Assert.True((await availability.ValidateAsync(new GetSalesOrderAvailabilityQuery(Guid.NewGuid()))).IsValid);
        Assert.True((await reserve.ValidateAsync(new ReserveSalesOrderCommand(Guid.NewGuid()))).IsValid);
        Assert.True((await availability.ValidateAsync(new GetSalesOrderAvailabilityQuery(Guid.NewGuid()) { WarehouseId = known })).IsValid);
        Assert.True((await reserve.ValidateAsync(new ReserveSalesOrderCommand(Guid.NewGuid()) { WarehouseId = known })).IsValid);
        Assert.Equal(SalesOrderWarehouseRules.Field, Assert.Single((await availability.ValidateAsync(new GetSalesOrderAvailabilityQuery(Guid.NewGuid()) { WarehouseId = unknown })).Errors).PropertyName);
        Assert.Equal(SalesOrderWarehouseRules.Field, Assert.Single((await reserve.ValidateAsync(new ReserveSalesOrderCommand(Guid.NewGuid()) { WarehouseId = unknown })).Errors).PropertyName);
    }

    [Fact]
    public async Task Reserve_WithoutWarehousesIsRefusedOnTheWarehouse()
    {
        var order = _sales.AddOrder("SO-1", SalesOrderStatus.Confirmed);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => ReserveHandler().Handle(new ReserveSalesOrderCommand(order.Id), CancellationToken.None));

        Assert.Contains(SalesOrderWarehouseRules.Field, error.Errors.Keys);
    }

    [Fact]
    public async Task Reserve_WithAnInactiveWarehouseOnlyIsRefusedOnTheWarehouse()
    {
        var order = _sales.AddOrder("SO-1", SalesOrderStatus.Confirmed);
        _ = _sales.AddWarehouse("Closed", active: false);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => ReserveHandler().Handle(new ReserveSalesOrderCommand(order.Id), CancellationToken.None));

        Assert.Contains(SalesOrderWarehouseRules.Field, error.Errors.Keys);
    }

    [Fact]
    public async Task Reserve_WithAWarehouseAnswersTheOrderWithoutReservingAnything()
    {
        var order = _sales.AddOrder("SO-1", SalesOrderStatus.Confirmed);
        _ = _sales.AddItem(order, "Line", quantity: 3m);
        _ = _sales.AddWarehouse("Main", primary: true);

        var dto = await ReserveHandler().Handle(new ReserveSalesOrderCommand(order.Id), CancellationToken.None);

        Assert.Equal(order.Id, dto.Id);
        Assert.Equal(0m, Assert.Single(_sales.Items.Items).QuantityReserved);
    }

    [Fact]
    public async Task Reserve_WithANamedWarehouseAnswersTheOrder()
    {
        var order = _sales.AddOrder("SO-1", SalesOrderStatus.Confirmed);
        var named = _sales.AddWarehouse("Named", active: false);

        var dto = await ReserveHandler().Handle(new ReserveSalesOrderCommand(order.Id) { WarehouseId = new Optional<Guid?>(named.Id) }, CancellationToken.None);

        Assert.Equal(order.Id, dto.Id);
    }

    [Fact]
    public async Task Reserve_WithAnUnknownNamedWarehouseIsRefusedOnTheWarehouse()
    {
        var order = _sales.AddOrder("SO-1", SalesOrderStatus.Confirmed);
        _ = _sales.AddWarehouse();

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => ReserveHandler().Handle(new ReserveSalesOrderCommand(order.Id) { WarehouseId = new Optional<Guid?>(Guid.NewGuid()) }, CancellationToken.None));

        Assert.Contains(SalesOrderWarehouseRules.Field, error.Errors.Keys);
    }

    [Fact]
    public async Task Reserve_OfAClosedOrderIsRefusedOnTheStatus()
    {
        var order = _sales.AddOrder("SO-1", SalesOrderStatus.Completed);

        var error = await Assert.ThrowsAsync<RequestValidationException>(() => ReserveHandler().Handle(new ReserveSalesOrderCommand(order.Id), CancellationToken.None));

        Assert.Contains(ReserveSalesOrderCommandHandler.StatusField, error.Errors.Keys);
    }

    [Fact]
    public async Task Reserve_OfAnUnknownOrderIsNotFound() =>
        await Assert.ThrowsAsync<EntityNotFoundException>(() => ReserveHandler().Handle(new ReserveSalesOrderCommand(Guid.NewGuid()), CancellationToken.None));

    [Fact]
    public async Task Reserve_RequiresACommand() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => ReserveHandler().Handle(null!, CancellationToken.None));

    private ListBackordersQueryHandler BackorderHandler() => new(_sales.Items, _sales.Orders, new GridQuery(new FakeQueryExecutor()));

    private GetSalesOrderAvailabilityQueryHandler AvailabilityHandler() => new(_sales.Orders, _sales.Items);

    private ReserveSalesOrderCommandHandler ReserveHandler() => new(_sales.Orders, _sales.Warehouses, _sales.Assembler);
}
