// <copyright file="AttTimesheetDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Attendance;

/// <summary>The computed summary of a working day.</summary>
public sealed record AttTimesheetDto
{
    /// <summary>Gets the id.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the person.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the local day.</summary>
    public string WorkDate { get; init; } = string.Empty;

    /// <summary>Gets the labour regime.</summary>
    public string Jurisdiction { get; init; } = string.Empty;

    /// <summary>Gets the recording regime.</summary>
    public string? SecoRegime { get; init; }

    /// <summary>Gets the work mode.</summary>
    public string? WorkMode { get; init; }

    /// <summary>Gets the first clock in.</summary>
    public string? FirstClockInAt { get; init; }

    /// <summary>Gets the last clock out.</summary>
    public string? LastClockOutAt { get; init; }

    /// <summary>Gets the scheduled minutes.</summary>
    public int ScheduledMinutes { get; init; }

    /// <summary>Gets the worked minutes.</summary>
    public int ActualWorkedMinutes { get; init; }

    /// <summary>Gets the break minutes.</summary>
    public int BreakMinutes { get; init; }

    /// <summary>Gets the missing break deducted from the worked time.</summary>
    public int MandatoryUnpaidBreakDeductedMinutes { get; init; }

    /// <summary>Gets the difference to the scheduled minutes.</summary>
    public int DeltaFlextimeMinutes { get; init; }

    /// <summary>Gets the contractual overtime.</summary>
    public int SwissUeberstundenMinutes { get; init; }

    /// <summary>Gets the statutory overtime.</summary>
    public int SwissUeberzeitMinutes { get; init; }

    /// <summary>Gets the Italian overtime.</summary>
    public int ItalianOvertimeMinutes { get; init; }

    /// <summary>Gets the approved overtime.</summary>
    public int ApprovedOvertimeMinutes { get; init; }

    /// <summary>Gets the compensation of the overtime.</summary>
    public string? OvertimeCompensationMode { get; init; }

    /// <summary>Gets the night minutes.</summary>
    public int NightShiftMinutes { get; init; }

    /// <summary>Gets the Sunday and holiday minutes.</summary>
    public int SundayHolidayMinutes { get; init; }

    /// <summary>Gets or initializes a value indicating whether the day earns a meal voucher.</summary>
    public bool MealVoucherEligible { get; init; }

    /// <summary>Gets the compliance status.</summary>
    public string ComplianceStatus { get; init; } = string.Empty;

    /// <summary>Gets the findings.</summary>
    public IReadOnlyList<AttAnomalyDto> ComplianceAnomalies { get; init; } = [];

    /// <summary>Gets the status.</summary>
    public string Status { get; init; } = string.Empty;

    /// <summary>Gets the instant of the validation.</summary>
    public string? ValidatedAt { get; init; }

    /// <summary>Gets who validated.</summary>
    public Guid? ValidatedByUserId { get; init; }

    /// <summary>Gets the note of the validation.</summary>
    public string? ValidationNote { get; init; }

    /// <summary>Gets the instant the month was closed.</summary>
    public string? ClosedAt { get; init; }

    /// <summary>Gets the employee, when the response lists the days of several people.</summary>
    public AttEmployeeDto? Employee { get; init; }
}
