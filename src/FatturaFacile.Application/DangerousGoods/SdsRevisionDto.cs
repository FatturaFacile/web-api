// <copyright file="SdsRevisionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DangerousGoods;

/// <summary>A revision of a safety data sheet.</summary>
public sealed record SdsRevisionDto
{
    /// <summary>Gets the Id value.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the ProductId value.</summary>
    public Guid ProductId { get; init; }

    /// <summary>Gets the VersionNumber value.</summary>
    public string VersionNumber { get; init; } = string.Empty;

    /// <summary>Gets the RevisionDate value.</summary>
    public DateOnly RevisionDate { get; init; }

    /// <summary>Gets the EffectiveDate value.</summary>
    public DateOnly? EffectiveDate { get; init; }

    /// <summary>Gets the Language value.</summary>
    public string Language { get; init; } = string.Empty;

    /// <summary>Gets the FileName value.</summary>
    public string FileName { get; init; } = string.Empty;

    /// <summary>Gets the FileHashSha256 value.</summary>
    public string FileHashSha256 { get; init; } = string.Empty;

    /// <summary>Gets a value indicating whether the ReachCompliant value.</summary>
    public bool ReachCompliant { get; init; }

    /// <summary>Gets a value indicating whether the OpchimCompliant value.</summary>
    public bool OpchimCompliant { get; init; }

    /// <summary>Gets a value indicating whether the IsExtendedSds value.</summary>
    public bool IsExtendedSds { get; init; }

    /// <summary>Gets the ChangeSummary value.</summary>
    public string? ChangeSummary { get; init; }

    /// <summary>Gets the Status value.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the PublishedByUserId value.</summary>
    public Guid? PublishedByUserId { get; init; }

    /// <summary>Gets the PublishedAt value.</summary>
    public DateTime? PublishedAt { get; init; }
}
