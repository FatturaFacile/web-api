// <copyright file="GetPayrollSummaryQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>Summarizes the absences of a month by employee for payroll (managers only).</summary>
/// <param name="Year">The year, the current one when not sent.</param>
/// <param name="Month">The month, the current one when not sent.</param>
/// <param name="Country">The country to keep, or null.</param>
public sealed record GetPayrollSummaryQuery(int? Year, int? Month, string? Country) : IRequest<IReadOnlyList<LmPayrollEmployeeDto>>;
