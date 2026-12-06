// <copyright file="ListPurchaseReturnsQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class ListPurchaseReturnsQueryHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_ListsTheLatestReturnDateFirstWithTheirLines()
    {
        var order = _harness.AddFulfilmentOrder();
        var line = _harness.AddFulfilmentLine(order);
        var older = _harness.AddPurchaseReturn(order, line, number: "RTV-OLD");
        var newer = _harness.AddPurchaseReturn(order, line, number: "RTV-NEW");
        SetReturnDate(older, "2026-12-01");
        SetReturnDate(newer, "2026-12-09");

        var result = await _harness.Send(new ListPurchaseReturnsQuery(new GridRequest()));

        Assert.Equal(["RTV-NEW", "RTV-OLD"], result.Page!.Items.Select(r => r.ReturnNumber));
        Assert.All(result.Page.Items, r => Assert.Single(r.Lines!));
    }

    [Fact]
    public async Task Handle_SortsPagesAndListsColumnValues()
    {
        var order = _harness.AddFulfilmentOrder();
        var line = _harness.AddFulfilmentLine(order);
        _ = _harness.AddPurchaseReturn(order, line, number: "RTV-A");
        _ = _harness.AddPurchaseReturn(order, line, credit: false, number: "RTV-B");
        _ = _harness.AddPurchaseReturn(order, line, number: "RTV-C");

        var sorted = await _harness.Send(new ListPurchaseReturnsQuery(new GridRequest { SortBy = "return_number", SortDirection = GridSortDirection.Descending }));
        var paged = await _harness.Send(new ListPurchaseReturnsQuery(new GridRequest { Page = 2, PerPage = 2 }));
        var values = await _harness.Send(new ListPurchaseReturnsQuery(new GridRequest { ValuesColumn = "status" }));

        Assert.Equal(["RTV-C", "RTV-B", "RTV-A"], sorted.Page!.Items.Select(r => r.ReturnNumber));
        Assert.Equal((3, 2), (paged.Page!.Total, paged.Page.CurrentPage));
        Assert.True(values.IsValues);
    }

    [Fact]
    public async Task Handle_NoReturnsGivesAnEmptyPage()
    {
        var result = await _harness.Send(new ListPurchaseReturnsQuery(new GridRequest()));

        Assert.Empty(result.Page!.Items);
        Assert.Equal(0, result.Page.Total);
    }

    [Fact]
    public async Task Handle_RefusesANullRequest() =>
        _ = await Assert.ThrowsAsync<ArgumentNullException>(() => _harness.Handler<ListPurchaseReturnsQuery, GridResult<PurchaseReturnDto>>().Handle(null!, CancellationToken.None));

    private static void SetReturnDate(FatturaFacile.Domain.Procurement.PurchaseReturn purchaseReturn, string day) =>
        ProcurementHarness.SetProperty(purchaseReturn, nameof(FatturaFacile.Domain.Procurement.PurchaseReturn.ReturnDate), TestDays.Of(day));
}
