// <copyright file="PurchaseOrderFinder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.GoodsReceiving.Lookups;

/// <summary>
/// Finds the purchase orders that can still receive goods by text or by scanned barcode (Laravel
/// "PurchaseOrderLookupService::matchesQuery" and "matchesBarcode").
/// </summary>
/// <param name="orders">The purchase orders.</param>
/// <param name="orderLines">The purchase order lines.</param>
/// <param name="suppliers">The suppliers.</param>
/// <param name="items">The stock items.</param>
/// <param name="catalogs">The supplier catalogue entries.</param>
/// <param name="executor">The query executor.</param>
public sealed class PurchaseOrderFinder(
    IRepository<PurchaseOrder> orders,
    IRepository<PurchaseOrderLine> orderLines,
    IRepository<Supplier> suppliers,
    IRepository<StockItem> items,
    IRepository<SupplierCatalog> catalogs,
    IQueryExecutor executor)
{
    /// <summary>The most orders a search returns.</summary>
    public const int Limit = 25;

    /// <summary>
    /// Finds the receivable orders, latest first.
    /// </summary>
    /// <param name="text">The text to look for in the order number, supplier or item SKU, or <see langword="null"/>.</param>
    /// <param name="barcode">The scanned barcode, or <see langword="null"/>.</param>
    /// <param name="supplierId">The supplier to keep, or <see langword="null"/>.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The orders.</returns>
    public Task<IReadOnlyList<PurchaseOrder>> FindAsync(string? text, string? barcode, Guid? supplierId, CancellationToken cancellationToken)
    {
        var receivable = PurchaseOrderStatus.Receivable;
        var source = orders.Query().Where(o => receivable.Contains(o.Status));
        if (supplierId is { } supplier)
        {
            source = source.Where(o => o.SupplierId == supplier);
        }

        if (!string.IsNullOrWhiteSpace(text))
        {
            var ids = TextMatches(text.Trim());
            source = source.Where(o => ids.Contains(o.Id));
        }

        if (!string.IsNullOrWhiteSpace(barcode))
        {
            var ids = BarcodeMatches(barcode.Trim());
            source = source.Where(o => ids.Contains(o.Id));
        }

        return executor.ToListAsync(source.OrderByDescending(o => o.Date).ThenBy(o => o.Id).Take(Limit), cancellationToken);
    }

    private IQueryable<Guid> OrdersWithItem(string term, bool exactOnly)
    {
        var like = term.ToLowerInvariant();
        var skus = items.Query()
            .Where(i => i.BarcodeEan13 == term || i.BarcodeCustom == term || (!exactOnly && i.Sku.ToLowerInvariant().Contains(like)))
            .Select(i => i.Sku);
        var catalogIds = catalogs.Query().Where(c => c.InternalSku != null && skus.Contains(c.InternalSku)).Select(c => c.Id);
        return orderLines.Query().Where(l => l.SupplierCatalogId != null && catalogIds.Contains(l.SupplierCatalogId.Value)).Select(l => l.PurchaseOrderId);
    }

    private IQueryable<Guid> TextMatches(string text)
    {
        var like = text.ToLowerInvariant();
        var bySupplier = suppliers.Query().Where(s => s.CompanyName.ToLowerInvariant().Contains(like) || s.SupplierCode.ToLowerInvariant().Contains(like)).Select(s => s.Id);
        var byNumber = orders.Query().Where(o => o.OrderNumber.ToLowerInvariant().Contains(like) || (o.PoNumber != null && o.PoNumber.ToLowerInvariant().Contains(like))).Select(o => o.Id);
        var bySupplierName = orders.Query().Where(o => bySupplier.Contains(o.SupplierId)).Select(o => o.Id);
        return byNumber.Union(bySupplierName).Union(OrdersWithItem(text, exactOnly: false));
    }

    private IQueryable<Guid> BarcodeMatches(string barcode)
    {
        var exact = orders.Query().Where(o => o.PoNumber == barcode || o.OrderNumber == barcode || o.SupplierConfirmationNumber == barcode).Select(o => o.Id);
        var containsPo = orders.Query().Where(o => !string.IsNullOrEmpty(o.PoNumber) && barcode.Contains(o.PoNumber)).Select(o => o.Id);
        var containsNumber = orders.Query().Where(o => o.OrderNumber != string.Empty && barcode.Contains(o.OrderNumber)).Select(o => o.Id);
        return exact.Union(containsPo).Union(containsNumber).Union(OrdersWithItem(barcode, exactOnly: true));
    }
}
