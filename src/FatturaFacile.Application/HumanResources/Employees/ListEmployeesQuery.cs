// <copyright file="ListEmployeesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Employees;

/// <summary>Lists the employees of the tenant, newest first.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="EmploymentStatus">The status filter.</param>
/// <param name="DepartmentId">The department filter.</param>
public sealed record ListEmployeesQuery(GridRequest Grid, string? EmploymentStatus, Guid? DepartmentId) : IRequest<GridResult<EmployeeDto>>;
