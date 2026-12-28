// <copyright file="AssociationEnrolmentApplication.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>
/// What an applicant submitted; the payload is protected ("assoc_enrolment_applications").
/// </summary>
public sealed class AssociationEnrolmentApplication : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Received.</summary>
    public const string SubmittedStatus = "submitted";

    /// <summary>Waiting for the board.</summary>
    public const string PendingBoardStatus = "pending_board";

    /// <summary>Approved.</summary>
    public const string ApprovedStatus = "approved";

    /// <summary>Rejected.</summary>
    public const string RejectedStatus = "rejected";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the form identifier.</summary>
    public Guid FormId { get; set; }

    /// <summary>Gets or sets the member identifier.</summary>
    public Guid? MemberId { get; set; }

    /// <summary>Gets or sets the membership identifier.</summary>
    public Guid? MembershipId { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = SubmittedStatus;

    /// <summary>Gets or sets the protected form data.</summary>
    public string PayloadProtected { get; set; } = string.Empty;

    /// <summary>Gets or sets the SHA-256 hash of the tracking code.</summary>
    public string TrackingHash { get; set; } = string.Empty;

    /// <summary>Gets or sets the decision reference.</summary>
    public string? DecisionReference { get; set; }

    /// <summary>Gets or sets the deciding user.</summary>
    public Guid? DecidedBy { get; set; }

    /// <summary>Gets or sets the decision time.</summary>
    public DateTime? DecidedAt { get; set; }

    /// <summary>Gets or sets the decision notes.</summary>
    public string? DecisionNotes { get; set; }

    /// <summary>Gets or sets the client address.</summary>
    public string? SubmittedIp { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
