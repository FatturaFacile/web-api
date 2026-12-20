// <copyright file="GetItalianPayrollDownloadAuditQuery.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.ItalianPayroll;

/// <summary>Lists who opened the payslips of a month, the latest first.</summary>
/// <param name="PeriodId">The period.</param>
/// <param name="EmployeeId">The employee to list, or null for every employee.</param>
public sealed record GetItalianPayrollDownloadAuditQuery(Guid PeriodId, Guid? EmployeeId) : IQuery<IReadOnlyList<ItalianPayrollDownloadAuditDto>>;
