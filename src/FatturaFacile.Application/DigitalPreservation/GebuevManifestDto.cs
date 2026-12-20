// <copyright file="GebuevManifestDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>The manifest a Swiss batch is kept under (GeBueV, SR 221.431): what was kept, how it is protected and how it is checked.</summary>
/// <param name="BatchNumber">The number of the batch.</param>
/// <param name="Regulation">The rules the manifest answers.</param>
/// <param name="Status">The state of the batch.</param>
/// <param name="DocumentCategory">The class of documents.</param>
/// <param name="PeriodFrom">The first day of the period.</param>
/// <param name="PeriodTo">The last day of the period.</param>
/// <param name="ItemCount">How many documents the batch holds.</param>
/// <param name="TotalSizeBytes">The size of the documents.</param>
/// <param name="SealedAt">When the batch was sealed.</param>
/// <param name="RetentionUntil">The end of the retention.</param>
/// <param name="PdvSha256">The hash of the submission package.</param>
/// <param name="PdaSha256">The hash of the archive package.</param>
/// <param name="MerkleRootSha256">The Merkle root of the files.</param>
/// <param name="PreviousBatchSha256">The archive hash of the previous batch.</param>
/// <param name="TimestampProvider">The time stamp authority.</param>
/// <param name="TimestampedAt">When the batch was time stamped.</param>
/// <param name="TimestampQualified">Whether the company declares the time stamp qualified.</param>
/// <param name="ExternalConservatorId">The reference of the conservator.</param>
/// <param name="PeriodicChecks">How many periodic checks ran.</param>
/// <param name="PeriodicChecksPassed">How many of them passed.</param>
/// <param name="LastCheckAt">When the latest check ran.</param>
/// <param name="Documents">The documents.</param>
public sealed record GebuevManifestDto(
    string BatchNumber,
    string Regulation,
    string Status,
    string DocumentCategory,
    DateOnly PeriodFrom,
    DateOnly PeriodTo,
    int ItemCount,
    long TotalSizeBytes,
    DateTime? SealedAt,
    DateOnly? RetentionUntil,
    string? PdvSha256,
    string? PdaSha256,
    string? MerkleRootSha256,
    string? PreviousBatchSha256,
    string? TimestampProvider,
    DateTime? TimestampedAt,
    bool TimestampQualified,
    string? ExternalConservatorId,
    int PeriodicChecks,
    int PeriodicChecksPassed,
    DateTime? LastCheckAt,
    IReadOnlyList<GebuevDocumentDto> Documents);
