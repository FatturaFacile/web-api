// <copyright file="DmsBlob.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.DocumentManagement;

/// <summary>An encrypted file in the vault of the document manager.</summary>
public sealed class DmsBlob : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The algorithm of the vault.</summary>
    public const string AesGcm = "AES-256-GCM";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets where the encrypted file lives, relative to the vault.</summary>
    public string StoragePath { get; set; } = string.Empty;

    /// <summary>Gets or sets the SHA-256 of the plain content, in lower case hexadecimal.</summary>
    public string Sha256 { get; set; } = string.Empty;

    /// <summary>Gets or sets the size of the plain content, in bytes.</summary>
    public long SizeBytes { get; set; }

    /// <summary>Gets or sets the size of the encrypted file, in bytes.</summary>
    public long EncryptedSizeBytes { get; set; }

    /// <summary>Gets or sets the algorithm that encrypted the file.</summary>
    public string Algorithm { get; set; } = AesGcm;

    /// <summary>Gets or sets the version of the key that encrypted the file.</summary>
    public int KeyVersion { get; set; } = 1;

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
