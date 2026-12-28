// <copyright file="PosStockReturner.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Application.Procurement.Fulfilment;
using FatturaFacile.Application.Purchases.GoodsReceipts;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.FiscalRetail;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.PointOfSale;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.PointOfSale;

/// <summary>
/// Puts returned goods back on the shelf. Goods the sale took without stock only settle their shortfall; the others go
/// back to the bins and lots the sale took them from.
/// </summary>
/// <param name="products">The catalog.</param>
/// <param name="resolver">The stock item of a product.</param>
/// <param name="places">The bins.</param>
/// <param name="movements">The stock movements.</param>
/// <param name="returns">The returns.</param>
/// <param name="serials">The serial numbers.</param>
/// <param name="shortfalls">The goods sold beyond the stock.</param>
/// <param name="poster">The stock ledger.</param>
/// <param name="currentUser">The user.</param>
/// <param name="unitOfWork">The unit of work.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of the one stock return of the till, injected.")]
public sealed class PosStockReturner(
    IRepository<CatalogProduct> products,
    ProductStockItemResolver resolver,
    ProcurementStockPlaces places,
    IRepository<StockMovement> movements,
    IRepository<RetailReturn> returns,
    IRepository<StockSerialNumber> serials,
    IRepository<PosStockShortfall> shortfalls,
    StockLedgerPoster poster,
    ICurrentUserService currentUser,
    IUnitOfWork unitOfWork)
{
    private const string Origin = "pos_return";
    private const string MovementType = "POS_RETURN_IN";

    /// <summary>Takes the returned goods back into stock. The return is already saved.</summary>
    /// <param name="order">The sale.</param>
    /// <param name="record">The return.</param>
    /// <param name="warehouseId">The warehouse of the till that sold.</param>
    /// <param name="sold">The sale lines.</param>
    /// <param name="returned">The lines given back.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task ReturnAsync(PosOrder order, RetailReturn record, Guid warehouseId, IReadOnlyList<PosOrderLine> sold, IReadOnlyList<RetailReturnLine> returned, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(record);
        ArgumentNullException.ThrowIfNull(sold);
        ArgumentNullException.ThrowIfNull(returned);
        return ReturnCoreAsync(order, record, warehouseId, sold, returned, cancellationToken);
    }

    private async Task ReturnCoreAsync(PosOrder order, RetailReturn record, Guid warehouseId, IReadOnlyList<PosOrderLine> sold, IReadOnlyList<RetailReturnLine> returned, CancellationToken cancellationToken)
    {
        var ids = returned.Select(l => l.ProductId).Distinct().ToArray();
        var tracked = await products.ListAsync(p => ids.Contains(p.Id) && p.TrackInventory, cancellationToken).ConfigureAwait(false);
        var earlier = (await returns.ListAsync(r => r.PosSaleId == order.Id && r.Id != record.Id, cancellationToken).ConfigureAwait(false))
            .Select(r => (Guid?)r.Id)
            .ToArray();
        foreach (var product in tracked)
        {
            await SerialsAsync(sold, returned, product.Id, cancellationToken).ConfigureAwait(false);
            var quantity = returned.Where(l => l.ProductId == product.Id).Sum(l => l.Quantity);
            quantity -= await SettleShortfallAsync(order.Id, product.Id, quantity, cancellationToken).ConfigureAwait(false);
            if (quantity <= 0m)
            {
                continue;
            }

            var item = await resolver.ResolveAsync(product, cancellationToken).ConfigureAwait(false);
            await PutBackAsync(item, order, record, warehouseId, quantity, earlier, cancellationToken).ConfigureAwait(false);
        }
    }

    private async Task SerialsAsync(IReadOnlyList<PosOrderLine> sold, IReadOnlyList<RetailReturnLine> returned, Guid productId, CancellationToken cancellationToken)
    {
        foreach (var line in sold.Where(s => s.ProductId == productId && s.LotOrSerialId is not null && returned.Any(r => r.PosSaleItemId == s.Id)))
        {
            var serial = await serials.GetByIdAsync(line.LotOrSerialId!.Value, cancellationToken).ConfigureAwait(false);
            if (serial is not null && string.Equals(serial.Status, StockSerialNumber.Delivered, StringComparison.Ordinal))
            {
                serial.SetStatus(StockSerialNumber.InStock);
                serial.SetCustomer(contactId: null);
            }
        }
    }

    private async Task<decimal> SettleShortfallAsync(Guid orderId, Guid productId, decimal quantity, CancellationToken cancellationToken)
    {
        var settled = 0m;
        var open = await shortfalls.ListAsync(s => s.PosOrderId == orderId && s.ProductId == productId && s.OpenQuantity > 0m, cancellationToken).ConfigureAwait(false);
        foreach (var row in open)
        {
            var taken = Math.Min(quantity - settled, row.OpenQuantity);
            if (taken > 0m && await shortfalls.GetByIdAsync(row.Id, cancellationToken).ConfigureAwait(false) is { } shortfall)
            {
                shortfall.OpenQuantity -= taken;
                settled += taken;
            }
        }

        return settled;
    }

    private async Task PutBackAsync(StockItem item, PosOrder order, RetailReturn record, Guid warehouseId, decimal quantity, Guid?[] earlier, CancellationToken cancellationToken)
    {
        var itemId = (Guid?)item.Id;
        var taken = await movements.ListAsync(m => m.OriginDocumentId == order.Id && m.StockItemId == itemId && m.Type == StockMovement.Out, cancellationToken).ConfigureAwait(false);
        var back = await movements.ListAsync(m => earlier.Contains(m.OriginDocumentId) && m.StockItemId == itemId && m.Type == StockMovement.In, cancellationToken).ConfigureAwait(false);
        var left = quantity;
        foreach (var slot in taken.GroupBy(m => (Bin: m.SourceLocationId, m.LotId)))
        {
            var open = slot.Sum(m => m.Quantity) - back.Where(m => m.DestinationLocationId == slot.Key.Bin && m.LotId == slot.Key.LotId).Sum(m => m.Quantity);
            var part = Math.Min(left, open);
            if (part > 0m && slot.Key.Bin is { } bin)
            {
                await PostAsync(item, bin, warehouseId, part, slot.Key.LotId, slot.First().UnitCost, record, cancellationToken).ConfigureAwait(false);
                left -= part;
            }
        }

        // Goods that left no movement behind, because their shortfall was settled later, go to the receiving bin.
        if (left > 0m && await places.WarehouseAsync(warehouseId, cancellationToken).ConfigureAwait(false) is { } warehouse)
        {
            var receiving = await places.ReceivingAsync(warehouse, cancellationToken).ConfigureAwait(false);
            await PostAsync(item, receiving.Id, warehouseId, left, lotId: null, unitCost: 0m, record, cancellationToken).ConfigureAwait(false);
        }
    }

    [SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "One posting.")]
    private async Task PostAsync(StockItem item, Guid binId, Guid warehouseId, decimal quantity, Guid? lotId, decimal unitCost, RetailReturn record, CancellationToken cancellationToken)
    {
        var bin = (await places.BinAsync(binId, cancellationToken).ConfigureAwait(false))!;
        var posting = new StockPosting(item, bin.Id, bin.Barcode, warehouseId, quantity, unitCost, lotId, Origin, record.Id, record.Number, MovementType);
        _ = await poster.PostAsync(posting, currentUser.UserId, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
    }
}
