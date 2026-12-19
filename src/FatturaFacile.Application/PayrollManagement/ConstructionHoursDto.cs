// <copyright file="ConstructionHoursDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The balance of the hours of an employee of a construction agreement over an accounting year.</summary>
public sealed record ConstructionHoursDto
{
    /// <summary>Gets the code of the collective agreement.</summary>
    public string AgreementCode { get; init; } = string.Empty;

    /// <summary>Gets the accounting year, named by the year it starts in.</summary>
    public int AccountingYear { get; init; }

    /// <summary>Gets the first day of the accounting year.</summary>
    public DateOnly PeriodStart { get; init; }

    /// <summary>Gets the last day of the accounting year.</summary>
    public DateOnly PeriodEnd { get; init; }

    /// <summary>Gets the annual hours of the agreement.</summary>
    public string AnnualHours { get; init; } = "0.00";

    /// <summary>Gets the first month of the accounting year.</summary>
    public int AccountingYearStartMonth { get; init; }

    /// <summary>Gets the employee, none when the request names none.</summary>
    public Guid? EmployeeId { get; init; }

    /// <summary>Gets the name of the employee.</summary>
    public string? EmployeeName { get; init; }

    /// <summary>Gets the hours planned in the calendar over the accounting year.</summary>
    public string PlannedHours { get; init; } = "0.00";

    /// <summary>Gets the hours worked over the accounting year, from the clock-in records.</summary>
    public string WorkedHours { get; init; } = "0.00";

    /// <summary>Gets the worked hours less the planned hours.</summary>
    public string BalanceHours { get; init; } = "0.00";

    /// <summary>Gets the hourly wage of the employee.</summary>
    public string HourlyWage { get; init; } = "0.00";

    /// <summary>Gets the constant monthly wage: the hourly wage times the annual hours over 12.</summary>
    public string ConstantMonthlyWage { get; init; } = "0.00";
}
