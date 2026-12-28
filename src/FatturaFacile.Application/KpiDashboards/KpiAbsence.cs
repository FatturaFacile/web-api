// <copyright file="KpiAbsence.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.KpiDashboards;

/// <summary>An approved sick or accident leave.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="Number">The request number.</param>
/// <param name="EmployeeId">The employee.</param>
/// <param name="CompanyId">The legal entity of the employee.</param>
/// <param name="DepartmentId">The department of the employee.</param>
/// <param name="Category">The leave category.</param>
/// <param name="Start">The first day.</param>
/// <param name="End">The last day.</param>
/// <param name="Hours">The hours.</param>
public sealed record KpiAbsence(Guid Id, string Number, Guid EmployeeId, Guid? CompanyId, Guid? DepartmentId, string Category, DateOnly Start, DateOnly End, decimal Hours);
