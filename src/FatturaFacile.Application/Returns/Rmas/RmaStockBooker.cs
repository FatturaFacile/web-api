// <copyright file="RmaStockBooker.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Abstractions;
using FatturaFacile.Application.GoodsReceiving.Common;
using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Application.Returns.Common;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Returns.Rmas;

/// <summary>
/// Books the stock movements of a return authorisation on the stock ledger (Laravel "ReturnsStockBooker"): the goods of a restock
/// or return to supplier disposition enter a bin of the warehouse, and the goods of a replacement leave it. A product that does not
/// track the inventory, or has no stock item, moves nothing. The caller saves the changes.
/// </summary>
/// <param name="poster">The stock ledger.</param>
/// <param name="locations">The storage bins of a warehouse.</param>
/// <param name="stockItems">The stock items.</param>
/// <param name="bins">The storage bins.</param>
/// <param name="warehouses">The warehouses.</param>
/// <param name="products">The products.</param>
/// <param name="currentUser">The caller.</param>
public sealed class RmaStockBooker(
    StockLedgerPoster poster,
    WarehouseLocations locations,
    IRepository<StockItem> stockItems,
    IRepository<WarehouseBin> bins,
    IRepository<Warehouse> warehouses,
    IRepository<CatalogProduct> products,
    ICurrentUserService currentUser)
{
    /// <summary>The type of document the movements are booked for.</summary>
    public const string OriginType = "returns_rma";

    private const int MaxBins = 100_000;

    private static readonly string[] SkippedZoneTypes = ["quarantine", "transit", "scrap_expired"];

    /// <summary>
    /// Finds the warehouse of a booking: the one named, or else the primary warehouse of the company.
    /// </summary>
    /// <param name="requested">The warehouse named.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The warehouse.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.FieldRuleViolationException">The warehouse does not exist or the company has none.</exception>
    public Task<Guid> WarehouseAsync(Guid? requested, CancellationToken cancellationToken) => WarehouseCoreAsync(requested, "warehouse_id", cancellationToken);

    /// <summary>
    /// Finds the warehouse of a booking, reporting a missing one on a given field.
    /// </summary>
    /// <param name="requested">The warehouse named.</param>
    /// <param name="field">The field the error is reported on.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The warehouse.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.FieldRuleViolationException">The warehouse does not exist or the company has none.</exception>
    public Task<Guid> WarehouseAsync(Guid? requested, string field, CancellationToken cancellationToken) => WarehouseCoreAsync(requested, field, cancellationToken);

    /// <summary>
    /// Puts goods into a warehouse.
    /// </summary>
    /// <param name="productId">The product.</param>
    /// <param name="quantity">The quantity.</param>
    /// <param name="warehouseId">The warehouse.</param>
    /// <param name="rmaId">The return authorisation.</param>
    /// <param name="note">The note of the movement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stock movement, or <see langword="null"/> when the product moves no stock.</returns>
    public Task<Guid?> ReceiveAsync(Guid productId, decimal quantity, Guid warehouseId, Guid rmaId, string note, CancellationToken cancellationToken) =>
        BookAsync(productId, quantity, warehouseId, new RmaStockOrigin(OriginType, rmaId), note, zone: null, cancellationToken);

    /// <summary>
    /// Takes goods out of a warehouse.
    /// </summary>
    /// <param name="productId">The product.</param>
    /// <param name="quantity">The quantity.</param>
    /// <param name="warehouseId">The warehouse.</param>
    /// <param name="rmaId">The return authorisation.</param>
    /// <param name="note">The note of the movement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stock movement, or <see langword="null"/> when the product moves no stock.</returns>
    public Task<Guid?> IssueAsync(Guid productId, decimal quantity, Guid warehouseId, Guid rmaId, string note, CancellationToken cancellationToken) =>
        BookAsync(productId, -quantity, warehouseId, new RmaStockOrigin(OriginType, rmaId), note, zone: null, cancellationToken);

    /// <summary>
    /// Takes goods out of a warehouse for another document of the returns module (a return to the supplier).
    /// </summary>
    /// <param name="productId">The product.</param>
    /// <param name="quantity">The quantity.</param>
    /// <param name="warehouseId">The warehouse.</param>
    /// <param name="originType">The type of the document the movement is booked for.</param>
    /// <param name="originId">The document.</param>
    /// <param name="note">The note of the movement.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The stock movement, or <see langword="null"/> when the product moves no stock.</returns>
    public Task<Guid?> IssueForAsync(Guid productId, decimal quantity, Guid warehouseId, string originType, Guid originId, string note, CancellationToken cancellationToken) =>
        BookAsync(productId, -quantity, warehouseId, new RmaStockOrigin(originType, originId), note, zone: null, cancellationToken);

    /// <summary>
    /// Books goods into a warehouse for a document of any kind, into the first bin of a zone when the warehouse has one.
    /// </summary>
    /// <param name="productId">The product.</param>
    /// <param name="quantity">The quantity.</param>
    /// <param name="warehouseId">The warehouse.</param>
    /// <param name="origin">The document the movement is booked for.</param>
    /// <param name="note">The note of the movement.</param>
    /// <param name="zone">The preferred zone type of the bin.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The movement, or <see langword="null"/> when the product has no stock record.</returns>
    public Task<Guid?> ReceiveForAsync(Guid productId, decimal quantity, Guid warehouseId, RmaStockOrigin origin, string note, string? zone, CancellationToken cancellationToken) =>
        BookAsync(productId, quantity, warehouseId, origin, note, zone, cancellationToken);

    /// <summary>
    /// Takes goods out of a warehouse for a document of any kind, from the first bin of a zone when the warehouse has one.
    /// </summary>
    /// <param name="productId">The product.</param>
    /// <param name="quantity">The quantity.</param>
    /// <param name="warehouseId">The warehouse.</param>
    /// <param name="origin">The document the movement is booked for.</param>
    /// <param name="note">The note of the movement.</param>
    /// <param name="zone">The preferred zone type of the bin.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The movement, or <see langword="null"/> when the product has no stock record.</returns>
    public Task<Guid?> IssueFromAsync(Guid productId, decimal quantity, Guid warehouseId, RmaStockOrigin origin, string note, string? zone, CancellationToken cancellationToken) =>
        BookAsync(productId, -quantity, warehouseId, origin, note, zone, cancellationToken);

    private static Guid? DefaultBin(IReadOnlyList<WarehouseLocation> available, string? zone)
    {
        if (zone is not null && available.FirstOrDefault(l => string.Equals(l.ZoneType, zone, StringComparison.Ordinal)) is { } preferred)
        {
            return preferred.Id;
        }

        var receiving = available.FirstOrDefault(l => string.Equals(l.ZoneType, "receiving", StringComparison.Ordinal));
        var any = available.FirstOrDefault(l => !SkippedZoneTypes.Contains(l.ZoneType, StringComparer.Ordinal));
        return (receiving ?? any ?? available.FirstOrDefault())?.Id;
    }

    private async Task<Guid> WarehouseCoreAsync(Guid? requested, string field, CancellationToken cancellationToken)
    {
        if (requested is { } id)
        {
            return await warehouses.AnyAsync(w => w.Id == id, cancellationToken).ConfigureAwait(false) ? id : throw ReturnsErrors.NoWarehouse(field);
        }

        var primary = (await warehouses.ListAsync(w => w.IsPrimary, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        return primary?.Id ?? throw ReturnsErrors.NoWarehouse(field);
    }

    private async Task<Guid?> BookAsync(Guid productId, decimal signedQuantity, Guid warehouseId, RmaStockOrigin origin, string note, string? zone, CancellationToken cancellationToken)
    {
        var product = await products.GetByIdAsync(productId, cancellationToken).ConfigureAwait(false);
        if (product?.TrackInventory != true)
        {
            return null;
        }

        var item = (await stockItems.ListAsync(i => i.ProductId == productId, cancellationToken).ConfigureAwait(false)).FirstOrDefault();
        if (item is null)
        {
            return null;
        }

        var available = await locations.ListAsync(warehouseId, MaxBins, cancellationToken).ConfigureAwait(false);
        var binId = DefaultBin(available, zone) ?? throw ReturnsErrors.WarehouseWithoutBin();
        var bin = await bins.GetByIdAsync(binId, cancellationToken).ConfigureAwait(false) ?? throw ReturnsErrors.WarehouseWithoutBin();
        var posting = new StockPosting(item, bin.Id, bin.Barcode, warehouseId, signedQuantity, product.CostPrice, LotId: null, origin.Type, origin.Id, note);
        var movement = await poster.PostAsync(posting, currentUser.UserId, cancellationToken).ConfigureAwait(false);
        return movement.Id;
    }
}
