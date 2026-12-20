// <copyright file="IntegrityAuditReportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>The integrity audit report of a batch: what the sealed hashes, the chain and the recorded checks say, without reading the files again.</summary>
/// <param name="BatchNumber">The number of the batch.</param>
/// <param name="Status">The state of the batch.</param>
/// <param name="Jurisdiction">The regime.</param>
/// <param name="GeneratedAt">When the report was made.</param>
/// <param name="ItemCount">How many documents the batch holds.</param>
/// <param name="MerkleRootSha256">The sealed Merkle root.</param>
/// <param name="MerkleValid">Whether the hashes of the documents still give the sealed root.</param>
/// <param name="ChainValid">Whether the archive hash and the link to the previous batch still hold.</param>
/// <param name="Timestamped">Whether the batch carries a time stamp.</param>
/// <param name="ChecksTotal">How many periodic checks ran.</param>
/// <param name="ChecksPassed">How many of them passed.</param>
/// <param name="ChecksFailed">How many of them failed.</param>
/// <param name="LastCheckAt">When the latest check ran.</param>
/// <param name="LastCheckPassed">Whether the latest check passed.</param>
/// <param name="Accesses">How many accesses the access log holds for the batch.</param>
public sealed record IntegrityAuditReportDto(
    string BatchNumber,
    string Status,
    string Jurisdiction,
    DateTime GeneratedAt,
    int ItemCount,
    string? MerkleRootSha256,
    bool MerkleValid,
    bool ChainValid,
    bool Timestamped,
    int ChecksTotal,
    int ChecksPassed,
    int ChecksFailed,
    DateTime? LastCheckAt,
    bool? LastCheckPassed,
    int Accesses);
