// <copyright file="AssociationEnrolmentUpload.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>
/// A file uploaded with an application ("assoc_enrolment_uploads").
/// </summary>
public sealed class AssociationEnrolmentUpload : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the application identifier.</summary>
    public Guid ApplicationId { get; set; }

    /// <summary>Gets or sets the form document identifier.</summary>
    public Guid FormDocumentId { get; set; }

    /// <summary>Gets or sets the relative storage path.</summary>
    public string Path { get; set; } = string.Empty;

    /// <summary>Gets or sets the original file name.</summary>
    public string OriginalName { get; set; } = string.Empty;

    /// <summary>Gets or sets the MIME type.</summary>
    public string? MimeType { get; set; }

    /// <summary>Gets or sets the size in bytes.</summary>
    public long Size { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
