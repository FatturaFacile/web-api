// <copyright file="StatutoryArtifactDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>A document of a dossier.</summary>
public sealed record StatutoryArtifactDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the dossier.</summary>
    public Guid DossierId { get; init; }

    /// <summary>Gets the kind.</summary>
    public string Kind { get; init; } = string.Empty;

    /// <summary>Gets the download name.</summary>
    public string FileName { get; init; } = string.Empty;

    /// <summary>Gets the media type.</summary>
    public string MimeType { get; init; } = string.Empty;

    /// <summary>Gets the size.</summary>
    public long SizeBytes { get; init; }

    /// <summary>Gets the SHA-256 of the content.</summary>
    public string Sha256 { get; init; } = string.Empty;

    /// <summary>Gets the PDF/A level; <see langword="null"/> when none is claimed.</summary>
    public string? PdfaConformance { get; init; }

    /// <summary>Gets the last verification.</summary>
    public ArtifactVerificationDto? Verification { get; init; }

    /// <summary>Gets when the document was produced.</summary>
    public DateTime? CreatedAt { get; init; }
}
