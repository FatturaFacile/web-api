// <copyright file="DisposalCandidateDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>A closed package whose disposal can be proposed, or the reason why not yet.</summary>
public sealed record DisposalCandidateDto
{
    /// <summary>Gets the package.</summary>
    public Guid PackageId { get; init; }

    /// <summary>Gets the name of the package.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the class of document.</summary>
    public string DocumentClass { get; init; } = string.Empty;

    /// <summary>Gets how many documents the package holds.</summary>
    public int ItemsCount { get; init; }

    /// <summary>Gets the size of the documents, in bytes.</summary>
    public long TotalBytes { get; init; }

    /// <summary>Gets when the package was closed.</summary>
    public DateTime? ClosedAt { get; init; }

    /// <summary>Gets the day the retention ends.</summary>
    public DateOnly RetentionUntil { get; init; }

    /// <summary>Gets the day the package may be disposed of.</summary>
    public DateOnly ExpiryDate { get; init; }

    /// <summary>Gets a value indicating whether a disposal can be proposed now.</summary>
    public bool Eligible { get; init; }

    /// <summary>Gets why the package cannot be disposed of yet: legal_hold, proposal_open or retention_running.</summary>
    public string? BlockedReason { get; init; }
}
