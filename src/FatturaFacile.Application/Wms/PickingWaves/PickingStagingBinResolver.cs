// <copyright file="PickingStagingBinResolver.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Inventory.Stock;
using FatturaFacile.Application.Wms.Common;
using FatturaFacile.Domain.Inventory;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.Wms.PickingWaves;

/// <summary>Finds the bin the goods of a wave are dropped in.</summary>
/// <param name="locator">The location tree.</param>
/// <param name="bins">The bins.</param>
public sealed class PickingStagingBinResolver(BinLocator locator, IRepository<WarehouseBin> bins)
{
    /// <summary>Resolves the staging bin: the requested one, else the first staging or shipping bin, else the first bin.</summary>
    /// <param name="warehouseId">The warehouse.</param>
    /// <param name="requestedBinId">The requested bin.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The bin.</returns>
    /// <exception cref="Domain.Exceptions.FieldRuleViolationException">There is no usable staging bin.</exception>
    public async Task<Guid> ResolveAsync(Guid warehouseId, Guid? requestedBinId, CancellationToken cancellationToken)
    {
        var ids = (await locator.BinIdsOfWarehouseAsync(warehouseId, cancellationToken).ConfigureAwait(false)).ToList();
        var usable = (await bins.ListAsync(b => ids.Contains(b.Id), cancellationToken).ConfigureAwait(false))
            .OrderBy(b => b.Code, StringComparer.Ordinal)
            .ToList();
        if (requestedBinId is { } requested)
        {
            return usable.Exists(b => b.Id == requested && IsStaging(b)) ? requested : throw WmsErrors.PickingWaveStagingBinInvalid();
        }

        var found = usable.Find(b => IsStaging(b) && !b.IsLocked) ?? usable.Find(b => !b.IsLocked);
        return found?.Id ?? throw WmsErrors.PickingWaveStagingBinInvalid();
    }

    private static bool IsStaging(WarehouseBin bin) => PickWave.StagingBinTypes.Contains(bin.BinType, StringComparer.Ordinal);
}
