// <copyright file="PreservationMerkleProofDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>The proof that the file of a document belongs to the sealed Merkle root of its batch.</summary>
/// <param name="ItemId">The document.</param>
/// <param name="BatchId">The batch.</param>
/// <param name="BatchNumber">The number of the batch.</param>
/// <param name="Sha256">The sealed SHA-256 of the file (the leaf).</param>
/// <param name="LeafIndex">The place of the file among the files of the batch, from 0.</param>
/// <param name="LeafCount">How many files the batch holds.</param>
/// <param name="MerkleRoot">The sealed Merkle root of the batch.</param>
/// <param name="Proof">The steps from the leaf up to the root.</param>
/// <param name="Valid">Whether the leaf folds into the sealed root through the proof.</param>
public sealed record PreservationMerkleProofDto(
    Guid ItemId,
    Guid BatchId,
    string BatchNumber,
    string Sha256,
    int LeafIndex,
    int LeafCount,
    string? MerkleRoot,
    IReadOnlyList<PreservationMerkleStep> Proof,
    bool Valid);
