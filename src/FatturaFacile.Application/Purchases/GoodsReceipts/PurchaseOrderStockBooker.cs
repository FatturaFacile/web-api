// <copyright file="PurchaseOrderStockBooker.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Exceptions;
using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Purchases;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Purchases.GoodsReceipts;

/// <summary>
/// Books the goods received against a purchase order into stock (Laravel "StockService::recordForLines"): every line of a
/// product whose inventory is tracked enters the receiving bin of the default warehouse at the order unit price. A product
/// without a stock item gets one, as the Laravel "ProductStockItemResolver" does; without any warehouse nothing is booked.
/// </summary>
/// <param name="products">The catalogue products.</param>
/// <param name="resolver">The stock item of a product.</param>
/// <param name="poster">The stock ledger.</param>
/// <param name="places">The warehouse places.</param>
/// <param name="records">The stock records.</param>
/// <param name="currentUser">The user.</param>
/// <param name="unitOfWork">The unit of work.</param>
public sealed class PurchaseOrderStockBooker(
    IRepository<CatalogProduct> products,
    ProductStockItemResolver resolver,
    StockLedgerPoster poster,
    ProcurementStockPlaces places,
    ProcurementStockRecords records,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork)
{
    private const string Origin = "goods_receipt";

    /// <summary>Refuses the receipt of an inactive variant.</summary>
    /// <param name="productIds">The products of the lines.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task AssertReceivableAsync(IReadOnlyCollection<Guid> productIds, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(productIds);
        return AssertReceivableCoreAsync(productIds, cancellationToken);
    }

    /// <summary>Books the received lines. The receipt must be in the unit of work.</summary>
    /// <param name="receipt">The goods receipt.</param>
    /// <param name="lines">The order lines with the quantity received now.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task ReceiveAsync(GoodsReceipt receipt, IReadOnlyList<(PurchaseOrderItem Line, decimal Quantity)> lines, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(receipt);
        ArgumentNullException.ThrowIfNull(lines);
        return ReceiveCoreAsync(receipt, lines, cancellationToken);
    }

    private async Task AssertReceivableCoreAsync(IReadOnlyCollection<Guid> productIds, CancellationToken cancellationToken)
    {
        var ids = productIds.ToList();
        var inactive = await products.ListAsync(p => ids.Contains(p.Id) && p.IsVariant && !p.IsActive, cancellationToken).ConfigureAwait(false);
        if (inactive.Count > 0)
        {
            throw RequestValidationException.ForField("lines", $"The variant {inactive[0].Sku} is not active.");
        }
    }

    private async Task ReceiveCoreAsync(GoodsReceipt receipt, IReadOnlyList<(PurchaseOrderItem Line, decimal Quantity)> lines, CancellationToken cancellationToken)
    {
        var ids = lines.Select(l => l.Line.ProductId).OfType<Guid>().Distinct().ToList();
        var tracked = (await products.ListAsync(p => ids.Contains(p.Id) && p.TrackInventory, cancellationToken).ConfigureAwait(false))
            .ToDictionary(p => p.Id);
        if (tracked.Count == 0
            || await places.WarehouseAsync(warehouseId: null, cancellationToken).ConfigureAwait(false) is not { } warehouse)
        {
            return;
        }

        var bin = await places.ReceivingAsync(warehouse, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);

        // Lines of one product share the stock item instance, so the moving average cost accumulates over the lines.
        var items = new Dictionary<Guid, StockItem>();
        foreach (var (line, quantity) in lines)
        {
            if (line.ProductId is not { } productId || !tracked.TryGetValue(productId, out var product))
            {
                continue;
            }

            if (!items.TryGetValue(productId, out var item))
            {
                item = await resolver.ResolveAsync(product, cancellationToken).ConfigureAwait(false);
                items[productId] = item;
            }

            await records.BlendAverageCostAsync(item, quantity, line.UnitPrice, cancellationToken).ConfigureAwait(false);
            var posting = new StockPosting(item, bin.Id, bin.Barcode, warehouse.Id, quantity, line.UnitPrice, LotId: null, Origin, receipt.Id, Notes: null, StockMovement.GoodsReceiptIn);
            _ = await poster.PostAsync(posting, currentUser.UserId, cancellationToken).ConfigureAwait(false);
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }
    }
}
