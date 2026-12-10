// <copyright file="IMobileSyncReader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Mobile.Sync;

/// <summary>
/// Reads the records of the current company the offline delta sync sends, the deleted ones included (Laravel
/// "OfflineSyncService::delta" without the paging envelope). An entity whose module is not migrated yet has no records.
/// </summary>
public interface IMobileSyncReader
{
    /// <summary>Reads a page of records ordered by the instant they were changed, then by identifier.</summary>
    /// <param name="query">What to read.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The page.</returns>
    public Task<MobileSyncBatch> ReadAsync(MobileSyncQuery query, CancellationToken cancellationToken);
}
