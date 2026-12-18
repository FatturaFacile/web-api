// <copyright file="NightWorkBalanceDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.HumanResources.TimeRules;

/// <summary>The night work compensation bank of an employee for a calendar year (ArG Art. 17b).</summary>
public sealed record NightWorkBalanceDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the user.</summary>
    public Guid UserId { get; init; }

    /// <summary>Gets the personnel record of the user.</summary>
    public Guid? EmployeeId { get; init; }

    /// <summary>Gets the calendar year.</summary>
    public int Year { get; init; }

    /// <summary>Gets the days with night work so far.</summary>
    public int YtdNightShifts { get; init; }

    /// <summary>Gets a value indicating whether the employee is a regular night worker.</summary>
    public bool IsRegularNightWorker { get; init; }

    /// <summary>Gets the minutes worked at night so far.</summary>
    public int TotalNightMinutes { get; init; }

    /// <summary>Gets the compensatory rest minutes accrued.</summary>
    public int AccruedRestMinutes { get; init; }

    /// <summary>Gets the compensatory rest minutes taken.</summary>
    public int TakenRestMinutes { get; init; }

    /// <summary>Gets the compensatory rest minutes still to take.</summary>
    public int RemainingRestMinutes { get; init; }

    /// <summary>Gets the night minutes the cash supplement is paid on.</summary>
    public int CashSupplementMinutes { get; init; }

    /// <summary>Gets the compensation mode.</summary>
    public string CompensationMode { get; init; } = string.Empty;
}
