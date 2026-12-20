// <copyright file="PreservationBatchDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.DocumentTrust;

namespace FatturaFacile.Application.DigitalPreservation;

/// <summary>A digital preservation batch.</summary>
public sealed record PreservationBatchDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the preservation package that holds the documents.</summary>
    public Guid PackageId { get; init; }

    /// <summary>Gets the number of the batch.</summary>
    public string BatchNumber { get; init; } = string.Empty;

    /// <summary>Gets the regime.</summary>
    public string Jurisdiction { get; init; } = string.Empty;

    /// <summary>Gets the state.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the class of documents.</summary>
    public string DocumentCategory { get; init; } = string.Empty;

    /// <summary>Gets the first day of the period.</summary>
    public DateOnly PeriodFrom { get; init; }

    /// <summary>Gets the last day of the period.</summary>
    public DateOnly PeriodTo { get; init; }

    /// <summary>Gets how many documents the batch holds.</summary>
    public int ItemCount { get; init; }

    /// <summary>Gets the size of the documents.</summary>
    public long TotalSizeBytes { get; init; }

    /// <summary>Gets the hash of the submission package.</summary>
    public string? PdvSha256 { get; init; }

    /// <summary>Gets the hash of the archive package.</summary>
    public string? PdaSha256 { get; init; }

    /// <summary>Gets the Merkle root of the files.</summary>
    public string? MerkleRootSha256 { get; init; }

    /// <summary>Gets the archive hash of the previous batch.</summary>
    public string? PreviousBatchSha256 { get; init; }

    /// <summary>Gets when the time stamp was generated.</summary>
    public DateTime? Rfc3161GenTime { get; init; }

    /// <summary>Gets the reference of the conservator.</summary>
    public string? ExternalConservatorId { get; init; }

    /// <summary>Gets the end of the retention.</summary>
    public DateOnly? RetentionUntil { get; init; }

    /// <summary>Gets when the batch was sealed.</summary>
    public DateTime? SealedAt { get; init; }

    /// <summary>Gets when the batch was handed to the conservator.</summary>
    public DateTime? DispatchedAt { get; init; }

    /// <summary>Gets when the batch was created.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets a value indicating whether the batch carries a time stamp.</summary>
    public bool HasTimestamp { get; init; }

    /// <summary>Gets a value indicating whether the conservator gave a receipt.</summary>
    public bool HasRdv { get; init; }

    /// <summary>Gets the documents; only the reading of one batch carries them.</summary>
    public IReadOnlyList<PreservationItemDto>? Items { get; init; }
}
