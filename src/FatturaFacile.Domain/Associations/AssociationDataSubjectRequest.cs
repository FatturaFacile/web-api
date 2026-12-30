// <copyright file="AssociationDataSubjectRequest.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>
/// A request of a data subject to exercise a right, with the deadline to answer and the outcome ("assoc_data_subject_requests").
/// </summary>
public sealed class AssociationDataSubjectRequest : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The status of a request just received.</summary>
    public const string ReceivedStatus = "received";

    /// <summary>The status of a request being handled.</summary>
    public const string InProgressStatus = "in_progress";

    /// <summary>The status of a request whose deadline was extended.</summary>
    public const string ExtendedStatus = "extended";

    /// <summary>The status of a completed request.</summary>
    public const string CompletedStatus = "completed";

    /// <summary>The status of a rejected request.</summary>
    public const string RejectedStatus = "rejected";

    /// <summary>The right of erasure.</summary>
    public const string ErasureKind = "erasure";

    /// <summary>The right of restriction.</summary>
    public const string RestrictionKind = "restriction";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the right exercised.</summary>
    public string Kind { get; set; } = "access";

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = ReceivedStatus;

    /// <summary>Gets or sets the person of the registry.</summary>
    public Guid? MemberId { get; set; }

    /// <summary>Gets or sets the encrypted name of the requester.</summary>
    public string RequesterNameProtected { get; set; } = string.Empty;

    /// <summary>Gets or sets the encrypted contact of the requester.</summary>
    public string? RequesterContactProtected { get; set; }

    /// <summary>Gets or sets the encrypted details.</summary>
    public string? DetailsProtected { get; set; }

    /// <summary>Gets or sets the encrypted outcome.</summary>
    public string? OutcomeProtected { get; set; }

    /// <summary>Gets or sets when the request arrived (UTC).</summary>
    public DateTime ReceivedAt { get; set; }

    /// <summary>Gets or sets the deadline, one month after receipt.</summary>
    public DateOnly DueOn { get; set; }

    /// <summary>Gets or sets the extended deadline.</summary>
    public DateOnly? ExtendedDueOn { get; set; }

    /// <summary>Gets or sets why the deadline was extended.</summary>
    public string? ExtensionReason { get; set; }

    /// <summary>Gets or sets the report of the erasure as JSON; it holds no personal data.</summary>
    public string? ErasureReport { get; set; }

    /// <summary>Gets or sets the user who closed the request.</summary>
    public Guid? HandledBy { get; set; }

    /// <summary>Gets or sets when the request was closed (UTC).</summary>
    public DateTime? CompletedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
