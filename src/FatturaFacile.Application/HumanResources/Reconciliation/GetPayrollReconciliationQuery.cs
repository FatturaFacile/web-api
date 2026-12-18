// <copyright file="GetPayrollReconciliationQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.HumanResources.Reconciliation;

/// <summary>Checks a payroll month: the anomalies and the payable hours of every employee.</summary>
/// <param name="Year">The year.</param>
/// <param name="Month">The month.</param>
/// <param name="Severity">Only the anomalies of this severity.</param>
/// <param name="Code">Only the anomalies of this code.</param>
/// <param name="EmployeeId">Only the anomalies of this employee.</param>
/// <param name="Page">The page of anomalies, from 1.</param>
/// <param name="PerPage">The size of a page of anomalies.</param>
public sealed record GetPayrollReconciliationQuery(int Year, int Month, string? Severity, string? Code, Guid? EmployeeId, int? Page, int? PerPage) : IRequest<PayrollReconciliationResult>;
