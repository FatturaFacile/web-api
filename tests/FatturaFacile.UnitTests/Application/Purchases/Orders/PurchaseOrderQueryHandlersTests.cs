// <copyright file="PurchaseOrderQueryHandlersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Purchases.Orders;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Purchases.Orders;

public sealed class PurchaseOrderQueryHandlersTests
{
    private readonly PurchasesHarness _purchases = new();

    [Fact]
    public async Task List_ReturnsTheNewestOrdersFirstWithTheSupplierAndTheLines()
    {
        var acme = _purchases.AddSupplier("Acme");
        var old = _purchases.AddOrder("PO-1", supplier: acme.Id, date: new DateOnly(2026, 1, 1));
        var recent = _purchases.AddOrder("PO-2", supplier: acme.Id, date: new DateOnly(2026, 3, 1));
        _ = _purchases.AddItem(recent, "B", 1);
        _ = _purchases.AddItem(recent, "A", 0);
        _ = _purchases.AddItem(old, "C", 0);

        var result = await CreateHandler().Handle(new ListPurchaseOrdersQuery(GridRequest.Default), CancellationToken.None);

        var rows = result.Page!.Items;
        Assert.Equal(["PO-2", "PO-1"], rows.Select(o => o.OrderNumber));
        Assert.Equal(["A", "B"], rows[0].Items!.Select(i => i.Description));
        Assert.Equal(["C"], rows[1].Items!.Select(i => i.Description));
        Assert.All(rows, o => Assert.Equal("Acme", o.Supplier!.Name));
    }

    [Fact]
    public async Task List_WithoutSupplierOrLinesLeavesTheSummaryEmpty()
    {
        _ = _purchases.AddOrder("PO-1");

        var result = await CreateHandler().Handle(new ListPurchaseOrdersQuery(GridRequest.Default), CancellationToken.None);

        var row = Assert.Single(result.Page!.Items);
        Assert.Null(row.Supplier);
        Assert.Empty(row.Items!);
    }

    [Fact]
    public async Task List_AppliesTheGridPaginationSortAndColumnValues()
    {
        for (var index = 0; index < 5; index++)
        {
            _ = _purchases.AddOrder("PO-" + index.ToString(System.Globalization.CultureInfo.InvariantCulture));
        }

        var handler = CreateHandler();

        var page = await handler.Handle(new ListPurchaseOrdersQuery(new GridRequest(page: 2, perPage: 2) { SortBy = "order_number", SortDirection = GridSortDirection.Descending }), CancellationToken.None);
        var values = await handler.Handle(new ListPurchaseOrdersQuery(GridRequest.Parse([new("grid_values", ["status"])])), CancellationToken.None);

        Assert.Equal(["PO-2", "PO-1"], page.Page!.Items.Select(o => o.OrderNumber));
        Assert.Equal(5, page.Page.Total);
        Assert.True(values.IsValues);
        Assert.Single(values.Values!.Values);
    }

    [Fact]
    public async Task List_NullRequest_Throws() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => CreateHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public void Columns_ExposeTheStoredAttributes()
    {
        Assert.True(PurchaseOrderListing.Columns.TryGet("order_number", out _));
        Assert.True(PurchaseOrderListing.Columns.TryGet("delivery_due_date", out _));
        Assert.False(PurchaseOrderListing.Columns.TryGet("deleted_at", out _));
    }

    private ListPurchaseOrdersQueryHandler CreateHandler() =>
        new(_purchases.Orders, _purchases.OrderItems, _purchases.Contacts, new GridQuery(new FakeQueryExecutor()), TestMapper.Create());
}
