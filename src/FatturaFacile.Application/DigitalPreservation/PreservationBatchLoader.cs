// <copyright file="PreservationBatchLoader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DigitalPreservation;
using FatturaFacile.Domain.DocumentTrust;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>Finds a batch of the company with its package.</summary>
/// <param name="batches">The batches.</param>
/// <param name="packages">The packages.</param>
public sealed class PreservationBatchLoader(IRepository<PreservationBatch> batches, IRepository<PreservationPackage> packages)
{
    /// <summary>Loads a batch.</summary>
    /// <param name="id">The batch.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The batch and its package.</returns>
    public Task<LoadedBatch> LoadAsync(Guid id, CancellationToken cancellationToken) => LoadCoreAsync(id, cancellationToken);

    private async Task<LoadedBatch> LoadCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var batch = await batches.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw BatchErrors.NotFound();
        var package = await packages.GetByIdAsync(batch.PackageId, cancellationToken).ConfigureAwait(false) ?? throw BatchErrors.NotFound();
        return new LoadedBatch(batch, package);
    }
}
