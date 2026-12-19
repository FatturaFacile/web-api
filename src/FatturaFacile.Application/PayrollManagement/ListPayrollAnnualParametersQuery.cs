// <copyright file="ListPayrollAnnualParametersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Lists the legal figures by country and year, latest year first: the shared rows and the ones of the company.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListPayrollAnnualParametersQuery(GridRequest Grid) : IRequest<GridResult<PayrollAnnualParameterDto>>;
