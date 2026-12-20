// <copyright file="ConservatorSubmission.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>What a sealed batch hands to the conservator.</summary>
/// <param name="BatchNumber">The number of the batch.</param>
/// <param name="Jurisdiction">The regime of the batch.</param>
/// <param name="PdaSha256">The hash of the archive package.</param>
/// <param name="MerkleRootSha256">The Merkle root of the files.</param>
/// <param name="ItemCount">How many files the batch holds.</param>
/// <param name="TotalSizeBytes">The size of the files.</param>
public sealed record ConservatorSubmission(string BatchNumber, string Jurisdiction, string PdaSha256, string MerkleRootSha256, int ItemCount, long TotalSizeBytes);
