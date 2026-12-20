// <copyright file="PreservationPackageDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>A preservation package.</summary>
public sealed record PreservationPackageDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the class of document the package keeps.</summary>
    public string DocumentClass { get; init; } = string.Empty;

    /// <summary>Gets the state: open, closed or disposed.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the first day of the period.</summary>
    public DateOnly? PeriodFrom { get; init; }

    /// <summary>Gets the last day of the period.</summary>
    public DateOnly? PeriodTo { get; init; }

    /// <summary>Gets the number of documents.</summary>
    public int ItemsCount { get; init; }

    /// <summary>Gets the size of the documents, in bytes.</summary>
    public long TotalBytes { get; init; }

    /// <summary>Gets the years of retention.</summary>
    public int? RetentionYears { get; init; }

    /// <summary>Gets where the retention comes from.</summary>
    public string? RetentionSource { get; init; }

    /// <summary>Gets the day the retention ends.</summary>
    public DateOnly? RetentionUntil { get; init; }

    /// <summary>Gets the SHA-256 of the manifest, set when the package is closed.</summary>
    public string? PackageHash { get; init; }

    /// <summary>Gets when the package was closed.</summary>
    public DateTime? ClosedAt { get; init; }

    /// <summary>Gets the time stamp provider.</summary>
    public string? TimestampProvider { get; init; }

    /// <summary>Gets the time stamp token.</summary>
    public string? TimestampToken { get; init; }

    /// <summary>Gets a value indicating whether the time stamp is qualified.</summary>
    public bool TimestampQualified { get; init; }

    /// <summary>Gets when the package was time stamped.</summary>
    public DateTime? TimestampedAt { get; init; }

    /// <summary>Gets when the package was created.</summary>
    public DateTime? CreatedAt { get; init; }

    /// <summary>Gets when the package was disposed of.</summary>
    public DateTime? DisposedAt { get; init; }

    /// <summary>Gets a value indicating whether a legal hold is in force.</summary>
    public bool OnLegalHold { get; init; }

    /// <summary>Gets the latest integrity check.</summary>
    public PreservationVerificationDto? LastVerification { get; init; }

    /// <summary>Gets the documents; only the detail of a package lists them.</summary>
    public IReadOnlyList<PreservationItemDto>? Items { get; init; }
}
