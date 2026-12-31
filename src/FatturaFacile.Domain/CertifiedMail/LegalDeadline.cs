// <copyright file="LegalDeadline.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.CertifiedMail;

/// <summary>
/// A term extracted from an act, computed from the date of delivery ("extracted_legal_deadlines").
/// </summary>
public sealed class LegalDeadline : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the message.</summary>
    public Guid MessageId { get; set; }

    /// <summary>Gets or sets the clause.</summary>
    public string ClauseExcerpt { get; set; } = string.Empty;

    /// <summary>Gets or sets the provision.</summary>
    public string RuleCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the length of the term.</summary>
    public int? OffsetValue { get; set; }

    /// <summary>Gets or sets the unit.</summary>
    public string OffsetUnit { get; set; } = CertifiedMailVocabulary.Days;

    /// <summary>Gets or sets the day of the notification.</summary>
    public DateOnly StartDate { get; set; }

    /// <summary>Gets or sets the calendar.</summary>
    public string CalendarJurisdiction { get; set; } = CertifiedMailVocabulary.Italy;

    /// <summary>Gets or sets the arithmetic due date.</summary>
    public DateOnly? RawDueDate { get; set; }

    /// <summary>Gets or sets the end of the term.</summary>
    public DateTime DueAt { get; set; }

    /// <summary>Gets or sets a value indicating whether the calendar moved the date.</summary>
    public bool CalendarAdjusted { get; set; }

    /// <summary>Gets or sets a value indicating whether the act takes effect at once.</summary>
    public bool IsImmediate { get; set; }

    /// <summary>Gets or sets the traffic light.</summary>
    public string UrgencyLevel { get; set; } = UrgencyLevels.NormalGreen;

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = CertifiedMailVocabulary.DeadlineOpen;

    /// <summary>Gets or sets the ERP task.</summary>
    public Guid? TaskId { get; set; }

    /// <summary>Gets or sets the who acknowledged.</summary>
    public Guid? AcknowledgedBy { get; set; }

    /// <summary>Gets or sets the when it was acknowledged.</summary>
    public DateTime? AcknowledgedAt { get; set; }

    /// <summary>Gets or sets the who resolved it.</summary>
    public Guid? ResolvedBy { get; set; }

    /// <summary>Gets or sets the when it was resolved.</summary>
    public DateTime? ResolvedAt { get; set; }

    /// <summary>Gets or sets the resolution note.</summary>
    public string? ResolutionNote { get; set; }

    /// <summary>Gets or sets the escalation level.</summary>
    public int EscalationLevel { get; set; }

    /// <summary>Gets or sets the last escalation.</summary>
    public DateTime? EscalatedAt { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
