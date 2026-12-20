// <copyright file="ItalianPayrollDownloadAuditDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ItalianPayroll;

/// <summary>The trace of an employee opening a payslip or a certification.</summary>
/// <param name="Id">The identifier.</param>
/// <param name="DistributionId">The distribution that was opened.</param>
/// <param name="EmployeeId">The employee.</param>
/// <param name="EmployeeName">The name of the employee.</param>
/// <param name="DocumentKind">The kind of document ("cedolino" or "cu").</param>
/// <param name="IpAddress">The address of the caller.</param>
/// <param name="UserAgent">The user agent of the caller.</param>
/// <param name="BiometricConfirmed">Whether the employee confirmed with a biometric check.</param>
/// <param name="OccurredAt">When the document was opened.</param>
public sealed record ItalianPayrollDownloadAuditDto(
    Guid Id,
    Guid DistributionId,
    Guid EmployeeId,
    string EmployeeName,
    string DocumentKind,
    string? IpAddress,
    string? UserAgent,
    bool BiometricConfirmed,
    DateTime OccurredAt);
