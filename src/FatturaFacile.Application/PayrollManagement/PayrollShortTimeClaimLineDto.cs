// <copyright file="PayrollShortTimeClaimLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The hours and the compensation of an employee in a claim, as returned to clients.</summary>
public sealed record PayrollShortTimeClaimLineDto
{
    /// <summary>Gets the identifier.</summary>
    public Guid Id { get; init; }

    /// <summary>Gets the claim.</summary>
    public Guid ClaimId { get; init; }

    /// <summary>Gets the employee.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the name of the employee.</summary>
    public string EmployeeName { get; init; } = string.Empty;

    /// <summary>Gets the hours the employee had to work.</summary>
    public string TargetHours { get; init; } = "0.00";

    /// <summary>Gets the hours the employee worked.</summary>
    public string WorkedHours { get; init; } = "0.00";

    /// <summary>Gets the hours of paid absence.</summary>
    public string AbsenceHours { get; init; } = "0.00";

    /// <summary>Gets the overtime hours.</summary>
    public string OvertimeHours { get; init; } = "0.00";

    /// <summary>Gets the allowances that are part of the regular salary.</summary>
    public string RegularAllowances { get; init; } = "0.00";

    /// <summary>Gets a value indicating whether the employee consented.</summary>
    public bool Consented { get; init; }

    /// <summary>Gets the monthly salary the compensation is based on.</summary>
    public string InsuredSalary { get; init; } = "0.00";

    /// <summary>Gets the hours of work lost.</summary>
    public string LostHours { get; init; } = "0.00";

    /// <summary>Gets the hourly wage the compensation is based on.</summary>
    public string HourlyWage { get; init; } = "0.0000";

    /// <summary>Gets the compensation.</summary>
    public string Compensation { get; init; } = "0.00";
}
