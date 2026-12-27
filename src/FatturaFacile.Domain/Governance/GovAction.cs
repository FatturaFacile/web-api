// <copyright file="GovAction.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Governance;

/// <summary>A remediation action of a finding (table "gov_actions"); the owner completes it, somebody else verifies it.</summary>
public sealed class GovAction : BaseEnterpriseEntity, ITenantEntity, IOptimisticallyLocked
{
    /// <summary>Gets the owning tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets the version that stops concurrent changes from losing each other.</summary>
    public int LockVersion { get; }

    /// <summary>Gets or sets the finding it remedies.</summary>
    public Guid FindingId { get; set; }

    /// <summary>Gets or sets the progressive code.</summary>
    public string Code { get; set; } = string.Empty;

    /// <summary>Gets or sets the title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the member who carries it out.</summary>
    public Guid OwnerId { get; set; }

    /// <summary>Gets or sets the due date.</summary>
    public DateOnly DueDate { get; set; }

    /// <summary>Gets or sets the state.</summary>
    public string Status { get; set; } = GovActionStatuses.Open;

    /// <summary>Gets or sets when it was completed.</summary>
    public DateTime? CompletedAt { get; set; }

    /// <summary>Gets or sets who completed it.</summary>
    public Guid? CompletedBy { get; set; }

    /// <summary>Gets or sets the completion notes.</summary>
    public string? CompletionNotes { get; set; }

    /// <summary>Gets or sets when it was verified.</summary>
    public DateTime? VerifiedAt { get; set; }

    /// <summary>Gets or sets who verified it.</summary>
    public Guid? VerifiedBy { get; set; }

    /// <summary>Gets or sets the verification, rejection or cancellation notes.</summary>
    public string? VerificationNotes { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
