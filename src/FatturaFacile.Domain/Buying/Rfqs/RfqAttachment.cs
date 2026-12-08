// <copyright file="RfqAttachment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Buying.Rfqs;

/// <summary>
/// A file attached to an RFQ; the content lives in the attachment store.
/// </summary>
public sealed class RfqAttachment : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>
    /// Initializes a new instance of the <see cref="RfqAttachment"/> class.
    /// </summary>
    /// <param name="rfqId">The RFQ.</param>
    /// <param name="fileName">The sanitized file name.</param>
    /// <param name="mimeType">The MIME type.</param>
    /// <param name="sizeBytes">The size in bytes.</param>
    /// <param name="storagePath">The storage path.</param>
    /// <param name="sha256">The SHA-256 of the content.</param>
    public RfqAttachment(Guid rfqId, string fileName, string mimeType, long sizeBytes, string storagePath, string sha256)
    {
        RfqId = rfqId;
        FileName = fileName;
        MimeType = mimeType;
        FileSizeBytes = sizeBytes;
        StoragePath = storagePath;
        Sha256Hash = sha256;
    }

    private RfqAttachment()
    {
        FileName = string.Empty;
        MimeType = string.Empty;
        StoragePath = string.Empty;
        Sha256Hash = string.Empty;
    }

    /// <summary>
    /// Gets the owning tenant.
    /// </summary>
    public Guid? TenantId { get; private set; }

    /// <summary>
    /// Gets the RFQ.
    /// </summary>
    public Guid RfqId { get; }

    /// <summary>
    /// Gets the file name.
    /// </summary>
    public string FileName { get; }

    /// <summary>
    /// Gets the MIME type.
    /// </summary>
    public string MimeType { get; }

    /// <summary>
    /// Gets the size in bytes.
    /// </summary>
    public long FileSizeBytes { get; }

    /// <summary>
    /// Gets the storage path.
    /// </summary>
    public string StoragePath { get; }

    /// <summary>
    /// Gets the SHA-256 of the content.
    /// </summary>
    public string Sha256Hash { get; }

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
