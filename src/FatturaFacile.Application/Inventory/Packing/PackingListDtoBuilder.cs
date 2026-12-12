// <copyright file="PackingListDtoBuilder.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Inventory.Packing;

/// <summary>
/// Builds the DTO of a packing list with its packages and their contents.
/// </summary>
/// <param name="packages">The packages.</param>
/// <param name="contents">The package contents.</param>
public sealed class PackingListDtoBuilder(IRepository<StockPackage> packages, IRepository<StockPackageItem> contents)
{
    /// <summary>
    /// Builds the DTO of a packing list.
    /// </summary>
    /// <param name="packing">The packing list.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The DTO.</returns>
    public Task<PackingListDto> BuildAsync(StockPackingList packing, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(packing);
        return BuildCoreAsync(packing, cancellationToken);
    }

    private static PackageDto Map(StockPackage package, IEnumerable<StockPackageItem> held)
    {
        var items = held.Select(c => new PackageItemDto(c.StockItemId, c.LotId, c.Quantity, c.NetWeightKg)).ToList();
        return new PackageDto(package.Id, package.PackageNumber, package.PackageType, package.ParentPackageId, package.NetWeightKg, package.TareWeightKg, package.GrossWeightKg, items);
    }

    private async Task<PackingListDto> BuildCoreAsync(StockPackingList packing, CancellationToken cancellationToken)
    {
        var packingId = packing.Id;
        var rows = (await packages.ListAsync(p => p.StockPackingListId == packingId, cancellationToken).ConfigureAwait(false))
            .OrderBy(p => p.CreatedAt)
            .ThenBy(p => p.Id)
            .ToList();
        var ids = rows.Select(p => p.Id).ToArray();
        var held = (await contents.ListAsync(c => ids.Contains(c.StockPackageId), cancellationToken).ConfigureAwait(false))
            .OrderBy(c => c.CreatedAt)
            .ThenBy(c => c.Id)
            .ToLookup(c => c.StockPackageId);
        var mapped = rows.ConvertAll(p => Map(p, held[p.Id]));
        return new PackingListDto(
            packing.Id,
            packing.PackingNumber,
            packing.StockPickListId,
            packing.DeliveryNoteId,
            packing.TotalPackages,
            packing.CartonsCount,
            packing.PalletsCount,
            packing.NetWeightKg,
            packing.TotalWeightKg,
            packing.TotalVolumeM3,
            packing.PackedAt,
            mapped);
    }
}
