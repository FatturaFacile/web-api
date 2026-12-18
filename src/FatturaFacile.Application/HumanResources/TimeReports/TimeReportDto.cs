// <copyright file="TimeReportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.TimeReports;

/// <summary>The working time evaluation of a user for a period, as required for the labour inspectorate.</summary>
public sealed record TimeReportDto
{
    /// <summary>Gets the user.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the name of the user.</summary>
    public string EmployeeName { get; init; } = string.Empty;

    /// <summary>Gets the recording mode.</summary>
    public string RecordingMode { get; init; } = string.Empty;

    /// <summary>Gets the first day.</summary>
    public string From { get; init; } = string.Empty;

    /// <summary>Gets the last day.</summary>
    public string To { get; init; } = string.Empty;

    /// <summary>Gets the days.</summary>
    public IReadOnlyList<TimeReportDayDto> Days { get; init; } = [];

    /// <summary>Gets the weeks.</summary>
    public IReadOnlyList<TimeReportWeekDto> Weeks { get; init; } = [];

    /// <summary>Gets the worked minutes of the period.</summary>
    public int WorkedMinutes { get; init; }

    /// <summary>Gets the contract minutes of the period.</summary>
    public int TargetMinutes { get; init; }

    /// <summary>Gets the minutes credited by paid absences.</summary>
    public int CreditedMinutes { get; init; }

    /// <summary>Gets the balance of the period in minutes (overtime hours when positive).</summary>
    public int BalanceMinutes { get; init; }

    /// <summary>Gets the balance as hours and minutes ("8:30", "-1:15").</summary>
    public string Balance { get; init; } = string.Empty;

    /// <summary>Gets the statutory overtime of the period, in minutes.</summary>
    public int StatutoryOvertimeMinutes { get; init; }

    /// <summary>Gets the statutory overtime of the year before the period, in minutes.</summary>
    public int StatutoryOvertimeBeforeMinutes { get; init; }

    /// <summary>Gets the statutory overtime of the year up to the end of the period, in minutes.</summary>
    public int StatutoryOvertimeYearMinutes { get; init; }

    /// <summary>Gets the yearly cap of the statutory overtime, in minutes.</summary>
    public int StatutoryOvertimeCapMinutes { get; init; }

    /// <summary>Gets the number of days with issues.</summary>
    public int DaysWithIssues { get; init; }

    /// <summary>Gets the issues of the period.</summary>
    public IReadOnlyList<string> Issues { get; init; } = [];

    /// <summary>Gets the worked days by work location.</summary>
    public IReadOnlyDictionary<string, int> WorkLocationDays { get; init; } = new Dictionary<string, int>(StringComparer.Ordinal);
}
