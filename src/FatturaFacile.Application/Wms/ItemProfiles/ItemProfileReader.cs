// <copyright file="ItemProfileReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;
using FatturaFacile.Domain.Wms;

namespace FatturaFacile.Application.Wms.ItemProfiles;

/// <summary>
/// Presents stock items together with their logistic profile.
/// </summary>
/// <param name="profiles">The profiles.</param>
public sealed class ItemProfileReader(IRepository<ItemLogisticsProfile> profiles)
{
    /// <summary>
    /// Presents an item with its profile.
    /// </summary>
    /// <param name="item">The item.</param>
    /// <param name="profile">The profile, or null when none was saved.</param>
    /// <returns>The line.</returns>
    public static ItemProfileDto Present(StockItem item, ItemLogisticsProfile? profile)
    {
        ArgumentNullException.ThrowIfNull(item);
        return new ItemProfileDto(
            item.Id,
            item.Sku,
            item.Name,
            item.WeightKg,
            item.VolumeM3,
            profile?.LengthCm,
            profile?.WidthCm,
            profile?.HeightCm,
            profile?.IsStackable ?? true,
            profile is { LengthCm: not null, WidthCm: not null, HeightCm: not null },
            profile is not null);
    }

    /// <summary>
    /// Presents the items with the profile each one has, if any.
    /// </summary>
    /// <param name="items">The items.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>One line per item, in the order given.</returns>
    public Task<IReadOnlyList<ItemProfileDto>> PresentAsync(IReadOnlyList<StockItem> items, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(items);
        return PresentCoreAsync(items, cancellationToken);
    }

    private async Task<IReadOnlyList<ItemProfileDto>> PresentCoreAsync(IReadOnlyList<StockItem> items, CancellationToken cancellationToken)
    {
        var ids = items.Select(i => i.Id).ToList();
        var rows = ids.Count == 0
            ? []
            : await profiles.ListAsync(p => ids.Contains(p.StockItemId), cancellationToken).ConfigureAwait(false);
        var byItem = rows.GroupBy(p => p.StockItemId).ToDictionary(g => g.Key, g => g.First());
        return [.. items.Select(i => Present(i, byItem.GetValueOrDefault(i.Id)))];
    }
}
