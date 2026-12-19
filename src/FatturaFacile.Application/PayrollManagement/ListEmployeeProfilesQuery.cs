// <copyright file="ListEmployeeProfilesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Lists the payroll profiles of the employees.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="EmployeeId">The employee to narrow the list to.</param>
public sealed record ListEmployeeProfilesQuery(GridRequest Grid, Guid? EmployeeId) : IRequest<GridResult<PayrollEmployeeProfileDto>>;
