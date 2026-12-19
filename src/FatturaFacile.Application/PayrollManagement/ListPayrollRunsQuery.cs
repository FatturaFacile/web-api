// <copyright file="ListPayrollRunsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Lists the payroll runs, latest month first.</summary>
/// <param name="Grid">The paging, sorting and filtering of the grid.</param>
/// <param name="Year">Narrows the list to a year.</param>
public sealed record ListPayrollRunsQuery(GridRequest Grid, int? Year) : IRequest<GridResult<PayrollRunDto>>;
