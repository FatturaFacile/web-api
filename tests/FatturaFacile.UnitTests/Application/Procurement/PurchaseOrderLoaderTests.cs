// <copyright file="PurchaseOrderLoaderTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Procurement.PurchaseOrders;
using FatturaFacile.Domain.Buying.Requisitions;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.UnitTests.TestDoubles;

namespace FatturaFacile.UnitTests.Application.Procurement;

public sealed class PurchaseOrderLoaderTests : IDisposable
{
    private readonly ProcurementHarness _harness = new();

    public void Dispose() => _harness.Dispose();

    [Fact]
    public async Task Present_LoadsTheSupplierWithItsCategoryTheLinesAndTheRequisitionLinks()
    {
        var category = _harness.AddCategory();
        var supplier = _harness.AddOrderableSupplier(configure: s => s.SetCategory(category.Id));
        var order = _harness.AddOrder(supplier.Id, "PO-1", "2026-12-01");
        _ = _harness.AddOrderLine(order, 2m, 5m);
        _ = _harness.AddOrderLine(order, 3m, 5m);
        var requisition = new PurchaseRequisition("REQ-1", Guid.NewGuid());
        requisition.AssignTenant(_harness.Tenant);
        _harness.Repository<PurchaseRequisition>().Items.Add(requisition);
        AddLink(order, requisition.Id, 5m);
        AddLink(order, Guid.NewGuid(), 1m);

        var dto = await Loader().PresentAsync(order, CancellationToken.None);

        Assert.Equal(("PO-1", supplier.Id, "RAW"), (dto.PoNumber, dto.Supplier!.Id, dto.Supplier.Category!.Code));
        Assert.Equal([1, 2], dto.Lines.Select(l => l.LineNumber));
        Assert.Equal(2, dto.SourceRequisitionLinks.Count);
        var known = Assert.Single(dto.SourceRequisitionLinks, l => l.PurchaseRequisitionId == requisition.Id);
        Assert.Equal(("REQ-1", "5.0000"), (known.RequisitionNumber, known.ConvertedQuantity));
        Assert.Single(dto.SourceRequisitionLinks, l => l.RequisitionNumber is null);
    }

    [Fact]
    public async Task Present_AnOrderWithoutCategoryLinesOrLinksHasNone()
    {
        var supplier = _harness.AddOrderableSupplier();
        var order = _harness.AddOrder(supplier.Id, "PO-1", "2026-12-01");

        var dto = await Loader().PresentAsync(order, CancellationToken.None);

        Assert.Null(dto.Supplier!.Category);
        Assert.Empty(dto.Lines);
        Assert.Empty(dto.SourceRequisitionLinks);
    }

    [Fact]
    public async Task PresentPage_MapsTheItemsAndKeepsThePagingWithoutLoadingTheLinks()
    {
        var supplier = _harness.AddOrderableSupplier();
        var first = _harness.AddOrder(supplier.Id, "PO-1", "2026-12-01");
        var second = _harness.AddOrder(supplier.Id, "PO-2", "2026-12-02");
        _ = _harness.AddOrderLine(first);
        AddLink(first, Guid.NewGuid(), 1m);
        var page = GridResult.FromPage(new GridPagedResult<PurchaseOrder>([first, second], 7, 2, 2));

        var result = await Loader().PresentPageAsync(page, CancellationToken.None);

        Assert.Equal([first.Id, second.Id], result.Page!.Items.Select(i => i.Id));
        Assert.Equal((7, 2), (result.Page.Total, result.Page.CurrentPage));
        Assert.Single(result.Page.Items[0].Lines);
        Assert.All(result.Page.Items, i => Assert.Empty(i.SourceRequisitionLinks));
    }

    [Fact]
    public async Task PresentPage_PassesAValuesResultThrough()
    {
        var values = new GridValuesResult("status", [new GridValue("draft", 2)], Truncated: false);

        var result = await Loader().PresentPageAsync(GridResult.FromValues<PurchaseOrder>(values), CancellationToken.None);

        Assert.True(result.IsValues);
        Assert.Null(result.Page);
        Assert.Equal("status", result.Values!.Column);
    }

    [Fact]
    public async Task PresentMany_KeepsTheOrderOfTheInputAndLeavesAMissingSupplierEmpty()
    {
        var supplier = _harness.AddOrderableSupplier();
        var known = _harness.AddOrder(supplier.Id, "PO-1", "2026-12-01");
        var orphan = _harness.AddOrder(Guid.NewGuid(), "PO-2", "2026-12-02");

        var result = await Loader().PresentManyAsync([orphan, known], CancellationToken.None);

        Assert.Equal([orphan.Id, known.Id], result.Select(d => d.Id));
        Assert.Null(result[0].Supplier);
        Assert.NotNull(result[1].Supplier);
    }

    [Fact]
    public async Task Present_RejectsNullArguments()
    {
        await Assert.ThrowsAsync<ArgumentNullException>(() => Loader().PresentAsync(order: null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Loader().PresentPageAsync(page: null!, CancellationToken.None));
        await Assert.ThrowsAsync<ArgumentNullException>(() => Loader().PresentManyAsync(orders: null!, CancellationToken.None));
    }

    private PurchaseOrderLoader Loader() => _harness.Service<PurchaseOrderLoader>();

    private void AddLink(PurchaseOrder order, Guid requisitionId, decimal quantity)
    {
        var link = new RequisitionDocumentLink(requisitionId, Guid.NewGuid(), "purchase_order", order.Id, order.OrderNumber, quantity);
        link.AssignTenant(_harness.Tenant);
        _harness.Repository<RequisitionDocumentLink>().Items.Add(link);
    }
}
