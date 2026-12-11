// <copyright file="ReceiptLotBook.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.GoodsReceiving.Posting;

/// <summary>
/// The stock lots and serial numbers of the goods of a receipt (Laravel "GoodsReceiptPostingService::stampLot"): a lot is created
/// when it is new and takes the manufacturing and expiration dates of the receipt when it has none; a serial number enters the
/// stock in the bin of its goods. The caller saves the changes.
/// </summary>
/// <param name="lots">The stock lots.</param>
/// <param name="serials">The serial numbers.</param>
/// <param name="tenants">The tenant provider.</param>
/// <param name="clock">The clock.</param>
public sealed class ReceiptLotBook(
    IRepository<StockLot> lots,
    IRepository<StockSerialNumber> serials,
    ITenantProvider tenants,
    IDateTimeProvider clock)
{
    /// <summary>
    /// Finds a lot of an item.
    /// </summary>
    /// <param name="itemId">The item.</param>
    /// <param name="number">The lot number.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lot, or <see langword="null"/>.</returns>
    public async Task<StockLot?> FindAsync(Guid itemId, string number, CancellationToken cancellationToken) =>
        (await lots.ListAsync(l => l.StockItemId == itemId && l.LotNumber == number, cancellationToken).ConfigureAwait(false)).FirstOrDefault();

    /// <summary>
    /// Finds the lot of a received entry, creating it when it is new, and fills its missing dates.
    /// </summary>
    /// <param name="item">The stock item.</param>
    /// <param name="supplierId">The supplier of the goods.</param>
    /// <param name="number">The lot number.</param>
    /// <param name="manufacturing">The manufacturing date of the entry.</param>
    /// <param name="expiration">The expiration date of the entry.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The lot.</returns>
    public Task<StockLot> EnsureAsync(StockItem item, Guid supplierId, string number, DateOnly? manufacturing, DateOnly? expiration, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(item);
        return EnsureCoreAsync(item, supplierId, number, manufacturing, expiration, cancellationToken);
    }

    /// <summary>
    /// Registers a serial number that enters the stock.
    /// </summary>
    /// <param name="itemId">The item.</param>
    /// <param name="serial">The serial number.</param>
    /// <param name="bin">The bin the unit goes to.</param>
    /// <param name="lotId">The lot of the unit, if any.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the serial number is added (not saved).</returns>
    public Task AddSerialAsync(Guid itemId, string serial, Guid bin, Guid? lotId, CancellationToken cancellationToken)
    {
        var row = new StockSerialNumber(itemId, serial);
        row.AssignTenant(tenants.TenantId);
        row.Place(StockSerialNumber.InStock, bin, lotId);
        return serials.AddAsync(row, cancellationToken);
    }

    /// <summary>
    /// Moves a serial number to another bin.
    /// </summary>
    /// <param name="itemId">The item.</param>
    /// <param name="serial">The serial number.</param>
    /// <param name="bin">The bin the unit goes to.</param>
    /// <param name="lotId">The lot of the unit, if any.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>A task that completes when the serial number is moved (not saved).</returns>
    public async Task PlaceSerialAsync(Guid itemId, string serial, Guid bin, Guid? lotId, CancellationToken cancellationToken)
    {
        var row = (await serials.ListAsync(s => s.StockItemId == itemId && s.SerialNumber == serial, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (row is not null)
        {
            row.Place(StockSerialNumber.InStock, bin, lotId);
            serials.Update(row);
        }
    }

    private async Task<StockLot> EnsureCoreAsync(StockItem item, Guid supplierId, string number, DateOnly? manufacturing, DateOnly? expiration, CancellationToken cancellationToken)
    {
        var lot = await FindAsync(item.Id, number, cancellationToken).ConfigureAwait(false);
        if (lot is null)
        {
            lot = new StockLot(item.Id, number);
            lot.AssignTenant(tenants.TenantId);
            lot.AssignCompany(item.CompanyId);
            lot.SetOrigin(item.ProductId, supplierId, StockLot.LevelRawMaterial, serialOrSscc: null);
            lot.SetDates(supplierLotNumber: null, manufacturing, expiration, bestBeforeDate: null, clock.UtcNow);
            await lots.AddAsync(lot, cancellationToken).ConfigureAwait(false);
            return lot;
        }

        if ((lot.ExpirationDate is null && expiration is not null) || (lot.ManufacturingDate is null && manufacturing is not null))
        {
            lot.SetDates(lot.SupplierLotNumber, lot.ManufacturingDate ?? manufacturing, lot.ExpirationDate ?? expiration, lot.BestBeforeDate, lot.ReceivedAt);
            lots.Update(lot);
        }

        return lot;
    }
}
