// <copyright file="ManufacturingEngineeringChange.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Manufacturing;

/// <summary>An engineering change order on a bill of materials revision.</summary>
public sealed class ManufacturingEngineeringChange : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Not yet submitted.</summary>
    public const string Draft = "draft";

    /// <summary>Waiting for the approval.</summary>
    public const string Submitted = "submitted";

    /// <summary>Approved, not yet implemented.</summary>
    public const string Approved = "approved";

    /// <summary>Rejected.</summary>
    public const string Rejected = "rejected";

    /// <summary>Released as a new revision.</summary>
    public const string Implemented = "implemented";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the number.</summary>
    public string EcoNumber { get; set; } = string.Empty;

    /// <summary>Gets or sets the title.</summary>
    public string Title { get; set; } = string.Empty;

    /// <summary>Gets or sets the reason.</summary>
    public string Reason { get; set; } = string.Empty;

    /// <summary>Gets or sets the description.</summary>
    public string? Description { get; set; }

    /// <summary>Gets or sets the kind of change.</summary>
    public string ChangeType { get; set; } = "bom_change";

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = Draft;

    /// <summary>Gets or sets the changed revision.</summary>
    public Guid BomId { get; set; }

    /// <summary>Gets or sets the revision that results from the change.</summary>
    public Guid? ResultingBomId { get; set; }

    /// <summary>Gets or sets the first day of validity of the change.</summary>
    public DateOnly EffectiveDate { get; set; }

    /// <summary>Gets or sets the requester.</summary>
    public Guid? RequestedBy { get; set; }

    /// <summary>Gets or sets the submission moment.</summary>
    public DateTime? SubmittedAt { get; set; }

    /// <summary>Gets or sets the approver.</summary>
    public Guid? ApprovedBy { get; set; }

    /// <summary>Gets or sets the approval moment.</summary>
    public DateTime? ApprovedAt { get; set; }

    /// <summary>Gets or sets who rejected.</summary>
    public Guid? RejectedBy { get; set; }

    /// <summary>Gets or sets the rejection moment.</summary>
    public DateTime? RejectedAt { get; set; }

    /// <summary>Gets or sets the rejection reason.</summary>
    public string? RejectionReason { get; set; }

    /// <summary>Gets or sets the implementation moment.</summary>
    public DateTime? ImplementedAt { get; set; }

    /// <summary>Gets or sets the requested component changes, as JSON.</summary>
    public string ChangePayload { get; set; } = "{}";

    /// <summary>Gets or sets the structural diff, as JSON.</summary>
    public string? DiffPayload { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
