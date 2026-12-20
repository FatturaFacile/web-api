// <copyright file="PreservationBatchInspection.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DocumentTrust;

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>What an integrity check of a batch found.</summary>
/// <param name="Inspection">What the check of the manifest and of the files found.</param>
/// <param name="MerkleOk">Whether the hashes of the documents still give the sealed Merkle root.</param>
public sealed record PreservationBatchInspection(PreservationInspection Inspection, bool MerkleOk)
{
    /// <summary>Gets a value indicating whether the manifest, the files and the Merkle root are all intact.</summary>
    public bool IsIntact => Inspection.IsIntact && MerkleOk;
}
