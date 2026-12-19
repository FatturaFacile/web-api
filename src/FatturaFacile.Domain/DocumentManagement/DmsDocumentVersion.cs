// <copyright file="DmsDocumentVersion.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.DocumentManagement;

/// <summary>One version of the file of a document.</summary>
public sealed class DmsDocumentVersion : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the document.</summary>
    public Guid DocumentId { get; set; }

    /// <summary>Gets or sets the number of the version, starting at 1.</summary>
    public int VersionNumber { get; set; }

    /// <summary>Gets or sets the vault file; empty when the version only points at an attachment.</summary>
    public Guid? BlobId { get; set; }

    /// <summary>Gets or sets the attachment the version was imported from.</summary>
    public Guid? AttachmentId { get; set; }

    /// <summary>Gets or sets the name of the uploaded file.</summary>
    public string OriginalName { get; set; } = string.Empty;

    /// <summary>Gets or sets the content type.</summary>
    public string MimeType { get; set; } = string.Empty;

    /// <summary>Gets or sets the size of the file, in bytes.</summary>
    public long SizeBytes { get; set; }

    /// <summary>Gets or sets the SHA-256 of the file, in lower case hexadecimal.</summary>
    public string Sha256 { get; set; } = string.Empty;

    /// <summary>Gets or sets the comment of the upload.</summary>
    public string? Comment { get; set; }

    /// <summary>Gets or sets who uploaded the version.</summary>
    public Guid? UploadedBy { get; set; }

    /// <summary>Gets or sets where the version came from: web, capture or attachment.</summary>
    public string Source { get; set; } = DmsSources.Web;

    /// <summary>Gets or sets a value indicating whether the version is locked against changes.</summary>
    public bool IsLocked { get; set; }

    /// <summary>Gets or sets the signature envelope that signed the version.</summary>
    public string? SignatureEnvelopeId { get; set; }

    /// <summary>Gets or sets the number of the version this one restores.</summary>
    public int? RestoredFromVersion { get; set; }

    /// <summary>Gets or sets the JSON object of the capture corrections, for scanned versions.</summary>
    public string? CaptureMetadataJson { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
