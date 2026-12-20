// <copyright file="ListItalianPayrollPeriodsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.ItalianPayroll;

/// <summary>Lists the Italian payroll periods of the company, the newest month first.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListItalianPayrollPeriodsQuery(GridRequest Grid) : IRequest<GridResult<ItalianPayrollPeriodDto>>;
