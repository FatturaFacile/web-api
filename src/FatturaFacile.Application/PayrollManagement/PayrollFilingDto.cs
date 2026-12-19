// <copyright file="PayrollFilingDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The data of a declaration to the authorities, built from the closed payslips: the annual tax certificate, the F24 form or the monthly social security declaration.</summary>
public sealed record PayrollFilingDto
{
    /// <summary>Gets the kind of declaration (see <see cref="PayrollFilingKinds"/>).</summary>
    public string Kind { get; init; } = string.Empty;

    /// <summary>Gets the year.</summary>
    public int Year { get; init; }

    /// <summary>Gets the month, none for an annual declaration.</summary>
    public int? Month { get; init; }

    /// <summary>Gets the version of the layout, none for a monthly declaration.</summary>
    public string? Version { get; init; }

    /// <summary>Gets the employees.</summary>
    public IReadOnlyList<PayrollFilingEmployeeDto> Employees { get; init; } = [];

    /// <summary>Gets the lines of the payment form, empty outside the F24.</summary>
    public IReadOnlyList<PayrollFilingPaymentDto> Payments { get; init; } = [];

    /// <summary>Gets the gross salary of every employee.</summary>
    public string TotalGrossSalary { get; init; } = "0.00";

    /// <summary>Gets the withholding tax of every employee.</summary>
    public string TotalWithholdingTax { get; init; } = "0.00";

    /// <summary>Gets the social contributions of every employee.</summary>
    public string TotalSocialContributions { get; init; } = "0.00";
}
