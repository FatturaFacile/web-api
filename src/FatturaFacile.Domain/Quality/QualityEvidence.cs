// <copyright file="QualityEvidence.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Quality;

/// <summary>A photo or document attached to a non-conformity or to the implementation of an action.</summary>
public sealed class QualityEvidence : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the non-conformity.</summary>
    public Guid? NonconformityId { get; set; }

    /// <summary>Gets or sets the action.</summary>
    public Guid? CapaActionId { get; set; }

    /// <summary>Gets or sets the kind (photo or document).</summary>
    public string Kind { get; set; } = string.Empty;

    /// <summary>Gets or sets the storage path.</summary>
    public string Path { get; set; } = string.Empty;

    /// <summary>Gets or sets the uploaded file name.</summary>
    public string OriginalName { get; set; } = string.Empty;

    /// <summary>Gets or sets the content type.</summary>
    public string MimeType { get; set; } = string.Empty;

    /// <summary>Gets or sets the size in bytes.</summary>
    public long SizeBytes { get; set; }

    /// <summary>Gets or sets the caption.</summary>
    public string? Caption { get; set; }

    /// <summary>Gets or sets the uploading user.</summary>
    public Guid? UploadedBy { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
