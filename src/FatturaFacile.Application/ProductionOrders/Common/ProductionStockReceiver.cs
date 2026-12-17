// <copyright file="ProductionStockReceiver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Diagnostics.CodeAnalysis;
using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Manufacturing;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.ProductionOrders.Common;

/// <summary>Books the output of production orders into stock, with lots, serial numbers and genealogy.</summary>
/// <param name="lots">The lots.</param>
/// <param name="serials">The serial numbers.</param>
/// <param name="links">The lot genealogy.</param>
/// <param name="binResolver">The default bins.</param>
/// <param name="poster">Posts stock movements.</param>
/// <param name="guard">Refuses frozen bins and closed periods.</param>
/// <param name="currentUser">The user.</param>
/// <param name="clock">The clock.</param>
/// <param name="unitOfWork">The unit of work.</param>
[SuppressMessage("Major Code Smell", "S107:Methods should not have too many parameters", Justification = "The collaborators of one unit of work, injected.")]
public sealed class ProductionStockReceiver(
    IRepository<StockLot> lots,
    IRepository<StockSerialNumber> serials,
    IRepository<StockLotLink> links,
    WarehouseBinResolver binResolver,
    StockLedgerPoster poster,
    StockMovementGuard guard,
    ICurrentUserService currentUser,
    IDateTimeProvider clock,
    IUnitOfWork unitOfWork)
{
    /// <summary>Receives the output into the default bin of the warehouse.</summary>
    /// <param name="order">The order.</param>
    /// <param name="item">The stock item.</param>
    /// <param name="warehouse">The warehouse.</param>
    /// <param name="output">The quantity, lot, serial numbers and unit cost.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The movements, the lot and the serial numbers created.</returns>
    public Task<ProductionOutputResult> ReceiveAsync(ManufacturingProductionOrder order, StockItem item, Warehouse warehouse, ProductionOutput output, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(order);
        ArgumentNullException.ThrowIfNull(item);
        ArgumentNullException.ThrowIfNull(warehouse);
        ArgumentNullException.ThrowIfNull(output);
        return ReceiveCoreAsync(order, item, warehouse, output, cancellationToken);
    }

    /// <summary>Records that the output lot was made from the component lots.</summary>
    /// <param name="outputLotId">The output lot.</param>
    /// <param name="consumed">The component lots and quantities.</param>
    /// <param name="orderId">The order.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task.</returns>
    public Task LinkAsync(Guid outputLotId, IReadOnlyDictionary<Guid, decimal> consumed, Guid orderId, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(consumed);
        return LinkCoreAsync(outputLotId, consumed, orderId, cancellationToken);
    }

    private static void Check(StockItem item, ProductionOutput output)
    {
        if (string.Equals(item.TrackingType, StockItem.TrackingSerial, StringComparison.Ordinal) && output.SerialNumbers.Count != output.Quantity)
        {
            throw ProductionOrderErrors.SerialsRequired(item.Sku);
        }

        if (string.Equals(item.TrackingType, StockItem.TrackingLot, StringComparison.Ordinal) && string.IsNullOrEmpty(output.LotNumber))
        {
            throw ProductionOrderErrors.LotRequired(item.Sku);
        }

        if (output.SerialNumbers.Count > 0 && output.SerialNumbers.Count != output.Quantity)
        {
            throw ProductionOrderErrors.SerialsRequired(item.Sku);
        }
    }

    private async Task<StockLot> LotAsync(StockItem item, ProductionOutput output, CancellationToken cancellationToken)
    {
        var itemId = item.Id;
        var number = output.LotNumber!;
        var found = await lots.ListAsync(l => l.StockItemId == itemId && l.LotNumber == number, cancellationToken).ConfigureAwait(false);
        if (found.Count > 0)
        {
            return found[0];
        }

        var lot = new StockLot(item.Id, number);
        lot.AssignCompany(item.CompanyId);
        lot.SetOrigin(item.ProductId, supplierId: null, StockLot.LevelPackaged, serialOrSscc: null);
        DateOnly? expiry = item.ShelfLifeDays is > 0 and var days ? output.Date.AddDays(days) : null;
        lot.SetDates(supplierLotNumber: null, output.Date, expiry, bestBeforeDate: null, clock.UtcNow);
        lot.Classify(isQuarantined: false, complianceStatus: null);
        await lots.AddAsync(lot, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        return lot;
    }

    private async Task<Guid> SerialAsync(StockItem item, string number, WarehouseBin bin, Warehouse warehouse, Guid? lotId, CancellationToken cancellationToken)
    {
        var itemId = item.Id;
        if (await serials.AnyAsync(s => s.StockItemId == itemId && s.SerialNumber == number, cancellationToken).ConfigureAwait(false))
        {
            throw ProductionOrderErrors.SerialExists(number);
        }

        var serial = new StockSerialNumber(item.Id, number);
        serial.Place(StockSerialNumber.InStock, bin.Id, lotId);
        serial.LocateIn(warehouse.Id);
        await serials.AddAsync(serial, cancellationToken).ConfigureAwait(false);
        return serial.Id;
    }

    private async Task<ProductionOutputResult> ReceiveCoreAsync(ManufacturingProductionOrder order, StockItem item, Warehouse warehouse, ProductionOutput output, CancellationToken cancellationToken)
    {
        Check(item, output);
        var bin = await binResolver.DefaultAsync(warehouse, cancellationToken).ConfigureAwait(false);
        _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        await guard.EnsureAsync([bin], cancellationToken).ConfigureAwait(false);
        var lot = string.IsNullOrEmpty(output.LotNumber) ? null : await LotAsync(item, output, cancellationToken).ConfigureAwait(false);
        var serialIds = new List<Guid>();
        foreach (var number in output.SerialNumbers)
        {
            serialIds.Add(await SerialAsync(item, number, bin, warehouse, lot?.Id, cancellationToken).ConfigureAwait(false));
        }

        // One movement for untracked or lot-tracked output, one per unit for serialized output.
        var parts = output.SerialNumbers.Count > 0 ? Enumerable.Repeat(1m, output.SerialNumbers.Count) : [output.Quantity];
        var movements = new List<StockMovement>();
        foreach (var part in parts)
        {
            var posting = new StockPosting(item, bin.Id, bin.Barcode, warehouse.Id, part, output.UnitCost, lot?.Id, ProductionStockIssuer.OriginType, order.Id, $"Output of production order {order.OrderNumber}", "production_receipt");
            movements.Add(await poster.PostAsync(posting, currentUser.UserId, cancellationToken).ConfigureAwait(false));
            _ = await unitOfWork.SaveChangesAsync(cancellationToken).ConfigureAwait(false);
        }

        return new ProductionOutputResult(movements, lot?.Id, serialIds);
    }

    private async Task LinkCoreAsync(Guid outputLotId, IReadOnlyDictionary<Guid, decimal> consumed, Guid orderId, CancellationToken cancellationToken)
    {
        foreach (var (componentLotId, quantity) in consumed)
        {
            if (componentLotId == outputLotId)
            {
                continue;
            }

            var found = await links.ListAsync(l => l.LotId == outputLotId && l.ComponentLotId == componentLotId, cancellationToken).ConfigureAwait(false);
            var link = found.Count > 0 ? found[0] : new StockLotLink(outputLotId, componentLotId);
            link.Describe(quantity, orderId, link.Notes);
            if (found.Count > 0)
            {
                links.Update(link);
            }
            else
            {
                await links.AddAsync(link, cancellationToken).ConfigureAwait(false);
            }
        }
    }
}
