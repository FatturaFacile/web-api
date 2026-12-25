// <copyright file="StatutoryArtifact.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.StatutoryFinancials;

/// <summary>A document produced for a dossier (table "sfs_artifacts"); the content is kept in the file store.</summary>
public sealed class StatutoryArtifact : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the dossier.</summary>
    public Guid DossierId { get; set; }

    /// <summary>Gets or sets the kind: the XBRL instance or a deposit document.</summary>
    public string Kind { get; set; } = string.Empty;

    /// <summary>Gets or sets the download name.</summary>
    public string FileName { get; set; } = string.Empty;

    /// <summary>Gets or sets the media type.</summary>
    public string MimeType { get; set; } = string.Empty;

    /// <summary>Gets or sets the size of the stored content.</summary>
    public long SizeBytes { get; set; }

    /// <summary>Gets or sets the SHA-256 of the stored content, lower case hexadecimal.</summary>
    public string Sha256 { get; set; } = string.Empty;

    /// <summary>Gets or sets the path in the file store.</summary>
    public string StoragePath { get; set; } = string.Empty;

    /// <summary>Gets or sets the PDF/A level the content conforms to; <see langword="null"/> when none is claimed.</summary>
    public string? PdfaConformance { get; set; }

    /// <summary>Gets or sets the outcome of the last verification (JSON).</summary>
    public string? VerificationJson { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
