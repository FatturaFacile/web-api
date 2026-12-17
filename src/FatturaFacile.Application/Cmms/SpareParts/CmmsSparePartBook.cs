// <copyright file="CmmsSparePartBook.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Cmms.Common;
using FatturaFacile.Application.Cmms.Plans;
using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Cmms;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Procurement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Cmms.SpareParts;

/// <summary>Reads and writes the spare parts of the assets.</summary>
/// <param name="spareParts">The spare parts.</param>
/// <param name="assets">The managed assets.</param>
/// <param name="products">The catalogue products.</param>
/// <param name="warehouses">The warehouses.</param>
/// <param name="suppliers">The suppliers.</param>
/// <param name="stock">The stock reader.</param>
public sealed class CmmsSparePartBook(
    IRepository<CmmsSparePart> spareParts,
    IRepository<ManagedAsset> assets,
    IRepository<CatalogProduct> products,
    IRepository<Warehouse> warehouses,
    IRepository<Supplier> suppliers,
    CmmsStockReader stock)
{
    /// <summary>Gets a spare part.</summary>
    /// <param name="id">The identifier.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The spare part.</returns>
    /// <exception cref="Domain.Exceptions.EntityNotFoundException">The spare part does not exist.</exception>
    public async Task<CmmsSparePart> RequireAsync(Guid id, CancellationToken cancellationToken) =>
        await spareParts.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw CmmsErrors.SparePartNotFound();

    /// <summary>Applies the fields to a spare part, checking the warehouse and supplier.</summary>
    /// <param name="part">The spare part.</param>
    /// <param name="fields">The fields.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>A task.</returns>
    public Task ApplyAsync(CmmsSparePart part, CmmsSparePartFields fields, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(part);
        ArgumentNullException.ThrowIfNull(fields);
        return ApplyCoreAsync(part, fields, cancellationToken);
    }

    /// <summary>Describes one spare part.</summary>
    /// <param name="part">The spare part.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The description.</returns>
    public async Task<CmmsSparePartDto> DescribeAsync(CmmsSparePart part, CancellationToken cancellationToken) =>
        (await DescribeAsync([part], cancellationToken).ConfigureAwait(false))[0];

    /// <summary>Describes spare parts with their stock.</summary>
    /// <param name="rows">The spare parts.</param>
    /// <param name="cancellationToken">The token.</param>
    /// <returns>The descriptions, in the same order.</returns>
    public Task<IReadOnlyList<CmmsSparePartDto>> DescribeAsync(IReadOnlyList<CmmsSparePart> rows, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rows);
        return DescribeCoreAsync(rows, cancellationToken);
    }

    private static CmmsSparePartDto Describe(CmmsSparePart part, ManagedAsset? asset, CatalogProduct? product, decimal onHand) => new()
    {
        Id = part.Id,
        AssetId = part.AssetId,
        Asset = asset is null ? null : new CmmsAssetReferenceDto(asset.Id, asset.AssetNumber, asset.Name),
        ProductId = part.ProductId,
        Sku = product?.Sku,
        ProductName = product?.Name,
        WarehouseId = part.WarehouseId,
        SupplierId = part.SupplierId,
        RecommendedQuantity = part.RecommendedQuantity,
        IsCritical = part.IsCritical,
        LeadTimeDays = part.LeadTimeDays,
        ReorderPoint = part.ReorderPoint,
        MinStock = part.MinStock,
        SafetyStock = part.SafetyStock,
        ReorderQuantity = part.ReorderQuantity,
        OnHand = onHand,
        Health = CmmsPlanVocabulary.StockHealth(onHand, part.ReorderPoint, part.MinStock, part.SafetyStock),
        CreatedAt = part.CreatedAt,
    };

    private async Task ApplyCoreAsync(CmmsSparePart part, CmmsSparePartFields fields, CancellationToken cancellationToken)
    {
        if (fields.WarehouseId.Value is { } warehouse && !await warehouses.AnyAsync(x => x.Id == warehouse, cancellationToken).ConfigureAwait(false))
        {
            throw CmmsErrors.WarehouseInvalid();
        }

        if (fields.SupplierId.Value is { } supplier && !await suppliers.AnyAsync(x => x.Id == supplier, cancellationToken).ConfigureAwait(false))
        {
            throw CmmsErrors.SupplierInvalid();
        }

        part.WarehouseId = fields.WarehouseId.Or(part.WarehouseId);
        part.SupplierId = fields.SupplierId.Or(part.SupplierId);
        part.RecommendedQuantity = fields.RecommendedQuantity.Value ?? part.RecommendedQuantity;
        part.IsCritical = fields.IsCritical.Value ?? part.IsCritical;
        part.LeadTimeDays = fields.LeadTimeDays.Value ?? part.LeadTimeDays;
        part.ReorderPoint = fields.ReorderPoint.Value ?? part.ReorderPoint;
        part.MinStock = fields.MinStock.Value ?? part.MinStock;
        part.SafetyStock = fields.SafetyStock.Value ?? part.SafetyStock;
        part.ReorderQuantity = fields.ReorderQuantity.Value ?? part.ReorderQuantity;
    }

    private async Task<IReadOnlyList<CmmsSparePartDto>> DescribeCoreAsync(IReadOnlyList<CmmsSparePart> rows, CancellationToken cancellationToken)
    {
        var assetIds = rows.Select(x => x.AssetId).Distinct().ToList();
        var productIds = rows.Select(x => x.ProductId).Distinct().ToList();
        var assetById = (await assets.ListAsync(x => assetIds.Contains(x.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Id);
        var productById = (await products.ListAsync(x => productIds.Contains(x.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(x => x.Id);

        // One stock read per warehouse.
        var levels = new Dictionary<Guid, IReadOnlyDictionary<Guid, decimal>>();
        foreach (var group in rows.GroupBy(x => x.WarehouseId ?? Guid.Empty))
        {
            var ids = group.Select(x => x.ProductId).Distinct().ToList();
            levels[group.Key] = await stock.OnHandAsync(ids, group.First().WarehouseId, cancellationToken).ConfigureAwait(false);
        }

        return [.. rows.Select(x => Describe(x, assetById.GetValueOrDefault(x.AssetId), productById.GetValueOrDefault(x.ProductId), levels[x.WarehouseId ?? Guid.Empty].GetValueOrDefault(x.ProductId)))];
    }
}
