// <copyright file="PurchaseOrderLoader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.Application.Procurement.Suppliers;
using FatturaFacile.Domain.Buying.Requisitions;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Procurement.PurchaseOrders;

/// <summary>
/// Loads the supplier, the lines and the converted requisition lines of purchase orders and presents them as order
/// resources: one batch of queries per page of orders instead of one per order.
/// </summary>
/// <param name="suppliers">The suppliers.</param>
/// <param name="categories">The supplier categories.</param>
/// <param name="lines">The lines of the purchase orders.</param>
/// <param name="links">The links between requisition lines and the documents they were converted into.</param>
/// <param name="requisitions">The purchase requisitions.</param>
/// <param name="receipts">The goods receipts of the procurement module.</param>
public sealed class PurchaseOrderLoader(
    IRepository<Supplier> suppliers,
    IRepository<SupplierCategory> categories,
    IRepository<PurchaseOrderLine> lines,
    IRepository<RequisitionDocumentLink> links,
    IRepository<PurchaseRequisition> requisitions,
    IRepository<PurchaseReceipt> receipts)
{
    /// <summary>
    /// Presents one order with its supplier, its lines and its converted requisition lines.
    /// </summary>
    /// <param name="order">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The resource.</returns>
    public Task<PurchaseOrderDto> PresentAsync(PurchaseOrder order, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        return PresentCoreAsync(order, cancellationToken);
    }

    /// <summary>
    /// Presents the orders of a grid page (without the converted requisition lines).
    /// </summary>
    /// <param name="page">The grid result of orders.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The same page of resources, or the column values untouched.</returns>
    public Task<GridResult<PurchaseOrderDto>> PresentPageAsync(GridResult<PurchaseOrder> page, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(page);
        return PresentPageCoreAsync(page, cancellationToken);
    }

    /// <summary>
    /// Presents several orders (without the converted requisition lines).
    /// </summary>
    /// <param name="orders">The orders.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The resources in the order of the input.</returns>
    public Task<IReadOnlyList<PurchaseOrderDto>> PresentManyAsync(IReadOnlyList<PurchaseOrder> orders, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(orders);
        return PresentManyCoreAsync(orders, cancellationToken);
    }

    private static PurchaseOrderDto Empty(PurchaseOrder order) => PurchaseOrderPresenter.Map(order, supplier: null, [], []);

    private async Task<PurchaseOrderDto> PresentCoreAsync(PurchaseOrder order, CancellationToken cancellationToken)
    {
        var batch = await LoadAsync([order], withLinks: true, cancellationToken).ConfigureAwait(false);
        return batch.Map(order);
    }

    private async Task<GridResult<PurchaseOrderDto>> PresentPageCoreAsync(GridResult<PurchaseOrder> page, CancellationToken cancellationToken)
    {
        if (page.Page is not { } found)
        {
            return page.Map(Empty);
        }

        var batch = await LoadAsync(found.Items, withLinks: false, cancellationToken).ConfigureAwait(false);
        return page.Map(batch.Map);
    }

    private async Task<IReadOnlyList<PurchaseOrderDto>> PresentManyCoreAsync(IReadOnlyList<PurchaseOrder> orders, CancellationToken cancellationToken)
    {
        var batch = await LoadAsync(orders, withLinks: false, cancellationToken).ConfigureAwait(false);
        return [.. orders.Select(batch.Map)];
    }

    private async Task<PurchaseOrderBatch> LoadAsync(IReadOnlyList<PurchaseOrder> orders, bool withLinks, CancellationToken cancellationToken)
    {
        var orderIds = orders.Select(o => o.Id).ToList();
        var supplierIds = orders.Select(o => o.SupplierId).Distinct().ToList();
        var foundSuppliers = await suppliers.ListAsync(s => supplierIds.Contains(s.Id), cancellationToken).ConfigureAwait(false);
        var categoryIds = foundSuppliers.Select(s => s.SupplierCategoryId).OfType<Guid>().Distinct().ToList();
        var foundCategories = categoryIds.Count == 0
            ? []
            : await categories.ListAsync(c => categoryIds.Contains(c.Id), cancellationToken).ConfigureAwait(false);
        var categoryById = foundCategories.ToDictionary(c => c.Id);
        var supplierById = foundSuppliers.ToDictionary(
            s => s.Id,
            s => SupplierPresenter.Map(s, s.SupplierCategoryId is { } id ? categoryById.GetValueOrDefault(id) : null));
        var lineRows = await lines.ListAsync(l => orderIds.Contains(l.PurchaseOrderId), cancellationToken).ConfigureAwait(false);
        var linesByOrder = lineRows
            .OrderBy(l => l.LineNumber)
            .ThenBy(l => l.Id)
            .GroupBy(l => l.PurchaseOrderId)
            .ToDictionary(g => g.Key, g => (IReadOnlyList<PurchaseOrderLineDto>)[.. g.Select(PurchaseOrderPresenter.MapLine)]);
        var linksByOrder = withLinks
            ? await LoadLinksAsync(orderIds, cancellationToken).ConfigureAwait(false)
            : [];
        var receiptsByOrder = (await receipts.ListAsync(r => orderIds.Contains(r.PurchaseOrderId), cancellationToken).ConfigureAwait(false))
            .OrderBy(r => r.ReceivedDate)
            .ThenBy(r => r.Id)
            .GroupBy(r => r.PurchaseOrderId)
            .ToDictionary(g => g.Key, g => (IReadOnlyList<PurchaseReceiptDto>)[.. g.Select(r => FulfilmentPresenter.MapReceipt(r, lines: null))]);
        return new PurchaseOrderBatch(supplierById, linesByOrder, linksByOrder, receiptsByOrder);
    }

    private async Task<Dictionary<Guid, IReadOnlyList<PurchaseOrderSourceLinkDto>>> LoadLinksAsync(List<Guid> orderIds, CancellationToken cancellationToken)
    {
        var found = await links.ListAsync(l => orderIds.Contains(l.TargetDocumentId), cancellationToken).ConfigureAwait(false);
        var requisitionIds = found.Select(l => l.PurchaseRequisitionId).Distinct().ToList();
        var numbers = requisitionIds.Count == 0
            ? []
            : (await requisitions.ListAsync(r => requisitionIds.Contains(r.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(r => r.Id, r => r.RequisitionNumber);
        return found
            .OrderBy(l => l.CreatedAt)
            .ThenBy(l => l.Id)
            .GroupBy(l => l.TargetDocumentId)
            .ToDictionary(
                g => g.Key,
                g => (IReadOnlyList<PurchaseOrderSourceLinkDto>)[.. g.Select(l => PurchaseOrderPresenter.MapLink(l, numbers.GetValueOrDefault(l.PurchaseRequisitionId)))]);
    }
}
