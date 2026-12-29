// <copyright file="DeadlineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.CertifiedMail;

/// <summary>
/// A peremptory deadline.
/// </summary>
public sealed class DeadlineDto
{
    /// <summary>Gets or sets the identifier.</summary>
    public Guid Id { get; set; }

    /// <summary>Gets or sets the message.</summary>
    public Guid MessageId { get; set; }

    /// <summary>Gets or sets the subject of the message, on the deadline list.</summary>
    public string? MessageSubject { get; set; }

    /// <summary>Gets or sets the clause.</summary>
    public string ClauseExcerpt { get; set; } = string.Empty;

    /// <summary>Gets or sets the provision.</summary>
    public string RuleCode { get; set; } = string.Empty;

    /// <summary>Gets or sets the length.</summary>
    public int? OffsetValue { get; set; }

    /// <summary>Gets or sets the unit.</summary>
    public string OffsetUnit { get; set; } = string.Empty;

    /// <summary>Gets or sets the day of the notification.</summary>
    public DateOnly StartDate { get; set; }

    /// <summary>Gets or sets the arithmetic due date.</summary>
    public DateOnly? RawDueDate { get; set; }

    /// <summary>Gets or sets the end of the term.</summary>
    public DateTime DueAt { get; set; }

    /// <summary>Gets or sets a value indicating whether the calendar moved the date.</summary>
    public bool CalendarAdjusted { get; set; }

    /// <summary>Gets or sets the calendar.</summary>
    public string CalendarJurisdiction { get; set; } = string.Empty;

    /// <summary>Gets or sets the traffic light.</summary>
    public string UrgencyLevel { get; set; } = string.Empty;

    /// <summary>Gets or sets the days left.</summary>
    public int DaysRemaining { get; set; }

    /// <summary>Gets or sets a value indicating whether the act takes effect at once.</summary>
    public bool IsImmediate { get; set; }

    /// <summary>Gets or sets the status.</summary>
    public string Status { get; set; } = string.Empty;

    /// <summary>Gets or sets the acknowledgement.</summary>
    public DateTime? AcknowledgedAt { get; set; }

    /// <summary>Gets or sets the resolution.</summary>
    public DateTime? ResolvedAt { get; set; }

    /// <summary>Gets or sets the resolution note.</summary>
    public string? ResolutionNote { get; set; }

    /// <summary>Gets or sets the ERP task.</summary>
    public Guid? TaskId { get; set; }

    /// <summary>Gets or sets the escalation level.</summary>
    public int EscalationLevel { get; set; }

    /// <summary>Gets or sets the last escalation.</summary>
    public DateTime? EscalatedAt { get; set; }
}
