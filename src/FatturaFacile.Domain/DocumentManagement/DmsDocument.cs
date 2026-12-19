// <copyright file="DmsDocument.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.DocumentManagement;

/// <summary>A document of the document manager.</summary>
public sealed class DmsDocument : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the folder.</summary>
    public Guid? FolderId { get; set; }

    /// <summary>Gets or sets the retention policy.</summary>
    public Guid? RetentionPolicyId { get; set; }

    /// <summary>Gets or sets the title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the type of the document.</summary>
    public string? DocumentType { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = "active";

    /// <summary>Gets or sets the number of the current version; 0 while the document has no file.</summary>
    public int CurrentVersion { get; set; }

    /// <summary>Gets or sets the JSON list of the roles allowed to see the document; an empty list opens it to every role.</summary>
    public string AccessRolesJson { get; set; } = "[]";

    /// <summary>Gets or sets the JSON object of the free metadata.</summary>
    public string MetadataJson { get; set; } = "{}";

    /// <summary>Gets or sets the text the search runs on.</summary>
    public string SearchText { get; set; } = string.Empty;

    /// <summary>Gets or sets the day until which the document must be kept.</summary>
    public DateOnly? RetentionUntil { get; set; }

    /// <summary>Gets or sets a value indicating whether a legal hold freezes the document.</summary>
    public bool LegalHold { get; set; }

    /// <summary>Gets or sets why the legal hold was placed.</summary>
    public string? LegalHoldReason { get; set; }

    /// <summary>Gets or sets when the legal hold was placed.</summary>
    public DateTime? LegalHoldAt { get; set; }

    /// <summary>Gets or sets who placed the legal hold.</summary>
    public Guid? LegalHoldBy { get; set; }

    /// <summary>Gets or sets who checked the document out.</summary>
    public Guid? CheckedOutBy { get; set; }

    /// <summary>Gets or sets when the document was checked out.</summary>
    public DateTime? CheckedOutAt { get; set; }

    /// <summary>Gets or sets the note of the check-out.</summary>
    public string? CheckoutNote { get; set; }

    /// <summary>Gets or sets when the check-out lock expires.</summary>
    public DateTime? LockExpiresAt { get; set; }

    /// <summary>Gets or sets a value indicating whether only managers and the confidential roles see the document.</summary>
    public bool IsConfidential { get; set; }

    /// <summary>Gets or sets where the document came from.</summary>
    public string Source { get; set; } = "web";

    /// <summary>Gets or sets the text read by the OCR.</summary>
    public string? OcrText { get; set; }

    /// <summary>Sets the company that owns the row.</summary>
    /// <param name="tenantId">The company.</param>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
