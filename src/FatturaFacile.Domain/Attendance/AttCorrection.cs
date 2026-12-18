// <copyright file="AttCorrection.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Attendance;

/// <summary>A justification of a missing or wrong punch (giustificativo di mancata timbratura); an approval writes the manual punch.</summary>
public sealed class AttCorrection : BaseEnterpriseEntity, ITenantEntity
{
    /// <summary>The requested event is the daily duration, not a punch.</summary>
    public const string SimplifiedDailyEntry = "simplified_daily_entry";

    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the person the correction is about.</summary>
    public Guid UserId { get; set; }

    /// <summary>Gets or sets the local day.</summary>
    public DateOnly WorkDate { get; set; }

    /// <summary>Gets or sets the requested event, one of the punch kinds or <see cref="SimplifiedDailyEntry"/>.</summary>
    public string RequestedEventType { get; set; } = AttPunchKinds.ClockIn;

    /// <summary>Gets or sets the requested instant, in UTC.</summary>
    public DateTime? RequestedTimestamp { get; set; }

    /// <summary>Gets or sets the requested duration of the day in minutes.</summary>
    public int? RequestedDurationMinutes { get; set; }

    /// <summary>Gets or sets the requested work mode.</summary>
    public string RequestedWorkMode { get; set; } = AttWorkModes.OnSiteOffice;

    /// <summary>Gets or sets the reason, one of <see cref="AttCorrectionReasons"/>.</summary>
    public string ReasonCode { get; set; } = AttCorrectionReasons.Other;

    /// <summary>Gets or sets the notes of the employee.</summary>
    public string? Notes { get; set; }

    /// <summary>Gets or sets the status, one of <see cref="AttCorrectionStatuses"/>.</summary>
    public string Status { get; set; } = AttCorrectionStatuses.Pending;

    /// <summary>Gets or sets who asked.</summary>
    public Guid? RequestedByUserId { get; set; }

    /// <summary>Gets or sets who decided.</summary>
    public Guid? ReviewedByUserId { get; set; }

    /// <summary>Gets or sets the instant of the decision, in UTC.</summary>
    public DateTime? ReviewedAt { get; set; }

    /// <summary>Gets or sets why the request was rejected.</summary>
    public string? RejectionReason { get; set; }

    /// <summary>Gets or sets the clock event, or the daily record, an approval wrote.</summary>
    public Guid? ResultingEventId { get; set; }

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
