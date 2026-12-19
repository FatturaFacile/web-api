// <copyright file="ListPayrollAgreementsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Lists the collective agreements with their levels, by code.</summary>
/// <param name="Grid">The grid request.</param>
public sealed record ListPayrollAgreementsQuery(GridRequest Grid) : IRequest<GridResult<PayrollCollectiveAgreementDto>>;
