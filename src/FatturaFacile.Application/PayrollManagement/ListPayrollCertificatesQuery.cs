// <copyright file="ListPayrollCertificatesQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using MediatR;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Lists the salary certificates, latest year first.</summary>
/// <param name="Grid">The paging, sorting and filtering of the grid.</param>
/// <param name="EmployeeId">Narrows the list to an employee.</param>
/// <param name="Year">Narrows the list to a year.</param>
/// <param name="Month">A month of the year; a certificate covers the whole year, so it is only validated.</param>
public sealed record ListPayrollCertificatesQuery(GridRequest Grid, Guid? EmployeeId, int? Year, int? Month) : IRequest<GridResult<PayrollSalaryCertificateDto>>;
