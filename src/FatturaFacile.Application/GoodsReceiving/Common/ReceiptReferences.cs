// <copyright file="ReceiptReferences.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.GoodsReceiving.Common;

/// <summary>
/// Reads the records a goods receipt refers to (purchase orders and their lines, suppliers, warehouses, storage bins and stock
/// items), in bulk by identifier.
/// </summary>
/// <param name="orders">The purchase orders.</param>
/// <param name="orderLines">The purchase order lines.</param>
/// <param name="suppliers">The suppliers.</param>
/// <param name="warehouses">The warehouses.</param>
/// <param name="bins">The storage bins.</param>
/// <param name="items">The stock items.</param>
public sealed class ReceiptReferences(
    IRepository<PurchaseOrder> orders,
    IRepository<PurchaseOrderLine> orderLines,
    IRepository<Supplier> suppliers,
    IRepository<Warehouse> warehouses,
    IRepository<WarehouseBin> bins,
    IRepository<StockItem> items)
{
    /// <summary>
    /// Finds a purchase order.
    /// </summary>
    /// <param name="id">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The order, or <see langword="null"/>.</returns>
    public Task<PurchaseOrder?> OrderAsync(Guid id, CancellationToken cancellationToken) => orders.GetByIdAsync(id, cancellationToken);

    /// <summary>
    /// Finds a purchase order line.
    /// </summary>
    /// <param name="id">The order line.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The line, or <see langword="null"/>.</returns>
    public Task<PurchaseOrderLine?> OrderLineAsync(Guid id, CancellationToken cancellationToken) => orderLines.GetByIdAsync(id, cancellationToken);

    /// <summary>
    /// Finds a stock item.
    /// </summary>
    /// <param name="id">The item.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The item, or <see langword="null"/>.</returns>
    public Task<StockItem?> ItemAsync(Guid id, CancellationToken cancellationToken) => items.GetByIdAsync(id, cancellationToken);

    /// <summary>
    /// Finds a storage bin.
    /// </summary>
    /// <param name="id">The bin.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The bin, or <see langword="null"/>.</returns>
    public Task<WarehouseBin?> BinAsync(Guid id, CancellationToken cancellationToken) => bins.GetByIdAsync(id, cancellationToken);

    /// <summary>
    /// Finds a warehouse.
    /// </summary>
    /// <param name="id">The warehouse.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The warehouse, or <see langword="null"/>.</returns>
    public Task<Warehouse?> WarehouseAsync(Guid id, CancellationToken cancellationToken) => warehouses.GetByIdAsync(id, cancellationToken);

    /// <summary>
    /// Lists the lines of a purchase order.
    /// </summary>
    /// <param name="orderId">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines.</returns>
    public Task<IReadOnlyList<PurchaseOrderLine>> LinesOfOrderAsync(Guid orderId, CancellationToken cancellationToken) =>
        orderLines.ListAsync(l => l.PurchaseOrderId == orderId, cancellationToken);

    /// <summary>
    /// Lists the open lines of purchase orders that still expect goods.
    /// </summary>
    /// <param name="orderIds">The orders.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lines that are not closed and need a receipt.</returns>
    public Task<IReadOnlyList<PurchaseOrderLine>> OpenLinesAsync(IReadOnlyCollection<Guid> orderIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(orderIds);
        return orderLines.ListAsync(l => orderIds.Contains(l.PurchaseOrderId) && !l.IsClosed && l.ReceiptRequired, cancellationToken);
    }

    /// <summary>
    /// Reads purchase orders by identifier.
    /// </summary>
    /// <param name="ids">The orders.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The orders by identifier.</returns>
    public Task<IReadOnlyDictionary<Guid, PurchaseOrder>> OrdersByIdAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(ids);
        return OrdersByIdAsyncCore(ids, cancellationToken);
    }

    /// <summary>
    /// Reads suppliers by identifier.
    /// </summary>
    /// <param name="ids">The suppliers.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The suppliers by identifier.</returns>
    public Task<IReadOnlyDictionary<Guid, Supplier>> SuppliersByIdAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(ids);
        return SuppliersByIdAsyncCore(ids, cancellationToken);
    }

    /// <summary>
    /// Reads warehouses by identifier.
    /// </summary>
    /// <param name="ids">The warehouses.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The warehouses by identifier.</returns>
    public Task<IReadOnlyDictionary<Guid, Warehouse>> WarehousesByIdAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(ids);
        return WarehousesByIdAsyncCore(ids, cancellationToken);
    }

    /// <summary>
    /// Reads stock items by identifier.
    /// </summary>
    /// <param name="ids">The items.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The items by identifier.</returns>
    public Task<IReadOnlyDictionary<Guid, StockItem>> ItemsByIdAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(ids);
        return ItemsByIdAsyncCore(ids, cancellationToken);
    }

    /// <summary>
    /// Reads the codes of storage bins by identifier.
    /// </summary>
    /// <param name="ids">The bins.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The bin codes by identifier.</returns>
    public Task<IReadOnlyDictionary<Guid, string>> BinCodesAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(ids);
        return BinCodesAsyncCore(ids, cancellationToken);
    }

    /// <summary>
    /// Reads the descriptions of purchase order lines by identifier.
    /// </summary>
    /// <param name="ids">The order lines.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The descriptions by identifier.</returns>
    public Task<IReadOnlyDictionary<Guid, string>> LineDescriptionsAsync(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(ids);
        return LineDescriptionsAsyncCore(ids, cancellationToken);
    }

    private async Task<IReadOnlyDictionary<Guid, string>> LineDescriptionsAsyncCore(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken)
        => (await orderLines.ListAsync(l => ids.Contains(l.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(l => l.Id, l => l.Description);

    private async Task<IReadOnlyDictionary<Guid, PurchaseOrder>> OrdersByIdAsyncCore(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken)
        => (await orders.ListAsync(o => ids.Contains(o.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(o => o.Id);

    private async Task<IReadOnlyDictionary<Guid, Supplier>> SuppliersByIdAsyncCore(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken)
        => (await suppliers.ListAsync(s => ids.Contains(s.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(s => s.Id);

    private async Task<IReadOnlyDictionary<Guid, Warehouse>> WarehousesByIdAsyncCore(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken)
    {
        var rows = ids.Count == 0 ? [] : await warehouses.ListAsync(w => ids.Contains(w.Id), cancellationToken).ConfigureAwait(false);
        return rows.ToDictionary(w => w.Id);
    }

    private async Task<IReadOnlyDictionary<Guid, StockItem>> ItemsByIdAsyncCore(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken)
    {
        var rows = ids.Count == 0 ? [] : await items.ListAsync(i => ids.Contains(i.Id), cancellationToken).ConfigureAwait(false);
        return rows.ToDictionary(i => i.Id);
    }

    private async Task<IReadOnlyDictionary<Guid, string>> BinCodesAsyncCore(IReadOnlyCollection<Guid> ids, CancellationToken cancellationToken)
    {
        var rows = ids.Count == 0 ? [] : await bins.ListAsync(b => ids.Contains(b.Id), cancellationToken).ConfigureAwait(false);
        return rows.ToDictionary(b => b.Id, b => b.Code);
    }
}
