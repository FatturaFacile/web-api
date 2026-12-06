// <copyright file="ListGoodsReceiptsQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class ListGoodsReceiptsQueryHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_ListsTheLatestReceivedFirstWithTheirLines()
    {
        var order = _harness.AddFulfilmentOrder();
        var line = _harness.AddFulfilmentLine(order);
        var older = _harness.AddPurchaseReceipt(order, "RCV-OLD", "2026-12-01");
        var newer = _harness.AddPurchaseReceipt(order, "RCV-NEW", "2026-12-05");
        _ = _harness.AddPurchaseReceiptLine(older, line);
        _ = _harness.AddPurchaseReceiptLine(newer, line);
        _ = _harness.AddPurchaseReceiptLine(newer, line);

        var result = await _harness.Send(new ListGoodsReceiptsQuery(new GridRequest()));

        Assert.Equal(["RCV-NEW", "RCV-OLD"], result.Page!.Items.Select(r => r.ReceiptNumber));
        Assert.Equal([2, 1], result.Page.Items.Select(r => r.Lines!.Count));
        Assert.Equal(2, result.Page.Total);
    }

    [Fact]
    public async Task Handle_FiltersByPurchaseOrder()
    {
        var first = _harness.AddFulfilmentOrder();
        var second = _harness.AddFulfilmentOrder();
        _ = _harness.AddPurchaseReceipt(first, "RCV-1");
        _ = _harness.AddPurchaseReceipt(second, "RCV-2");

        var result = await _harness.Send(new ListGoodsReceiptsQuery(new GridRequest(), second.Id));
        var none = await _harness.Send(new ListGoodsReceiptsQuery(new GridRequest(), Guid.Empty));

        Assert.Equal("RCV-2", Assert.Single(result.Page!.Items).ReceiptNumber);
        Assert.Empty(none.Page!.Items);
    }

    [Fact]
    public async Task Handle_AReceiptWithoutLinesShowsAnEmptyList()
    {
        _ = _harness.AddPurchaseReceipt(_harness.AddFulfilmentOrder());

        var result = await _harness.Send(new ListGoodsReceiptsQuery(new GridRequest()));

        Assert.Empty(Assert.Single(result.Page!.Items).Lines!);
    }

    [Fact]
    public async Task Handle_SortsAndPagesWithTheGridProtocol()
    {
        var order = _harness.AddFulfilmentOrder();
        _ = _harness.AddPurchaseReceipt(order, "RCV-A", "2026-12-01");
        _ = _harness.AddPurchaseReceipt(order, "RCV-B", "2026-12-02");
        _ = _harness.AddPurchaseReceipt(order, "RCV-C", "2026-12-03");

        var sorted = await _harness.Send(new ListGoodsReceiptsQuery(new GridRequest { SortBy = "receipt_number", SortDirection = GridSortDirection.Ascending }));
        var paged = await _harness.Send(new ListGoodsReceiptsQuery(new GridRequest { Page = 2, PerPage = 2 }));

        Assert.Equal(["RCV-A", "RCV-B", "RCV-C"], sorted.Page!.Items.Select(r => r.ReceiptNumber));
        Assert.Equal(("RCV-A", 2, 3), (Assert.Single(paged.Page!.Items).ReceiptNumber, paged.Page.CurrentPage, paged.Page.Total));
    }

    [Fact]
    public async Task Handle_ListsTheColumnValuesWithoutLoadingLines()
    {
        var order = _harness.AddFulfilmentOrder();
        _ = _harness.AddPurchaseReceipt(order, "RCV-A");
        _ = _harness.AddPurchaseReceipt(order, "RCV-B");

        var result = await _harness.Send(new ListGoodsReceiptsQuery(new GridRequest { ValuesColumn = "receipt_number" }));

        Assert.True(result.IsValues);
        Assert.Null(result.Page);
    }

    [Fact]
    public async Task Handle_RefusesANullRequest() =>
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Handler<ListGoodsReceiptsQuery, GridResult<PurchaseReceiptDto>>().Handle(null!, CancellationToken.None));
}
