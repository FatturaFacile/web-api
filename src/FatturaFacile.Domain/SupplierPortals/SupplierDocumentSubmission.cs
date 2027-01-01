// <copyright file="SupplierDocumentSubmission.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.SupplierPortals;

/// <summary>A document a supplier provided for a requirement.</summary>
public sealed class SupplierDocumentSubmission : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the supplier.</summary>
    public Guid SupplierId { get; set; }

    /// <summary>Gets or sets the requirement.</summary>
    public Guid RequirementId { get; set; }

    /// <summary>Gets or sets the pending, accepted or rejected.</summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>Gets or sets the document reference.</summary>
    public string? Reference { get; set; }

    /// <summary>Gets or sets the issue date.</summary>
    public DateOnly? IssuedAt { get; set; }

    /// <summary>Gets or sets the expiry date.</summary>
    public DateOnly? ExpiresAt { get; set; }

    /// <summary>Gets or sets the notes.</summary>
    public string? Notes { get; set; }

    /// <summary>Gets or sets the storage path.</summary>
    public string? FilePath { get; set; }

    /// <summary>Gets or sets the file name.</summary>
    public string? OriginalName { get; set; }

    /// <summary>Gets or sets the media type.</summary>
    public string? MimeType { get; set; }

    /// <summary>Gets or sets the size in bytes.</summary>
    public long? FileSize { get; set; }

    /// <summary>Gets or sets the buyer or portal.</summary>
    public string SubmittedVia { get; set; } = string.Empty;

    /// <summary>Gets or sets the review time.</summary>
    public DateTime? ReviewedAt { get; set; }

    /// <summary>Gets or sets the reviewer.</summary>
    public Guid? ReviewedBy { get; set; }

    /// <summary>Gets or sets the rejection reason.</summary>
    public string? RejectionReason { get; set; }

    /// <summary>Gets or sets what the reviewer noted for the buyer.</summary>
    public string? ReviewerNotes { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
