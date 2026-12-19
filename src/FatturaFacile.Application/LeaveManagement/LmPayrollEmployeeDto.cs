// <copyright file="LmPayrollEmployeeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.LeaveManagement;

/// <summary>The absences of an employee in a month for payroll.</summary>
public sealed record LmPayrollEmployeeDto
{
    /// <summary>Gets the employee.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the employee number.</summary>
    public string? EmployeeNumber { get; init; }

    /// <summary>Gets the name.</summary>
    public string? EmployeeName { get; init; }

    /// <summary>Gets the country.</summary>
    public string Country { get; init; } = string.Empty;

    /// <summary>Gets the year.</summary>
    public int Year { get; init; }

    /// <summary>Gets the month.</summary>
    public int Month { get; init; }

    /// <summary>Gets the days of absence.</summary>
    public decimal TotalAbsenceDays { get; init; }

    /// <summary>Gets the hours of absence.</summary>
    public decimal TotalAbsenceHours { get; init; }

    /// <summary>Gets the hours by leave type code.</summary>
    public IReadOnlyDictionary<string, decimal> ByLeaveType { get; init; } = new Dictionary<string, decimal>(StringComparer.Ordinal);

    /// <summary>Gets the INPS protocols.</summary>
    public IReadOnlyList<string> InpsPucProtocols { get; init; } = [];

    /// <summary>Gets the SUVA claims.</summary>
    public IReadOnlyList<string> SuvaClaims { get; init; } = [];

    /// <summary>Gets the INAIL claims.</summary>
    public IReadOnlyList<string> InailClaims { get; init; } = [];

    /// <summary>Gets the vacation reduction of art. 329b CO.</summary>
    public decimal CurtailmentReductionDays { get; init; }
}
