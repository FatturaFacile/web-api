// <copyright file="TimeReportDayDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.TimeReports;

/// <summary>The evaluation of one day of the working time report.</summary>
public sealed record TimeReportDayDto
{
    /// <summary>Gets the local day.</summary>
    public string Date { get; init; } = string.Empty;

    /// <summary>Gets the first entry of the day, in local time with its offset.</summary>
    public string? FirstIn { get; init; }

    /// <summary>Gets the last exit of the day, in local time with its offset.</summary>
    public string? LastOut { get; init; }

    /// <summary>Gets the worked minutes.</summary>
    public int WorkedMinutes { get; init; }

    /// <summary>Gets the minutes of the interruptions of 15 minutes or more.</summary>
    public int BreakMinutes { get; init; }

    /// <summary>Gets the contract minutes of the day.</summary>
    public int TargetMinutes { get; init; }

    /// <summary>Gets the minutes credited by paid absences.</summary>
    public int CreditedMinutes { get; init; }

    /// <summary>Gets the balance of the day: worked plus credited minus target.</summary>
    public int BalanceMinutes { get; init; }

    /// <summary>Gets the night work minutes (23:00 to 06:00).</summary>
    public int NightMinutes { get; init; }

    /// <summary>Gets a value indicating whether Sunday work was done (Saturday 23:00 to Sunday 23:00).</summary>
    public bool SundayWork { get; init; }

    /// <summary>Gets the rest since the previous working period, in minutes.</summary>
    public int? RestBeforeMinutes { get; init; }

    /// <summary>Gets the absence or holiday of the day.</summary>
    public string? Absence { get; init; }

    /// <summary>Gets what does not follow the rules of the day.</summary>
    public IReadOnlyList<string> Issues { get; init; } = [];
}
