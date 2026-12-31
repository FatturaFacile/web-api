// <copyright file="CertifiedMessageAttachment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.CertifiedMail;

/// <summary>
/// A file of a certified message ("certified_message_attachments").
/// </summary>
public sealed class CertifiedMessageAttachment : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the message.</summary>
    public Guid MessageId { get; set; }

    /// <summary>Gets or sets the file name.</summary>
    public string FileName { get; set; } = string.Empty;

    /// <summary>Gets or sets the media type.</summary>
    public string? MimeType { get; set; }

    /// <summary>Gets or sets the size in bytes.</summary>
    public long SizeBytes { get; set; }

    /// <summary>Gets or sets the checksum.</summary>
    public string Sha256 { get; set; } = string.Empty;

    /// <summary>Gets or sets the stored path.</summary>
    public string StoragePath { get; set; } = string.Empty;

    /// <summary>Gets or sets the extracted text.</summary>
    public string? ExtractedText { get; set; }

    /// <summary>Gets or sets the attachment kind.</summary>
    public string Kind { get; set; } = CertifiedMailVocabulary.AttachmentFile;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
