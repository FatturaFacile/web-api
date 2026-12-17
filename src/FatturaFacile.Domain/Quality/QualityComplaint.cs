// <copyright file="QualityComplaint.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Quality;

/// <summary>A customer complaint: received, investigated, answered to the customer and closed, or rejected.</summary>
public sealed class QualityComplaint : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the number (CMP-YYYY-NNNN).</summary>
    public string Number { get; set; } = string.Empty;

    /// <summary>Gets or sets the customer name.</summary>
    public string CustomerName { get; set; } = string.Empty;

    /// <summary>Gets or sets the contact.</summary>
    public Guid? ContactId { get; set; }

    /// <summary>Gets or sets the day the complaint was received.</summary>
    public DateOnly ReceivedAt { get; set; }

    /// <summary>Gets or sets the channel.</summary>
    public string Channel { get; set; } = QualityVocabulary.EmailChannel;

    /// <summary>Gets or sets the customer reference.</summary>
    public string? Reference { get; set; }

    /// <summary>Gets or sets the product concerned.</summary>
    public string? ProductDescription { get; set; }

    /// <summary>Gets or sets the description.</summary>
    public string Description { get; set; } = string.Empty;

    /// <summary>Gets or sets the severity.</summary>
    public string Severity { get; set; } = QualityVocabulary.Minor;

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = QualityVocabulary.Received;

    /// <summary>Gets or sets the owner of the investigation.</summary>
    public Guid? OwnerId { get; set; }

    /// <summary>Gets or sets the root cause.</summary>
    public string? RootCause { get; set; }

    /// <summary>Gets or sets the linked non-conformity.</summary>
    public Guid? NonconformityId { get; set; }

    /// <summary>Gets or sets the linked corrective or preventive action.</summary>
    public Guid? CapaActionId { get; set; }

    /// <summary>Gets or sets the reply sent to the customer.</summary>
    public string? ReplyText { get; set; }

    /// <summary>Gets or sets when the customer was answered.</summary>
    public DateTime? RepliedAt { get; set; }

    /// <summary>Gets or sets who answered.</summary>
    public Guid? RepliedBy { get; set; }

    /// <summary>Gets or sets when the complaint was closed or rejected.</summary>
    public DateTime? ClosedAt { get; set; }

    /// <summary>Gets or sets who closed or rejected it.</summary>
    public Guid? ClosedBy { get; set; }

    /// <summary>Gets or sets the closure notes or the rejection reason.</summary>
    public string? ClosureNotes { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
