// <copyright file="ListRfqsQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Procurement.Rfqs;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class ListRfqsQueryHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_ListsEveryRfqOfTheTenant()
    {
        var supplier = _harness.AddOrderableSupplier();
        _ = await _harness.CreateDraftAsync("Alpha", supplier.Id);
        _ = await _harness.CreateDraftAsync("Beta", supplier.Id);

        var result = await _harness.Send(new ListRfqsQuery(GridRequest.Default));

        Assert.Equal(2, result.Page!.Total);
        Assert.Equal(2, result.Page.Items.Count);
    }

    [Fact]
    public async Task Handle_FiltersByStatusAndSearch()
    {
        var supplier = _harness.AddOrderableSupplier();
        var first = await _harness.CreateDraftAsync("Alpha laptops", supplier.Id);
        _ = await _harness.CreateDraftAsync("Beta monitors", supplier.Id);
        _ = await _harness.Send(new CancelRfqCommand(first.Id, null));

        var cancelled = await _harness.Send(new ListRfqsQuery(GridRequest.Default, Status: "cancelled"));
        var search = await _harness.Send(new ListRfqsQuery(GridRequest.Default, Search: "monitors"));
        var none = await _harness.Send(new ListRfqsQuery(GridRequest.Default, Search: "zzz"));

        Assert.Equal(first.Id, Assert.Single(cancelled.Page!.Items).Id);
        Assert.Equal("Beta monitors", Assert.Single(search.Page!.Items).Title);
        Assert.Empty(none.Page!.Items);
    }

    [Fact]
    public async Task Handle_PagesTheResult()
    {
        var supplier = _harness.AddOrderableSupplier();
        _ = await _harness.CreateDraftAsync("A", supplier.Id);
        _ = await _harness.CreateDraftAsync("B", supplier.Id);
        _ = await _harness.CreateDraftAsync("C", supplier.Id);

        var page = await _harness.Send(new ListRfqsQuery(new GridRequest(page: 2, perPage: 1)));

        Assert.Single(page.Page!.Items);
        Assert.Equal(3, page.Page.Total);
    }

    [Fact]
    public async Task Handle_ReturnsTheDistinctValuesOfAColumn()
    {
        var supplier = _harness.AddOrderableSupplier();
        _ = await _harness.CreateDraftAsync(supplier.Id);

        var result = await _harness.Send(new ListRfqsQuery(new GridRequest { ValuesColumn = "status" }));

        Assert.True(result.IsValues);
    }

    [Fact]
    public async Task Handle_RejectsAMissingRequest()
    {
        var handler = _harness.Handler<ListRfqsQuery, GridResult<RfqDto>>();

        await Assert.ThrowsAsync<ArgumentNullException>(() => handler.Handle(null!, CancellationToken.None));
    }
}
