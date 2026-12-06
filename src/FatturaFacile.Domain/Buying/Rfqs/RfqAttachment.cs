// <copyright file="RfqAttachment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Buying.Rfqs;

/// <summary>
/// A file attached to an RFQ; the content lives in the attachment store.
/// </summary>
/// <param name="rfqId">The RFQ.</param>
/// <param name="fileName">The sanitized file name.</param>
/// <param name="mimeType">The MIME type.</param>
/// <param name="sizeBytes">The size in bytes.</param>
/// <param name="storagePath">The storage path.</param>
/// <param name="sha256">The SHA-256 of the content.</param>
public sealed class RfqAttachment(Guid rfqId, string fileName, string mimeType, long sizeBytes, string storagePath, string sha256) : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// Gets the owning tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the RFQ.
    /// </summary>
    public Guid RfqId { get; } = rfqId;

    /// <summary>
    /// Gets the file name.
    /// </summary>
    public string FileName { get; } = fileName;

    /// <summary>
    /// Gets the MIME type.
    /// </summary>
    public string MimeType { get; } = mimeType;

    /// <summary>
    /// Gets the size in bytes.
    /// </summary>
    public long FileSizeBytes { get; } = sizeBytes;

    /// <summary>
    /// Gets the storage path.
    /// </summary>
    public string StoragePath { get; } = storagePath;

    /// <summary>
    /// Gets the SHA-256 of the content.
    /// </summary>
    public string Sha256Hash { get; } = sha256;

    /// <summary>
    /// Gets a value indicating whether suppliers see the file.
    /// </summary>
    public bool IsVisibleToSuppliers { get; private set; } = true;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;

    /// <summary>
    /// Sets the supplier visibility.
    /// </summary>
    /// <param name="visible">The flag.</param>
    public void SetVisibility(bool visible) => IsVisibleToSuppliers = visible;
}
