// <copyright file="ListPayrollChildrenQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Lists the children of the employees, oldest first; the employee narrows the list.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="EmployeeId">The employee to keep.</param>
public sealed record ListPayrollChildrenQuery(GridRequest Grid, Guid? EmployeeId) : IRequest<GridResult<PayrollEmployeeChildDto>>;
