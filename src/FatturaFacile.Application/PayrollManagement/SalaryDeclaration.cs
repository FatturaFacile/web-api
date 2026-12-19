// <copyright file="SalaryDeclaration.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>The yearly salary declaration of a company: what was paid to each employee in the final payroll runs of the year.</summary>
/// <param name="Version">The version of the layout.</param>
/// <param name="Year">The year.</param>
/// <param name="Employees">The employees that were paid.</param>
public sealed record SalaryDeclaration(string Version, int Year, IReadOnlyList<SalaryDeclarationEmployee> Employees)
{
    /// <summary>Gets the total gross salary.</summary>
    public decimal TotalGrossSalary => Employees.Sum(e => e.GrossSalary);

    /// <summary>Gets the total basis of the withholding tax.</summary>
    public decimal TotalWithholdingTaxBasis => Employees.Sum(e => e.WithholdingTaxBasis);
}
