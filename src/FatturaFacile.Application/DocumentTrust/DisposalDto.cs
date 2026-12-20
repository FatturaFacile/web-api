// <copyright file="DisposalDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.DocumentTrust;

/// <summary>The record of a package whose files were destroyed.</summary>
public sealed record DisposalDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the package that was disposed of.</summary>
    public Guid PackageId { get; init; }

    /// <summary>Gets the proposal.</summary>
    public Guid ProposalId { get; init; }

    /// <summary>Gets the class of document.</summary>
    public string DocumentClass { get; init; } = string.Empty;

    /// <summary>Gets the name of the package.</summary>
    public string PackageName { get; init; } = string.Empty;

    /// <summary>Gets how many documents the package held.</summary>
    public int ItemsCount { get; init; }

    /// <summary>Gets the size of the documents, in bytes.</summary>
    public long TotalBytes { get; init; }

    /// <summary>Gets the day the retention was set to end.</summary>
    public DateOnly RetentionUntil { get; init; }

    /// <summary>Gets the day the retention ended.</summary>
    public DateOnly ExpiryDate { get; init; }

    /// <summary>Gets the SHA-256 of the manifest.</summary>
    public string ManifestSha256 { get; init; } = string.Empty;

    /// <summary>Gets the files that were destroyed.</summary>
    public IReadOnlyList<DisposalFileDto> Files { get; init; } = [];

    /// <summary>Gets who proposed the disposal.</summary>
    public Guid ProposedBy { get; init; }

    /// <summary>Gets who approved the disposal.</summary>
    public Guid ApprovedBy { get; init; }

    /// <summary>Gets who executed the disposal.</summary>
    public Guid ExecutedBy { get; init; }

    /// <summary>Gets when the disposal was executed.</summary>
    public DateTime ExecutedAt { get; init; }
}
