// <copyright file="TechnicalDocumentVersion.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Plm;

/// <summary>One immutable, checksummed file of a technical document.</summary>
public sealed class TechnicalDocumentVersion : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the document.</summary>
    public Guid DocumentId { get; set; }

    /// <summary>Gets or sets the version number.</summary>
    public int Version { get; set; }

    /// <summary>Gets or sets the client file name.</summary>
    public string FileName { get; set; } = string.Empty;

    /// <summary>Gets or sets the lower case extension without dot.</summary>
    public string Extension { get; set; } = string.Empty;

    /// <summary>Gets or sets the MIME type.</summary>
    public string? MimeType { get; set; }

    /// <summary>Gets or sets the size in bytes.</summary>
    public long SizeBytes { get; set; }

    /// <summary>Gets or sets the SHA-256 checksum in lower case hexadecimal.</summary>
    public string ChecksumSha256 { get; set; } = string.Empty;

    /// <summary>Gets or sets the storage path, never exposed to clients.</summary>
    public string StoragePath { get; set; } = string.Empty;

    /// <summary>Gets or sets the note of the change.</summary>
    public string? ChangeNote { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
