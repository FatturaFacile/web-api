// <copyright file="AttendanceIssueDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.ItalianPayroll;

/// <summary>A finding of the validation of the attendance of a month.</summary>
/// <param name="EmployeeId">The employee the finding is about.</param>
/// <param name="Severity">"error" (the month cannot be validated) or "warning".</param>
/// <param name="Code">The code of the finding.</param>
/// <param name="Message">The description.</param>
public sealed record AttendanceIssueDto(Guid? EmployeeId, string Severity, string Code, string Message);
