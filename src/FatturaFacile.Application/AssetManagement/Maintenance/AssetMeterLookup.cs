// <copyright file="AssetMeterLookup.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.AssetManagement;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.AssetManagement.Maintenance;

/// <summary>Reads the latest (highest) reading of the meters of the assets.</summary>
/// <param name="readings">The meter readings.</param>
public sealed class AssetMeterLookup(IRepository<AssetMeterReading> readings)
{
    /// <summary>Gets the latest reading of one meter.</summary>
    /// <param name="assetId">The asset.</param>
    /// <param name="meterCode">The meter.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The reading, or <see langword="null"/>.</returns>
    public async Task<decimal?> LatestAsync(Guid assetId, string meterCode, CancellationToken cancellationToken)
    {
        var found = await readings.ListAsync(r => r.AssetId == assetId && r.MeterCode == meterCode, cancellationToken).ConfigureAwait(false);
        return found.Count == 0 ? null : found.Max(r => r.ReadingValue);
    }
}
