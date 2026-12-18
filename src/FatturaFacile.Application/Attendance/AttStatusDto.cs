// <copyright file="AttStatusDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.HumanResources.WorkingTime;

namespace FatturaFacile.Application.Attendance;

/// <summary>The clock widget: where the employee stands in the shift and what they may do next.</summary>
public sealed record AttStatusDto
{
    /// <summary>Gets the employee.</summary>
    public AttEmployeeDto Employee { get; init; } = new();

    /// <summary>Gets the regime.</summary>
    public AttProfileDto Profile { get; init; } = new();

    /// <summary>Gets the company configuration.</summary>
    public AttSettingDto Settings { get; init; } = new();

    /// <summary>Gets the shift state.</summary>
    public string State { get; init; } = string.Empty;

    /// <summary>Gets the work mode of the shift.</summary>
    public string? WorkMode { get; init; }

    /// <summary>Gets the day of the shift.</summary>
    public string WorkDate { get; init; } = string.Empty;

    /// <summary>Gets the first clock in of the open shift.</summary>
    public string? ShiftStartedAt { get; init; }

    /// <summary>Gets the start of the open interval.</summary>
    public string? CurrentIntervalStartedAt { get; init; }

    /// <summary>Gets the closed working minutes.</summary>
    public int ClosedWorkedMinutes { get; init; }

    /// <summary>Gets the working minutes including the open interval.</summary>
    public int LiveWorkedMinutes { get; init; }

    /// <summary>Gets the break minutes.</summary>
    public int BreakMinutes { get; init; }

    /// <summary>Gets the break the labour law requires.</summary>
    public int RequiredBreakMinutes { get; init; }

    /// <summary>Gets the break still to take.</summary>
    public int RemainingBreakMinutes { get; init; }

    /// <summary>Gets the next actions.</summary>
    public IReadOnlyList<string> AllowedActions { get; init; } = [];

    /// <summary>Gets or initializes a value indicating whether the employee records the daily duration.</summary>
    public bool SimplifiedEntry { get; init; }

    /// <summary>Gets the events of the day.</summary>
    public IReadOnlyList<ClockEventDto> Events { get; init; } = [];

    /// <summary>Gets the active sites.</summary>
    public IReadOnlyList<AttSiteDto> Sites { get; init; } = [];

    /// <summary>Gets the computed day.</summary>
    public AttTimesheetDto? Timesheet { get; init; }

    /// <summary>Gets the balances of the time bank.</summary>
    public AttTimeBankLedgerDto TimeBank { get; init; } = new();

    /// <summary>Gets the meal vouchers of the month.</summary>
    public int MealVouchersMonth { get; init; }

    /// <summary>Gets the telework quota of the year.</summary>
    public AttTeleworkDto Telework { get; init; } = new();

    /// <summary>Gets the server time.</summary>
    public string ServerTime { get; init; } = string.Empty;

    /// <summary>Gets the time zone.</summary>
    public string Timezone { get; init; } = string.Empty;
}
