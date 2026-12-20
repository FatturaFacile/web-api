// <copyright file="SwissdecEmployeeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>An employee of the salary declaration.</summary>
public sealed record SwissdecEmployeeDto
{
    /// <summary>Gets the employee.</summary>
    public Guid EmployeeId { get; init; }

    /// <summary>Gets the name.</summary>
    public string Name { get; init; } = string.Empty;

    /// <summary>Gets the AHV number.</summary>
    public string? AhvNumber { get; init; }

    /// <summary>Gets the months with a final payslip.</summary>
    public int MonthsPaid { get; init; }

    /// <summary>Gets the gross salary of the year.</summary>
    public string GrossSalary { get; init; } = "0.00";

    /// <summary>Gets the basis of the withholding tax of the year.</summary>
    public string WithholdingTaxBasis { get; init; } = "0.00";
}
