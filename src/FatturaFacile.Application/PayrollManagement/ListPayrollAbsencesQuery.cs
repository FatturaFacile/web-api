// <copyright file="ListPayrollAbsencesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Lists the absences, newest first; the employee, the year and the month narrow the list to the absences that overlap the period.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="EmployeeId">The employee to keep.</param>
/// <param name="Year">The calendar year to keep.</param>
/// <param name="Month">The month of the year to keep.</param>
public sealed record ListPayrollAbsencesQuery(GridRequest Grid, Guid? EmployeeId, int? Year, int? Month) : IRequest<GridResult<PayrollAbsenceDto>>;
