// <copyright file="ListProcurementOrdersQueryHandlerTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class ListProcurementOrdersQueryHandlerTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Handle_ListsTheNewestOrdersFirstWithTheirSupplierAndLines()
    {
        var supplier = _harness.AddSupplier();
        var oldest = Seed(supplier, "A", "2026-12-03", "2026-12-20", 30m, 1);
        _ = Seed(supplier, "B", "2026-12-01", "2026-12-30", 10m, 2);
        _ = _harness.AddOrderLine(oldest);

        var result = await _harness.Send(new ListProcurementOrdersQuery(GridRequest.Default));

        Assert.Equal(["B", "A"], result.Page!.Items.Select(o => o.PoNumber));
        Assert.All(result.Page.Items, o => Assert.Equal(supplier.Id, o.Supplier!.Id));
        Assert.Single(result.Page.Items[1].Lines);
    }

    [Theory]
    [InlineData(null, "C,B,A")]
    [InlineData(" ", "C,B,A")]
    [InlineData("bogus", "C,B,A")]
    [InlineData("created_at", "A,B,C")]
    [InlineData("-created_at", "C,B,A")]
    [InlineData("po_number", "A,B,C")]
    [InlineData("-po_number", "C,B,A")]
    [InlineData("total_amount", "B,C,A")]
    [InlineData("-total_amount", "A,C,B")]
    [InlineData("date", "B,C,A")]
    [InlineData("-date", "A,C,B")]
    [InlineData("expected_delivery_date", "C,A,B")]
    [InlineData("-expected_delivery_date", "B,A,C")]
    public async Task Handle_SortsByTheLegacySortColumn(string? sort, string expected)
    {
        var supplier = _harness.AddSupplier();
        _ = Seed(supplier, "A", "2026-12-03", "2026-12-20", 30m, 1);
        _ = Seed(supplier, "B", "2026-12-01", "2026-12-30", 10m, 2);
        _ = Seed(supplier, "C", "2026-12-02", "2026-12-10", 20m, 3);

        var result = await _harness.Send(new ListProcurementOrdersQuery(GridRequest.Default, Sort: sort));

        Assert.Equal(expected, string.Join(',', result.Page!.Items.Select(o => o.PoNumber)));
    }

    [Fact]
    public async Task Handle_FiltersByStatus()
    {
        var supplier = _harness.AddSupplier();
        _ = Seed(supplier, "A", "2026-12-01", "2026-12-20", 1m, 1);
        var sent = Seed(supplier, "B", "2026-12-01", "2026-12-20", 1m, 2);
        ProcurementHarness.ForceStatus(sent, PurchaseOrderStatus.Sent);

        var byStatus = await _harness.Send(new ListProcurementOrdersQuery(GridRequest.Default, Status: " sent "));
        var blank = await _harness.Send(new ListProcurementOrdersQuery(GridRequest.Default, Status: " "));

        Assert.Equal(["B"], byStatus.Page!.Items.Select(o => o.PoNumber));
        Assert.Equal(2, blank.Page!.Items.Count);
    }

    [Fact]
    public async Task Handle_FiltersBySupplier()
    {
        var one = _harness.AddSupplier("S-1", "One");
        var two = _harness.AddSupplier("S-2", "Two");
        _ = Seed(one, "A", "2026-12-01", "2026-12-20", 1m, 1);
        _ = Seed(two, "B", "2026-12-01", "2026-12-20", 1m, 2);

        var bySupplier = await _harness.Send(new ListProcurementOrdersQuery(GridRequest.Default, SupplierId: " " + two.Id + " "));
        var invalid = await _harness.Send(new ListProcurementOrdersQuery(GridRequest.Default, SupplierId: "nope"));
        var blank = await _harness.Send(new ListProcurementOrdersQuery(GridRequest.Default, SupplierId: " "));

        Assert.Equal(["B"], bySupplier.Page!.Items.Select(o => o.PoNumber));
        Assert.Empty(invalid.Page!.Items);
        Assert.Equal(2, blank.Page!.Items.Count);
    }

    [Fact]
    public async Task Handle_SearchesThePoNumberTheOrderNumberAndTheNotes()
    {
        var supplier = _harness.AddSupplier();
        var first = Seed(supplier, "N-1", "2026-12-01", "2026-12-20", 1m, 1);
        ProcurementHarness.SetProperty(first, nameof(PurchaseOrder.PoNumber), "PO-X1");
        var second = Seed(supplier, "ORD-77", "2026-12-01", "2026-12-20", 1m, 2);
        ProcurementHarness.SetProperty(second, nameof(PurchaseOrder.PoNumber), "PO-X2");
        second.SetNotes("Urgent delivery");
        var third = Seed(supplier, "Z", "2026-12-01", "2026-12-20", 1m, 3);
        ProcurementHarness.SetProperty(third, nameof(PurchaseOrder.PoNumber), null);

        var byPo = await Search(" po-x1 ");
        var byNumber = await Search("ord-77");
        var byNotes = await Search("urgent");
        var byNumberOnly = await Search("z");
        var none = await Search("nothing-like-this");
        var blank = await Search(" ");

        Assert.Equal("PO-X1", Assert.Single(byPo).PoNumber);
        Assert.Equal("PO-X2", Assert.Single(byNumber).PoNumber);
        Assert.Equal("PO-X2", Assert.Single(byNotes).PoNumber);
        Assert.Equal("Z", Assert.Single(byNumberOnly).PoNumber);
        Assert.Empty(none);
        Assert.Equal(3, blank.Count);
    }

    [Fact]
    public async Task Handle_PagesTheResult()
    {
        var supplier = _harness.AddSupplier();
        _ = Seed(supplier, "A", "2026-12-01", "2026-12-20", 1m, 1);
        _ = Seed(supplier, "B", "2026-12-01", "2026-12-20", 1m, 2);
        _ = Seed(supplier, "C", "2026-12-01", "2026-12-20", 1m, 3);

        var result = await _harness.Send(new ListProcurementOrdersQuery(new GridRequest(page: 2, perPage: 2)));

        Assert.Equal((3, 2, 1), (result.Page!.Total, result.Page.LastPage, result.Page.Items.Count));
    }

    [Fact]
    public async Task Handle_AValuesRequestReturnsTheDistinctValuesOfTheColumn()
    {
        var supplier = _harness.AddSupplier();
        _ = Seed(supplier, "A", "2026-12-01", "2026-12-20", 1m, 1);
        _ = Seed(supplier, "B", "2026-12-01", "2026-12-20", 1m, 2);

        var result = await _harness.Send(new ListProcurementOrdersQuery(new GridRequest { ValuesColumn = "status" }));

        Assert.True(result.IsValues);
        var value = Assert.Single(result.Values!.Values);
        Assert.Equal(("draft", 2), (value.Value, value.Count));
    }

    private async Task<IReadOnlyList<PurchaseOrderDto>> Search(string term)
    {
        var result = await _harness.Send(new ListProcurementOrdersQuery(GridRequest.Default, Search: term));
        return result.Page!.Items;
    }

    private PurchaseOrder Seed(Supplier supplier, string number, string date, string due, decimal total, int createdDay)
    {
        var order = _harness.AddOrder(supplier.Id, number, date, due);
        order.MirrorPoNumber();
        order.SetTotals(total, 0m, total);
        order.StampCreated(new DateTime(2026, 11, createdDay, 0, 0, 0, DateTimeKind.Utc), by: null);
        return order;
    }
}
