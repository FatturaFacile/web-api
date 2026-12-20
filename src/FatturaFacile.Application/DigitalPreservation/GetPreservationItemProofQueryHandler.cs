// <copyright file="GetPreservationItemProofQueryHandler.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>Builds the Merkle proof of a document of a sealed batch from the sealed hashes, without reading the file.</summary>
/// <param name="loader">The loader of the documents.</param>
public sealed class GetPreservationItemProofQueryHandler(PreservationItemLoader loader)
    : IRequestHandler<GetPreservationItemProofQuery, PreservationMerkleProofDto>
{
    /// <inheritdoc/>
    public Task<PreservationMerkleProofDto> Handle(GetPreservationItemProofQuery request, CancellationToken cancellationToken)
    {
        ArgumentNullException.ThrowIfNull(request);
        return HandleCoreAsync(request, cancellationToken);
    }

    private async Task<PreservationMerkleProofDto> HandleCoreAsync(GetPreservationItemProofQuery request, CancellationToken cancellationToken)
    {
        var loaded = await loader.LoadAsync(request.Id, cancellationToken).ConfigureAwait(false);
        var batch = loaded.Batch.RequireSealed().Batch;
        var proof = await loader.ProveAsync(loaded, cancellationToken).ConfigureAwait(false);
        return new PreservationMerkleProofDto(
            loaded.Item.Id,
            batch.Id,
            batch.BatchNumber,
            loaded.Item.Sha256,
            proof.LeafIndex,
            proof.LeafCount,
            batch.MerkleRootSha256,
            proof.Steps,
            PreservationMerkleTree.VerifyProof(loaded.Item.Sha256, proof.Steps, batch.MerkleRootSha256));
    }
}
