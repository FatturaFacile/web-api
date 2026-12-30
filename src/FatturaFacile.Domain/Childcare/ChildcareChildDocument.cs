// <copyright file="ChildcareChildDocument.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Childcare;

/// <summary>A document in the virtual folder of a child (table "cc_child_documents"). The file content is stored encrypted.</summary>
public sealed class ChildcareChildDocument : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the child.</summary>
    public Guid ChildId { get; set; }

    /// <summary>Gets or sets the form it answers.</summary>
    public Guid? RequirementId { get; set; }

    /// <summary>Gets or sets the title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the status (see <see cref="ChildcareDocumentStatuses"/>).</summary>
    public string Status { get; set; } = ChildcareDocumentStatuses.Requested;

    /// <summary>Gets or sets the path of the stored file.</summary>
    public string? FilePath { get; set; }

    /// <summary>Gets or sets the content type.</summary>
    public string? MimeType { get; set; }

    /// <summary>Gets or sets the SHA-256 of the file.</summary>
    public string? FileHash { get; set; }

    /// <summary>Gets or sets the encrypted name of the signer.</summary>
    public string? SignedNameProtected { get; set; }

    /// <summary>Gets or sets when it was signed.</summary>
    public DateTime? SignedAt { get; set; }

    /// <summary>Gets or sets the family contact who signed.</summary>
    public Guid? SignedByContactId { get; set; }

    /// <summary>Gets or sets the staff member who added it.</summary>
    public Guid? UploadedBy { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
