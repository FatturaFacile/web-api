// <copyright file="GetLabourCostReportQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Reports the labour cost of the closed payroll runs of a year or a month by department or by site.</summary>
/// <param name="Year">The calendar year.</param>
/// <param name="Month">The month, when only one is wanted.</param>
/// <param name="GroupBy">The grouping; departments when missing.</param>
public sealed record GetLabourCostReportQuery(int? Year, int? Month, string? GroupBy) : IQuery<PayrollLabourCostDto>
{
    /// <summary>Groups by the department of the employee.</summary>
    public const string Departments = "department";

    /// <summary>Groups by the work canton of the payroll profile, the site of the employee.</summary>
    public const string Sites = "site";

    /// <summary>Gets the grouping with its default.</summary>
    public string Grouping => GroupBy ?? Departments;
}
