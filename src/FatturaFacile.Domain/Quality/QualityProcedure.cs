// <copyright file="QualityProcedure.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Quality;

/// <summary>A version of a controlled procedure with its approval.</summary>
public sealed class QualityProcedure : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the code, shared by the versions.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the version, starting at 1.</summary>
    public int Version { get; set; }

    /// <summary>Gets or sets the title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the text of the procedure.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the owner.</summary>
    public Guid? OwnerId { get; set; }

    /// <summary>Gets or sets the author of this version.</summary>
    public Guid? AuthorId { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = QualityVocabulary.Draft;

    /// <summary>Gets or sets when this version became effective.</summary>
    public DateOnly? EffectiveDate { get; set; }

    /// <summary>Gets or sets when the procedure must be reviewed.</summary>
    public DateOnly? ReviewDueDate { get; set; }

    /// <summary>Gets or sets when it was submitted (UTC).</summary>
    public DateTime? SubmittedAt { get; set; }

    /// <summary>Gets or sets when it was approved (UTC).</summary>
    public DateTime? ApprovedAt { get; set; }

    /// <summary>Gets or sets who approved it.</summary>
    public Guid? ApprovedBy { get; set; }

    /// <summary>Gets or sets when it was rejected (UTC).</summary>
    public DateTime? RejectedAt { get; set; }

    /// <summary>Gets or sets who rejected it.</summary>
    public Guid? RejectedBy { get; set; }

    /// <summary>Gets or sets why it was rejected.</summary>
    public string? RejectionReason { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
