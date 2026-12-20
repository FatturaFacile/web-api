// <copyright file="PreservationItemLoader.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.DigitalPreservation;
using FatturaFacile.Domain.DocumentTrust;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>Loads a document kept in a batch together with its batch and the Merkle proof of the file.</summary>
/// <param name="items">The preserved documents.</param>
/// <param name="batches">The batches.</param>
/// <param name="packages">The packages.</param>
public sealed class PreservationItemLoader(
    IRepository<PreservationItem> items,
    IRepository<PreservationBatch> batches,
    IRepository<PreservationPackage> packages)
{
    /// <summary>Loads a document that is kept in a batch.</summary>
    /// <param name="id">The document.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The document and its batch.</returns>
    /// <exception cref="FatturaFacile.Domain.Exceptions.EntityNotFoundException">The document does not exist or is not kept in a batch.</exception>
    public Task<LoadedItem> LoadAsync(Guid id, CancellationToken cancellationToken) => LoadCoreAsync(id, cancellationToken);

    /// <summary>Builds the proof that the file of a sealed document belongs to the Merkle root of its batch.</summary>
    /// <param name="loaded">The document and its batch.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The place of the file in the batch and its proof.</returns>
    public Task<PreservationItemProof> ProveAsync(LoadedItem loaded, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(loaded);
        return ProveCoreAsync(loaded, cancellationToken);
    }

    private async Task<LoadedItem> LoadCoreAsync(Guid id, CancellationToken cancellationToken)
    {
        var item = await items.GetByIdAsync(id, cancellationToken).ConfigureAwait(false) ?? throw PreservationItemErrors.NotFound();
        var packageId = item.PackageId;
        var batch = (await batches.ListAsync(b => b.PackageId == packageId, cancellationToken).ConfigureAwait(false)).FirstOrDefault() ?? throw PreservationItemErrors.NotFound();
        var package = await packages.GetByIdAsync(packageId, cancellationToken).ConfigureAwait(false) ?? throw PreservationItemErrors.NotFound();
        return new LoadedItem(item, new LoadedBatch(batch, package));
    }

    private async Task<PreservationItemProof> ProveCoreAsync(LoadedItem loaded, CancellationToken cancellationToken)
    {
        var packageId = loaded.Item.PackageId;
        var rows = (await items.ListAsync(i => i.PackageId == packageId, cancellationToken).ConfigureAwait(false)).OrderBy(i => i.Sequence).ThenBy(i => i.Id).ToList();
        var index = rows.FindIndex(r => r.Id == loaded.Item.Id);
        var leaves = rows.ConvertAll(r => r.Sha256);
        return new PreservationItemProof(index, leaves.Count, PreservationMerkleTree.Proof(leaves, index));
    }
}
