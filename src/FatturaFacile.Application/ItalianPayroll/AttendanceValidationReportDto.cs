// <copyright file="AttendanceValidationReportDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ItalianPayroll;

/// <summary>The result of the validation of the attendance of a month.</summary>
public sealed record AttendanceValidationReportDto
{
    /// <summary>Gets a value indicating whether the month passed (no errors) and was marked as validated.</summary>
    public bool Valid { get; init; }

    /// <summary>Gets the number of errors.</summary>
    public int Errors { get; init; }

    /// <summary>Gets the number of warnings.</summary>
    public int Warnings { get; init; }

    /// <summary>Gets the number of employees that were checked.</summary>
    public int EmployeesChecked { get; init; }

    /// <summary>Gets the worked minutes of all the employees.</summary>
    public int WorkedMinutes { get; init; }

    /// <summary>Gets the total value of the fringe benefits, with two decimals.</summary>
    public string FringeBenefitsTotal { get; init; } = "0.00";

    /// <summary>Gets the fringe benefits that were sent.</summary>
    public IReadOnlyList<FringeBenefitInput> FringeBenefits { get; init; } = [];

    /// <summary>Gets the findings.</summary>
    public IReadOnlyList<AttendanceIssueDto> Issues { get; init; } = [];
}
