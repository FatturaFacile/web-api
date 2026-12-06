// <copyright file="GoodsReceiptQueryHandlersTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Purchases.GoodsReceipts;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Purchases.GoodsReceipts;

public sealed class GoodsReceiptQueryHandlersTests
{
    private readonly PurchasesHarness _purchases = new();

    [Fact]
    public async Task List_ReturnsTheNewestReceiptsFirst()
    {
        _ = _purchases.AddReceipt("GR-1", date: new DateOnly(2026, 1, 1));
        _ = _purchases.AddReceipt("GR-2", date: new DateOnly(2026, 3, 1));

        var result = await CreateListHandler().Handle(new ListGoodsReceiptsQuery(GridRequest.Default), CancellationToken.None);

        Assert.Equal(["GR-2", "GR-1"], result.Page!.Items.Select(r => r.ReceiptNumber));
    }

    [Fact]
    public async Task List_AppliesTheGridPaginationAndColumnValues()
    {
        for (var index = 0; index < 3; index++)
        {
            _ = _purchases.AddReceipt("GR-" + index.ToString(System.Globalization.CultureInfo.InvariantCulture));
        }

        var handler = CreateListHandler();

        var page = await handler.Handle(new ListGoodsReceiptsQuery(new GridRequest(page: 2, perPage: 2) { SortBy = "receipt_number", SortDirection = GridSortDirection.Descending }), CancellationToken.None);
        var values = await handler.Handle(new ListGoodsReceiptsQuery(GridRequest.Parse([new("grid_values", ["receipt_number"])])), CancellationToken.None);

        Assert.Equal(["GR-0"], page.Page!.Items.Select(r => r.ReceiptNumber));
        Assert.True(values.IsValues);
    }

    [Fact]
    public async Task List_NullRequest_Throws() =>
        await Assert.ThrowsAsync<ArgumentNullException>(() => CreateListHandler().Handle(null!, CancellationToken.None));

    [Fact]
    public void Columns_ExposeTheStoredAttributes()
    {
        Assert.True(GoodsReceiptListing.Columns.TryGet("receipt_number", out _));
        Assert.True(GoodsReceiptListing.Columns.TryGet("purchase_order_id", out _));
        Assert.False(GoodsReceiptListing.Columns.TryGet("deleted_at", out _));
    }

    [Fact]
    public async Task Get_ReturnsTheReceiptWithItsLinesOldestFirst()
    {
        var receipt = _purchases.AddReceipt();
        _ = _purchases.AddReceiptItem(receipt, "Late", ageMinutes: 5);
        _ = _purchases.AddReceiptItem(receipt, "Early", ageMinutes: 1);
        var other = _purchases.AddReceipt("GR-2");
        _ = _purchases.AddReceiptItem(other, "Other");
        var handler = new GetGoodsReceiptQueryHandler(_purchases.Receipts, _purchases.ReceiptAssembler);

        var dto = await handler.Handle(new GetGoodsReceiptQuery(receipt.Id), CancellationToken.None);

        Assert.Equal(["Early", "Late"], dto.Items!.Select(i => i.Description));
        Assert.Equal(receipt.ReceiptNumber, dto.ReceiptNumber);
    }

    [Fact]
    public async Task Get_MissingOrNullRequest_Fails()
    {
        var handler = new GetGoodsReceiptQueryHandler(_purchases.Receipts, _purchases.ReceiptAssembler);

        await Assert.ThrowsAsync<EntityNotFoundException>(() => handler.Handle(new GetGoodsReceiptQuery(Guid.NewGuid()), CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }

    [Fact]
    public void Assembler_NullReceipt_Throws() =>
        Assert.Throws<ArgumentNullException>(() => _purchases.ReceiptAssembler.AssembleAsync(null!, CancellationToken.None).IsCompleted);

    private ListGoodsReceiptsQueryHandler CreateListHandler() =>
        new(_purchases.Receipts, new GridQuery(new FakeQueryExecutor()), TestMapper.Create());
}
