// <copyright file="SwissdecDeclarationDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The salary declaration of a year as it would be handed to Swissdec.</summary>
public sealed record SwissdecDeclarationDto
{
    /// <summary>Gets the version of the declaration.</summary>
    public string Version { get; init; } = string.Empty;

    /// <summary>Gets the year.</summary>
    public int Year { get; init; }

    /// <summary>Gets the employees of the declaration.</summary>
    public IReadOnlyList<SwissdecEmployeeDto> Employees { get; init; } = [];

    /// <summary>Gets the number of employees.</summary>
    public int EmployeeCount { get; init; }

    /// <summary>Gets the total gross salary.</summary>
    public string TotalGrossSalary { get; init; } = "0.00";

    /// <summary>Gets the total basis of the withholding tax.</summary>
    public string TotalWithholdingTaxBasis { get; init; } = "0.00";

    /// <summary>Gets a value indicating whether the declaration comes from a Swissdec certified software (always false).</summary>
    public bool Certified { get; init; }
}
