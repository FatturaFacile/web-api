// <copyright file="PreservationBatchPresenter.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using AutoMapper;
using FatturaFacile.Domain.DigitalPreservation;
using FatturaFacile.Domain.DocumentTrust;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>Builds the view of the batches: the batch and what the package that holds its documents adds.</summary>
/// <param name="packages">The packages.</param>
/// <param name="mapper">The mapper.</param>
public sealed class PreservationBatchPresenter(IRepository<PreservationPackage> packages, IMapper mapper)
{
    /// <summary>Builds the view of a batch.</summary>
    /// <param name="batch">The batch.</param>
    /// <param name="package">The package of the batch.</param>
    /// <returns>The view.</returns>
    public PreservationBatchDto Present(PreservationBatch batch, PreservationPackage package)
    {
        ArgumentNullException.ThrowIfNull(batch);
        ArgumentNullException.ThrowIfNull(package);
        return mapper.Map<PreservationBatchDto>(batch) with
        {
            ItemCount = package.ItemsCount,
            TotalSizeBytes = package.TotalBytes,
            Rfc3161GenTime = package.TimestampedAt,
            RetentionUntil = package.RetentionUntil,
            HasTimestamp = package.TimestampToken is not null,
        };
    }

    /// <summary>Prepares the builder of the views of some batches, with one read of their packages.</summary>
    /// <param name="rows">The batches.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The function that builds the view of one of the batches.</returns>
    public Task<Func<PreservationBatch, PreservationBatchDto>> BuilderAsync(IReadOnlyCollection<PreservationBatch> rows, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(rows);
        return BuilderCoreAsync(rows, cancellationToken);
    }

    private async Task<Func<PreservationBatch, PreservationBatchDto>> BuilderCoreAsync(IReadOnlyCollection<PreservationBatch> rows, CancellationToken cancellationToken)
    {
        var ids = rows.Select(b => b.PackageId).Distinct().ToList();
        var found = (await packages.ListAsync(p => ids.Contains(p.Id), cancellationToken).ConfigureAwait(false)).ToDictionary(p => p.Id);
        return batch => found.TryGetValue(batch.PackageId, out var package) ? Present(batch, package) : mapper.Map<PreservationBatchDto>(batch);
    }
}
