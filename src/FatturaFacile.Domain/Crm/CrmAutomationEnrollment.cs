// <copyright file="CrmAutomationEnrollment.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Crm;

/// <summary>A contact or lead enrolled in a sequence.</summary>
public sealed class CrmAutomationEnrollment : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>Gets the tenant.</summary>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the sequence.</summary>
    public Guid SequenceId { get; set; }

    /// <summary>Gets or sets the contact.</summary>
    public Guid? ContactId { get; set; }

    /// <summary>Gets or sets the lead.</summary>
    public Guid? LeadId { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = CrmEnrollmentStatuses.Active;

    /// <summary>Gets or sets the position of the next step.</summary>
    public int CurrentPosition { get; set; }

    /// <summary>Gets or sets when the next step is due.</summary>
    public DateTime? NextRunAt { get; set; }

    /// <summary>Gets or sets why the enrolment left the sequence.</summary>
    public string? ExitReason { get; set; }

    /// <summary>Gets or sets when the subject was enrolled.</summary>
    public DateTime EnrolledAt { get; set; }

    /// <summary>Gets or sets when the enrolment ended.</summary>
    public DateTime? FinishedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
