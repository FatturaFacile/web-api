// <copyright file="AssociationMeetingParticipant.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Associations;

/// <summary>
/// A member invited to or participating in a meeting ("assoc_meeting_participants").
/// </summary>
public sealed class AssociationMeetingParticipant : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the meeting identifier.</summary>
    public Guid MeetingId { get; set; }

    /// <summary>Gets or sets the member identifier.</summary>
    public Guid MemberId { get; set; }

    /// <summary>Gets or sets a value indicating whether the participant is eligible to vote.</summary>
    public bool IsEligibleVoter { get; set; } = true;

    /// <summary>Gets or sets the attendance status ("invited", "present", "absent", "proxy").</summary>
    public string Attendance { get; set; } = "invited";

    /// <summary>Gets or sets when attendance was recorded.</summary>
    public DateTime? AttendanceRecordedAt { get; set; }

    /// <summary>Gets or sets the participant identifier holding this participant's proxy, if any.</summary>
    public Guid? ProxyHolderId { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
