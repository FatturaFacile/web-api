// <copyright file="PreservationBatchInspector.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DocumentTrust;
using FatturaFacile.Domain.DocumentTrust;
using FatturaFacile.Domain.Repositories;

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>Checks a sealed batch: the manifest and the files of its package (through the document trust verifier) and the Merkle root.</summary>
/// <param name="items">The documents of the packages.</param>
/// <param name="verifier">The verifier of the packages.</param>
public sealed class PreservationBatchInspector(IRepository<PreservationItem> items, PreservationVerifier verifier)
{
    /// <summary>Checks a batch.</summary>
    /// <param name="loaded">The batch and its package.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>What was found.</returns>
    public Task<PreservationBatchInspection> InspectAsync(LoadedBatch loaded, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(loaded);
        return InspectCoreAsync(loaded, cancellationToken);
    }

    /// <summary>Keeps the outcome of the check of the package.</summary>
    /// <param name="loaded">The batch and its package.</param>
    /// <param name="inspection">What the check found.</param>
    /// <param name="trigger">What started the check.</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The kept check.</returns>
    public Task<PreservationVerification> RecordAsync(LoadedBatch loaded, PreservationBatchInspection inspection, string trigger, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(loaded);
        ArgumentNullException.ThrowIfNull(inspection);
        return verifier.RecordAsync(loaded.Package, inspection.Inspection, trigger, cancellationToken);
    }

    private async Task<PreservationBatchInspection> InspectCoreAsync(LoadedBatch loaded, CancellationToken cancellationToken)
    {
        var inspection = await verifier.InspectAsync(loaded.Package, cancellationToken).ConfigureAwait(false);
        var packageId = loaded.Package.Id;
        var rows = (await items.ListAsync(i => i.PackageId == packageId, cancellationToken).ConfigureAwait(false)).OrderBy(i => i.Sequence).ThenBy(i => i.Id).ToList();
        return new PreservationBatchInspection(inspection, PreservationMerkleTree.Matches([.. rows.Select(r => r.Sha256)], loaded.Batch.MerkleRootSha256));
    }
}
