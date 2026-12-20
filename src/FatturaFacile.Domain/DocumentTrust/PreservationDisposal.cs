// <copyright file="PreservationDisposal.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.DocumentTrust;

/// <summary>The record that keeps the manifest and the list of files of a package after its files were destroyed.</summary>
public sealed class PreservationDisposal : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the package that was disposed of.</summary>
    public Guid PackageId { get; set; }

    /// <summary>Gets or sets the proposal that led to the disposal.</summary>
    public Guid ProposalId { get; set; }

    /// <summary>Gets or sets the class of document of the package.</summary>
    public string DocumentClass { get; set; } = string.Empty;

    /// <summary>Gets or sets the name of the package.</summary>
    public string PackageName { get; set; } = string.Empty;

    /// <summary>Gets or sets how many documents the package held.</summary>
    public int ItemsCount { get; set; }

    /// <summary>Gets or sets the size of the documents, in bytes.</summary>
    public long TotalBytes { get; set; }

    /// <summary>Gets or sets the day the retention was set to end.</summary>
    public DateOnly RetentionUntil { get; set; }

    /// <summary>Gets or sets the day the retention ended.</summary>
    public DateOnly ExpiryDate { get; set; }

    /// <summary>Gets or sets the SHA-256 of the manifest, in lower case hexadecimal.</summary>
    public string ManifestSha256 { get; set; } = string.Empty;

    /// <summary>Gets or sets the manifest of the package, as JSON.</summary>
    public string ManifestJson { get; set; } = string.Empty;

    /// <summary>Gets or sets the files that were destroyed, as a JSON array.</summary>
    public string FilesJson { get; set; } = "[]";

    /// <summary>Gets or sets who proposed the disposal.</summary>
    public Guid ProposedBy { get; set; }

    /// <summary>Gets or sets who approved the disposal.</summary>
    public Guid ApprovedBy { get; set; }

    /// <summary>Gets or sets who executed the disposal.</summary>
    public Guid ExecutedBy { get; set; }

    /// <summary>Gets or sets when the disposal was executed.</summary>
    public DateTime ExecutedAt { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
