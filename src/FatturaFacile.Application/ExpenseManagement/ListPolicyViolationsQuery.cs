// <copyright file="ListPolicyViolationsQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>Lists the expense lines with policy violations, latest first.</summary>
/// <param name="ReportId">The report to narrow to.</param>
/// <param name="Severity">The severity to narrow to.</param>
/// <param name="EmployeeId">The employee to narrow to (a manager only; the others always see their own lines).</param>
/// <param name="Page">The page, from 1.</param>
/// <param name="PerPage">The page size, from 1 to 100.</param>
public sealed record ListPolicyViolationsQuery(Guid? ReportId, string? Severity, Guid? EmployeeId, int Page, int? PerPage)
    : IQuery<GridPagedResult<ExpenseViolationRowDto>>;
