// <copyright file="ListPayrollLegalParametersQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Lists the legal parameters of the payroll.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListPayrollLegalParametersQuery(GridRequest Grid) : IRequest<GridResult<PayrollLegalParameterDto>>;
