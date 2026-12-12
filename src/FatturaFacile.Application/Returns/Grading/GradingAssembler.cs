// <copyright file="GradingAssembler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Catalog;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Returns;

namespace FatturaFacile.Application.Returns.Grading;

/// <summary>
/// Builds the views of the grading inspections and of the refurbished items: the names of their products and the SKU of the item an
/// inspection created.
/// </summary>
/// <param name="products">The products.</param>
/// <param name="refurbishedItems">The refurbished items.</param>
public sealed class GradingAssembler(IRepository<CatalogProduct> products, IRepository<RefurbishedItem> refurbishedItems)
{
    /// <summary>
    /// Builds the views of some inspections.
    /// </summary>
    /// <param name="inspections">The inspections.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The views, in the order of the inspections.</returns>
    public Task<IReadOnlyList<ReturnGradingInspectionDto>> BuildInspectionsAsync(IReadOnlyCollection<ReturnGradingInspection> inspections, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(inspections);
        return BuildInspectionsCoreAsync(inspections, cancellationToken);
    }

    /// <summary>
    /// Builds the views of some refurbished items.
    /// </summary>
    /// <param name="items">The refurbished items.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The views, in the order of the items.</returns>
    public Task<IReadOnlyList<RefurbishedItemDto>> BuildItemsAsync(IReadOnlyCollection<RefurbishedItem> items, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(items);
        return BuildItemsCoreAsync(items, cancellationToken);
    }

    private static ReturnGradingInspectionDto Build(ReturnGradingInspection i, CatalogProduct? product, string? refurbishedSku) =>
        new(
            i.Id,
            i.InspectionNumber,
            i.CustomerReturnId,
            i.CustomerReturnLineId,
            i.RmaId,
            i.RmaLineId,
            i.ProductId,
            product?.Name,
            product?.Sku,
            i.SerialNumber,
            i.LotNumber,
            i.QuantityInspected,
            i.Grade,
            i.Disposition,
            GradingJson.Read(i.ChecklistJson),
            i.PhotoUrls,
            i.OriginalUnitCost,
            i.DevaluationPercent,
            i.RevaluedUnitCost,
            i.TargetWarehouseId,
            i.SupplierId,
            i.SupplierReturnId,
            i.RefurbishedItemId,
            refurbishedSku,
            i.StockMovementId,
            i.InspectorNotes,
            i.InspectedAt,
            i.CreatedAt,
            i.UpdatedAt);

    private static RefurbishedItemDto Build(RefurbishedItem i, CatalogProduct? original) =>
        new(
            i.Id,
            i.RefurbishedSku,
            i.OriginalProductId,
            original?.Name,
            original?.Sku,
            i.RefurbishedProductId,
            i.ReturnGradingInspectionId,
            i.CustomerReturnId,
            i.RmaId,
            i.Grade,
            i.SerialNumber,
            i.LotNumber,
            i.Quantity,
            i.OriginalCost,
            i.DevaluationPercent,
            i.RefurbishmentCost,
            i.NewUnitCost,
            i.SuggestedSalePrice,
            i.WarehouseId,
            i.WorkOrderStatus,
            GradingJson.Read(i.WorkOrderStepsJson),
            i.StockMovementId,
            i.IsAvailable,
            i.Notes,
            i.CreatedAt,
            i.UpdatedAt);

    private async Task<IReadOnlyList<ReturnGradingInspectionDto>> BuildInspectionsCoreAsync(IReadOnlyCollection<ReturnGradingInspection> inspections, CancellationToken cancellationToken)
    {
        var productIds = inspections.Select(i => i.ProductId).Distinct().ToList();
        var itemIds = inspections.Where(i => i.RefurbishedItemId is not null).Select(i => i.RefurbishedItemId!.Value).Distinct().ToList();
        var productRows = (await products.ListAsync(p => productIds.Contains(p.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(p => p.Id);
        var itemRows = (await refurbishedItems.ListAsync(r => itemIds.Contains(r.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(r => r.Id);
        return
        [
            .. inspections.Select(i =>
            {
                _ = productRows.TryGetValue(i.ProductId, out var product);
                RefurbishedItem? item = null;
                _ = i.RefurbishedItemId is { } itemId && itemRows.TryGetValue(itemId, out item);
                return Build(i, product, item?.RefurbishedSku);
            }),
        ];
    }

    private async Task<IReadOnlyList<RefurbishedItemDto>> BuildItemsCoreAsync(IReadOnlyCollection<RefurbishedItem> items, CancellationToken cancellationToken)
    {
        var productIds = items.Select(i => i.OriginalProductId).Distinct().ToList();
        var productRows = (await products.ListAsync(p => productIds.Contains(p.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(p => p.Id);
        return
        [
            .. items.Select(i =>
            {
                _ = productRows.TryGetValue(i.OriginalProductId, out var original);
                return Build(i, original);
            }),
        ];
    }
}
