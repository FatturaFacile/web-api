// <copyright file="AttTimesheet.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Primitives;

namespace FatturaFacile.Domain.Attendance;

/// <summary>
/// The computed summary of one working day of an employee, rebuilt from the punches and the daily durations after every change until the
/// month is closed for payroll.
/// </summary>
public sealed class AttTimesheet : BaseEnterpriseEntity, ITenantEntity
{
    /// <inheritdoc/>
    public Guid? TenantId { get; private set; }

    /// <summary>Gets or sets the person.</summary>
    public Guid UserId { get; set; }

    /// <summary>Gets or sets the local day.</summary>
    public DateOnly WorkDate { get; set; }

    /// <summary>Gets or sets the labour regime, CH or IT.</summary>
    public string Jurisdiction { get; set; } = AttJurisdictions.Switzerland;

    /// <summary>Gets or sets the recording regime, one of <see cref="AttRecordingRegimes"/>, null for Italy.</summary>
    public string? SecoRegime { get; set; }

    /// <summary>Gets or sets the work mode of the day, null without punches.</summary>
    public string? WorkMode { get; set; }

    /// <summary>Gets or sets the first clock in, in UTC.</summary>
    public DateTime? FirstClockInAt { get; set; }

    /// <summary>Gets or sets the last clock out, in UTC.</summary>
    public DateTime? LastClockOutAt { get; set; }

    /// <summary>Gets or sets the minutes the employee owes.</summary>
    public int ScheduledMinutes { get; set; }

    /// <summary>Gets or sets the worked minutes after the deduction of a missing break.</summary>
    public int ActualWorkedMinutes { get; set; }

    /// <summary>Gets or sets the minutes of break.</summary>
    public int BreakMinutes { get; set; }

    /// <summary>Gets or sets the missing break deducted from the worked time.</summary>
    public int MandatoryUnpaidBreakDeductedMinutes { get; set; }

    /// <summary>Gets or sets the difference between the worked and the scheduled minutes.</summary>
    public int DeltaFlextimeMinutes { get; set; }

    /// <summary>Gets or sets the contractual overtime (art. 321c CO).</summary>
    public int SwissUeberstundenMinutes { get; set; }

    /// <summary>Gets or sets the statutory overtime (art. 12 and 13 ArG).</summary>
    public int SwissUeberzeitMinutes { get; set; }

    /// <summary>Gets or sets the Italian overtime.</summary>
    public int ItalianOvertimeMinutes { get; set; }

    /// <summary>Gets or sets the overtime approved at the monthly close.</summary>
    public int ApprovedOvertimeMinutes { get; set; }

    /// <summary>Gets or sets how the approved overtime is compensated, one of <see cref="AttCompensationModes"/>.</summary>
    public string? OvertimeCompensationMode { get; set; }

    /// <summary>Gets or sets the minutes worked at night.</summary>
    public int NightShiftMinutes { get; set; }

    /// <summary>Gets or sets the minutes worked on a Sunday or a public holiday.</summary>
    public int SundayHolidayMinutes { get; set; }

    /// <summary>Gets or sets a value indicating whether the day earns a meal voucher.</summary>
    public bool MealVoucherEligible { get; set; }

    /// <summary>Gets or sets the compliance status, one of <see cref="AttComplianceStatuses"/>.</summary>
    public string ComplianceStatus { get; set; } = AttComplianceStatuses.Compliant;

    /// <summary>Gets or sets the findings of the evaluation, as JSON.</summary>
    public string? ComplianceAnomalies { get; set; }

    /// <summary>Gets or sets the status, one of <see cref="AttTimesheetStatuses"/>.</summary>
    public string Status { get; set; } = AttTimesheetStatuses.Open;

    /// <summary>Gets or sets the instant the day was validated, in UTC.</summary>
    public DateTime? ValidatedAt { get; set; }

    /// <summary>Gets or sets who validated the day.</summary>
    public Guid? ValidatedByUserId { get; set; }

    /// <summary>Gets or sets the note of the validation.</summary>
    public string? ValidationNote { get; set; }

    /// <summary>Gets or sets the instant the month was closed, in UTC.</summary>
    public DateTime? ClosedAt { get; set; }

    /// <summary>Gets or sets who closed the month.</summary>
    public Guid? ClosedByUserId { get; set; }

    /// <summary>Gets a value indicating whether the day is locked for payroll.</summary>
    public bool IsClosed => string.Equals(Status, AttTimesheetStatuses.ClosedForPayroll, StringComparison.Ordinal);

    /// <summary>Gets the overtime of the day the labour law counts.</summary>
    public int OvertimeMinutes => SwissUeberstundenMinutes + SwissUeberzeitMinutes + ItalianOvertimeMinutes;

    /// <inheritdoc/>
    public void AssignTenant(Guid? tenantId) => TenantId = tenantId;
}
