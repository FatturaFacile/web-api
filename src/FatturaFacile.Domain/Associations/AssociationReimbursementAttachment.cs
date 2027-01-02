// <copyright file="AssociationReimbursementAttachment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>A proof attached to a reimbursement, on the private store ("assoc_reimbursement_attachments").</summary>
public sealed class AssociationReimbursementAttachment : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the reimbursement.</summary>
    public Guid ReimbursementId { get; set; }

    /// <summary>Gets or sets the storage path.</summary>
    public string Path { get; set; } = string.Empty;

    /// <summary>Gets or sets the name of the uploaded file.</summary>
    public string OriginalName { get; set; } = string.Empty;

    /// <summary>Gets or sets the content type.</summary>
    public string? MimeType { get; set; }

    /// <summary>Gets or sets the size in bytes.</summary>
    public long Size { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
