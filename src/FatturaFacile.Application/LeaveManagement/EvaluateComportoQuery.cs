// <copyright file="EvaluateComportoQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using MediatR;

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>
/// Evaluates the Italian comporto (ceiling of sick days in a rolling window) and the Swiss vacation curtailment (art. 329b CO) of an
/// employee. A manager evaluates anybody; everybody else only the own record, and only to look.
/// </summary>
/// <param name="EmployeeId">The employee, as sent.</param>
/// <param name="FiscalYear">The fiscal year, the current one when not sent.</param>
/// <param name="Country">The country of the rules, CH or IT; the country of the employee when not sent.</param>
/// <param name="ApplyCurtailment">Whether the curtailment is written to the vacation accrual ledger (managers only).</param>
public sealed record EvaluateComportoQuery(string? EmployeeId, int? FiscalYear, string? Country, bool ApplyCurtailment) : IRequest<LmComportoEvaluationDto>;
