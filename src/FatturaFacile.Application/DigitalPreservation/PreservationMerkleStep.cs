// <copyright file="PreservationMerkleStep.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>One step of a Merkle proof: the hash of the sibling node and the side it sits on.</summary>
/// <param name="Hash">The hexadecimal hash of the sibling node.</param>
/// <param name="Position">Where the sibling sits: <see cref="PreservationMerkleTree.Left"/> or <see cref="PreservationMerkleTree.Right"/>.</param>
public sealed record PreservationMerkleStep(string Hash, string Position);
