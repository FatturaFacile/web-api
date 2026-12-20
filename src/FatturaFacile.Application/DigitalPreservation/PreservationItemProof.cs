// <copyright file="PreservationItemProof.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>The place of the file of a document in the Merkle tree of its batch and the proof of it.</summary>
/// <param name="LeafIndex">The place of the file among the files of the batch, from 0.</param>
/// <param name="LeafCount">How many files the batch holds.</param>
/// <param name="Steps">The steps from the file up to the root.</param>
public sealed record PreservationItemProof(int LeafIndex, int LeafCount, IReadOnlyList<PreservationMerkleStep> Steps);
