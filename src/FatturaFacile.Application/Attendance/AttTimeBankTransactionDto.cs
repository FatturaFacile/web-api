// <copyright file="AttTimeBankTransactionDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Attendance;

/// <summary>A posting of the time bank.</summary>
public sealed record AttTimeBankTransactionDto
{
    /// <summary>Gets the id.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the timesheet.</summary>
    public Guid? DailyAttendanceTimesheetId { get; init; }

    /// <summary>Gets the monthly closure.</summary>
    public Guid? MonthlyClosureId { get; init; }

    /// <summary>Gets the balance.</summary>
    public string Bucket { get; init; } = string.Empty;

    /// <summary>Gets the kind.</summary>
    public string Type { get; init; } = string.Empty;

    /// <summary>Gets the minutes.</summary>
    public int Minutes { get; init; }

    /// <summary>Gets the balance after.</summary>
    public int BalanceAfterMinutes { get; init; }

    /// <summary>Gets the day.</summary>
    public string EffectiveDate { get; init; } = string.Empty;

    /// <summary>Gets the reason.</summary>
    public string? ReasonCode { get; init; }

    /// <summary>Gets the kind of the record it refers to.</summary>
    public string? ReferenceType { get; init; }

    /// <summary>Gets the record it refers to.</summary>
    public Guid? ReferenceId { get; init; }

    /// <summary>Gets the notes.</summary>
    public string? Notes { get; init; }
}
