// <copyright file="ItalianPayrollDocument.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.ItalianPayroll;

/// <summary>A file of the Italian payroll kept in the encrypted vault of the company.</summary>
public sealed class ItalianPayrollDocument : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The disk of the files kept in the document vault.</summary>
    public const string VaultDisk = "vault";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the kind, one of <see cref="ItalianPayrollDocumentKinds"/>.</summary>
    public string Kind { get; set; } = string.Empty;

    /// <summary>Gets or sets where the file is kept.</summary>
    public string Disk { get; set; } = VaultDisk;

    /// <summary>Gets or sets the path of the file in the vault.</summary>
    public string Path { get; set; } = string.Empty;

    /// <summary>Gets or sets the SHA-256 of the content.</summary>
    public string Sha256 { get; set; } = string.Empty;

    /// <summary>Gets or sets the size of the file in bytes.</summary>
    public int SizeBytes { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
