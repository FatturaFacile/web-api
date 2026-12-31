// <copyright file="AssociationMemberDocument.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>
/// A file of a member on private storage ("assoc_member_documents").
/// </summary>
public sealed class AssociationMemberDocument : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the member identifier.</summary>
    public Guid MemberId { get; set; }

    /// <summary>Gets or sets the title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the category.</summary>
    public string Category { get; set; } = "other";

    /// <summary>Gets or sets the relative storage path.</summary>
    public string Path { get; set; } = string.Empty;

    /// <summary>Gets or sets the original file name.</summary>
    public string OriginalName { get; set; } = string.Empty;

    /// <summary>Gets or sets the MIME type.</summary>
    public string? MimeType { get; set; }

    /// <summary>Gets or sets the size in bytes.</summary>
    public long Size { get; set; }

    /// <summary>Gets or sets the expiry date.</summary>
    public DateOnly? ExpiresOn { get; set; }

    /// <summary>Gets or sets a value indicating whether the member may see the file.</summary>
    public bool VisibleToMember { get; set; }

    /// <summary>Gets or sets the uploading user.</summary>
    public Guid? UploadedBy { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
