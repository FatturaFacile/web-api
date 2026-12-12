// <copyright file="SlottingRecommendationReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.SlottingRecommendations;

/// <summary>
/// Presents slotting recommendations with the summary of their item and bins.
/// </summary>
/// <param name="items">The stock items.</param>
/// <param name="bins">The bins.</param>
public sealed class SlottingRecommendationReader(IRepository<StockItem> items, IRepository<WarehouseBin> bins)
{
    /// <summary>Presents the recommendations.</summary>
    /// <param name="recommendations">The recommendations.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The recommendations, in the same order.</returns>
    public Task<IReadOnlyList<SlottingRecommendationDto>> PresentAsync(IReadOnlyList<SlottingRecommendation> recommendations, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(recommendations);
        return PresentCoreAsync(recommendations, cancellationToken);
    }

    private async Task<IReadOnlyList<SlottingRecommendationDto>> PresentCoreAsync(IReadOnlyList<SlottingRecommendation> recommendations, CancellationToken cancellationToken)
    {
        var itemIds = recommendations.Select(r => r.StockItemId).Distinct().ToList();
        var binIds = recommendations.SelectMany(r => new[] { r.FromBinId, r.ToBinId }).OfType<Guid>().Distinct().ToList();
        var itemRows = itemIds.Count == 0
            ? []
            : await items.ListAsync(i => itemIds.Contains(i.Id), cancellationToken).ConfigureAwait(false);
        var binRows = binIds.Count == 0
            ? []
            : await bins.ListAsync(b => binIds.Contains(b.Id), cancellationToken).ConfigureAwait(false);
        var itemById = itemRows.ToDictionary(i => i.Id, i => new SlottingItemDto(i.Id, i.Sku, i.Name));
        var binById = binRows.ToDictionary(b => b.Id, b => new SlottingBinDto(b.Id, b.Code));
        return recommendations.Select(r => new SlottingRecommendationDto(
            r.Id,
            r.WarehouseId,
            r.StockItemId,
            r.SlottingRuleId,
            r.AbcClass,
            r.Velocity,
            r.PeriodDays,
            r.FromBinId,
            r.ToBinId,
            r.TargetBinType,
            r.Status,
            r.TaskId,
            r.DecidedAt,
            r.Reason,
            itemById.GetValueOrDefault(r.StockItemId),
            r.FromBinId is { } from ? binById.GetValueOrDefault(from) : null,
            binById.GetValueOrDefault(r.ToBinId),
            r.CreatedAt,
            r.UpdatedAt)).ToList();
    }
}
