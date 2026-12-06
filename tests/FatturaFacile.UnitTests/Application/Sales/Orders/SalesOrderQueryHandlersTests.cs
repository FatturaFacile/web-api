// <copyright file="SalesOrderQueryHandlersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Sales.Orders;
using FatturaFacile.Domain.Sales;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Sales.Orders;

public sealed class SalesOrderQueryHandlersTests
{
    private readonly SalesOrderHarness _sales = new();

    [Fact]
    public async Task List_ReturnsTheNewestOrdersFirstWithTheContactAndTheLineCount()
    {
        var acme = _sales.AddContact("Acme");
        var old = _sales.AddOrder("SO-1", contact: acme.Id, date: new DateOnly(2026, 1, 1));
        var recent = _sales.AddOrder("SO-2", contact: acme.Id, date: new DateOnly(2026, 3, 1));
        _ = _sales.AddItem(recent, "A", 0);
        _ = _sales.AddItem(recent, "B", 1);
        _ = _sales.AddItem(old, "C", 0);

        var result = await CreateListHandler().Handle(new ListSalesOrdersQuery(GridRequest.Default), CancellationToken.None);

        var rows = result.Page!.Items;
        Assert.Equal(["SO-2", "SO-1"], rows.Select(o => o.OrderNumber));
        Assert.Equal([2, 1], rows.Select(o => o.ItemsCount));
        Assert.All(rows, o => Assert.Equal("Acme", o.Contact!.Name));
        Assert.All(rows, o => Assert.Null(o.Items));
        Assert.All(rows, o => Assert.Empty(o.Holds));
    }

    [Fact]
    public async Task List_WithoutLinesCountsZeroAndWithoutAContactOmitsTheSummary()
    {
        _ = _sales.AddOrder("SO-1");

        var result = await CreateListHandler().Handle(new ListSalesOrdersQuery(GridRequest.Default), CancellationToken.None);

        var row = Assert.Single(result.Page!.Items);
        Assert.Equal(0, row.ItemsCount);
        Assert.Null(row.Contact);
    }

    [Fact]
    public async Task List_FiltersByStatusIgnoringBlankFilters()
    {
        _ = _sales.AddOrder("SO-1", status: SalesOrderStatus.Confirmed);
        _ = _sales.AddOrder("SO-2", status: SalesOrderStatus.Draft);
        var handler = CreateListHandler();

        var confirmed = await handler.Handle(new ListSalesOrdersQuery(GridRequest.Default, " confirmed "), CancellationToken.None);
        var blank = await handler.Handle(new ListSalesOrdersQuery(GridRequest.Default, " "), CancellationToken.None);

        Assert.Equal(["SO-1"], confirmed.Page!.Items.Select(o => o.OrderNumber));
        Assert.Equal(2, blank.Page!.Total);
    }

    [Fact]
    public async Task List_AppliesTheGridPaginationSortAndColumnValues()
    {
        for (var index = 0; index < 5; index++)
        {
            _ = _sales.AddOrder("SO-" + index.ToString(System.Globalization.CultureInfo.InvariantCulture), status: index % 2 == 0 ? SalesOrderStatus.Draft : SalesOrderStatus.Confirmed);
        }

        var handler = CreateListHandler();

        var page = await handler.Handle(new ListSalesOrdersQuery(new GridRequest(page: 2, perPage: 2) { SortBy = "order_number", SortDirection = GridSortDirection.Descending }), CancellationToken.None);
        var values = await handler.Handle(new ListSalesOrdersQuery(GridRequest.Parse([new("grid_values", ["status"])])), CancellationToken.None);

        Assert.Equal(["SO-2", "SO-1"], page.Page!.Items.Select(o => o.OrderNumber));
        Assert.Equal(5, page.Page.Total);
        Assert.True(values.IsValues);
        Assert.Equal(2, values.Values!.Values.Count);
    }

    [Fact]
    public async Task List_NullRequest_Throws() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => CreateListHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public void Columns_ExposeTheStoredAttributes()
    {
        Assert.True(SalesOrderListing.Columns.TryGet("order_number", out _));
        Assert.True(SalesOrderListing.Columns.TryGet("incoterm", out _));
        Assert.False(SalesOrderListing.Columns.TryGet("deleted_at", out _));
    }

    [Fact]
    public async Task Lines_ListsTheLinesOfTheOrdersThatAreNotCancelledNewestFirst()
    {
        var acme = _sales.AddContact("Acme");
        var open = _sales.AddOrder("SO-1", SalesOrderStatus.Confirmed, acme.Id, new DateOnly(2026, 2, 1));
        var cancelled = _sales.AddOrder("SO-2", SalesOrderStatus.Cancelled, acme.Id);
        var first = _sales.AddItem(open, "Old line", 0, quantity: 5m, unitPrice: 10m, taxRate: 22m, delivered: 2m);
        first.StampCreated(SalesFixtures.Now.AddDays(-2), by: null);
        var second = _sales.AddItem(open, "New line", 1);
        second.StampCreated(SalesFixtures.Now, by: null);
        var hidden = _sales.AddItem(cancelled, "Cancelled line");
        hidden.StampCreated(SalesFixtures.Now, by: null);

        var result = await CreateLinesHandler().Handle(new ListSalesOrderLinesQuery(GridRequest.Default), CancellationToken.None);

        var rows = result.Page!.Items;
        Assert.Equal(["New line", "Old line"], rows.Select(r => r.Description));
        var line = rows[1];
        Assert.Equal(("SO-1", new DateOnly(2026, 2, 1), "Acme"), (line.OrderNumber, line.OrderDate, line.Contact));
        Assert.Equal((5m, 2m, 3m, 10m, 22m), (line.Quantity, line.QuantityDelivered, line.OpenQuantity, line.UnitPrice, line.TaxRate));
        Assert.Equal(open.Id, line.SalesOrderId);
    }

    [Fact]
    public async Task Lines_FiltersByContactProductAndOpenQuantity()
    {
        var acme = _sales.AddContact("Acme");
        var beta = _sales.AddContact("Beta");
        var product = Guid.NewGuid();
        var acmeOrder = _sales.AddOrder("SO-1", SalesOrderStatus.Confirmed, acme.Id);
        var betaOrder = _sales.AddOrder("SO-2", SalesOrderStatus.Confirmed, beta.Id);
        var delivered = _sales.AddItem(acmeOrder, "Delivered", quantity: 2m, delivered: 2m);
        var pending = _sales.AddItem(acmeOrder, "Pending", position: 1, quantity: 2m, delivered: 1m);
        pending.SetProduct(product);
        _ = _sales.AddItem(betaOrder, "Beta line");
        var handler = CreateLinesHandler();

        var byContact = await handler.Handle(new ListSalesOrderLinesQuery(GridRequest.Default, ContactId: acme.Id), CancellationToken.None);
        var byProduct = await handler.Handle(new ListSalesOrderLinesQuery(GridRequest.Default, ProductId: product), CancellationToken.None);
        var openOnly = await handler.Handle(new ListSalesOrderLinesQuery(GridRequest.Default, OpenOnly: true), CancellationToken.None);

        Assert.Equal(2, byContact.Page!.Total);
        Assert.Equal(["Pending"], byProduct.Page!.Items.Select(r => r.Description));
        Assert.DoesNotContain(openOnly.Page!.Items, r => r.Id == delivered.Id);
        Assert.Equal(2, openOnly.Page.Total);
    }

    [Fact]
    public async Task Lines_WithoutAVisibleContactHaveAnEmptyName()
    {
        var order = _sales.AddOrder("SO-1", SalesOrderStatus.Confirmed);
        _ = _sales.AddItem(order);

        var result = await CreateLinesHandler().Handle(new ListSalesOrderLinesQuery(GridRequest.Default), CancellationToken.None);

        Assert.Equal(string.Empty, Assert.Single(result.Page!.Items).Contact);
    }

    [Fact]
    public async Task Lines_AnswerTheColumnValuesOfAGridRequest()
    {
        var order = _sales.AddOrder("SO-1", SalesOrderStatus.Confirmed);
        _ = _sales.AddItem(order);

        var result = await CreateLinesHandler().Handle(new ListSalesOrderLinesQuery(GridRequest.Parse([new("grid_values", ["order_number"])])), CancellationToken.None);

        Assert.True(result.IsValues);
    }

    [Fact]
    public async Task Lines_NullRequest_Throws() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => CreateLinesHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public void LineColumns_ExposeTheJoinedAttributes()
    {
        Assert.True(SalesOrderLineListing.Columns.TryGet("order_number", out _));
        Assert.True(SalesOrderLineListing.Columns.TryGet("contact_id", out _));
        Assert.False(SalesOrderLineListing.Columns.TryGet("line_total", out _));
    }

    private ListSalesOrdersQueryHandler CreateListHandler() =>
        new(_sales.Orders, _sales.Items, _sales.Contacts, new GridQuery(new FakeQueryExecutor()), TestMapper.Create());

    private ListSalesOrderLinesQueryHandler CreateLinesHandler() =>
        new(_sales.Items, _sales.Orders, _sales.Contacts, new GridQuery(new FakeQueryExecutor()));
}
