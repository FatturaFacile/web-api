// <copyright file="ListPayrollInputsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Lists the variable inputs of the payroll.</summary>
/// <param name="Grid">The grid request.</param>
/// <param name="EmployeeId">The employee to keep, none for all.</param>
/// <param name="Year">The year to keep, none for all.</param>
/// <param name="Month">The month to keep, none for all.</param>
public sealed record ListPayrollInputsQuery(GridRequest Grid, Guid? EmployeeId, int? Year, int? Month) : IRequest<GridResult<PayrollInputDto>>;
