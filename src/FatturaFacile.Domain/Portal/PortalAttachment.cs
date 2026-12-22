// <copyright file="PortalAttachment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Portal;

/// <summary>
/// A file attachment linked to a customer-owned record (table "attachments").
/// </summary>
public sealed class PortalAttachment : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The maximum length of text fields.</summary>
    public const int TextMaxLength = 255;

    /// <summary>The maximum length of the storage path.</summary>
    public const int PathMaxLength = 500;

    /// <summary>
    /// Initializes a new instance of the <see cref="PortalAttachment"/> class.
    /// </summary>
    /// <param name="attachableType">The parent record type name or class.</param>
    /// <param name="attachableId">The parent record identifier.</param>
    /// <param name="originalName">The original file name.</param>
    /// <param name="storagePath">The relative storage path.</param>
    /// <param name="mimeType">The MIME content type.</param>
    /// <param name="sizeBytes">The file size in bytes.</param>
    public PortalAttachment(
        string attachableType,
        Guid attachableId,
        string originalName,
        string storagePath,
        string mimeType,
        long sizeBytes)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(attachableType);
        ArgumentException.ThrowIfNullOrWhiteSpace(originalName);
        ArgumentException.ThrowIfNullOrWhiteSpace(storagePath);
        ArgumentException.ThrowIfNullOrWhiteSpace(mimeType);
        AttachableType = attachableType;
        AttachableId = attachableId;
        OriginalName = originalName;
        StoragePath = storagePath;
        MimeType = mimeType;
        SizeBytes = sizeBytes;
    }

    /// <summary>Initializes a new instance of the <see cref="PortalAttachment"/> class for the persistence layer.</summary>
    private PortalAttachment()
    {
        AttachableType = string.Empty;
        OriginalName = string.Empty;
        StoragePath = string.Empty;
        MimeType = "application/octet-stream";
    }

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the parent record type.</summary>
    public string AttachableType { get; }

    /// <summary>Gets the parent record identifier.</summary>
    public Guid AttachableId { get; }

    /// <summary>Gets the original file name.</summary>
    public string OriginalName { get; }

    /// <summary>Gets the relative storage path.</summary>
    public string StoragePath { get; }

    /// <summary>Gets the MIME content type.</summary>
    public string MimeType { get; }

    /// <summary>Gets the file size in bytes.</summary>
    public long SizeBytes { get; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
