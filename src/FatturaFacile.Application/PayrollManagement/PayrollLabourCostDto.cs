// <copyright file="PayrollLabourCostDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The labour cost of the closed payroll runs of a year or a month.</summary>
public sealed record PayrollLabourCostDto
{
    /// <summary>Gets the calendar year.</summary>
    public int Year { get; init; }

    /// <summary>Gets the month, when the report is of one month.</summary>
    public int? Month { get; init; }

    /// <summary>Gets how the rows are grouped (see <see cref="GetLabourCostReportQuery.Departments"/> and <see cref="GetLabourCostReportQuery.Sites"/>).</summary>
    public string GroupBy { get; init; } = string.Empty;

    /// <summary>Gets the rows, the most expensive group first.</summary>
    public IReadOnlyList<PayrollLabourCostRowDto> Rows { get; init; } = [];

    /// <summary>Gets the number of employees.</summary>
    public int TotalEmployees { get; init; }

    /// <summary>Gets the total of the gross salaries.</summary>
    public string TotalGrossSalary { get; init; } = "0.00";

    /// <summary>Gets the total of the contributions of the employer.</summary>
    public string TotalEmployerContributions { get; init; } = "0.00";

    /// <summary>Gets the total cost.</summary>
    public string TotalCost { get; init; } = "0.00";
}
