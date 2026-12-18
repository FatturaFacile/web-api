// <copyright file="ListPayslipBatchesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.HumanResources.Payslips;

/// <summary>Lists the payslip batches, newest first.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListPayslipBatchesQuery(GridRequest Grid) : IRequest<GridResult<PayslipBatchDto>>;
