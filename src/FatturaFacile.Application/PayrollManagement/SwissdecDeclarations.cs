// <copyright file="SwissdecDeclarations.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Presents the salary declaration of a year and judges whether it is ready.</summary>
/// <param name="declarations">The builder of the declaration.</param>
public sealed class SwissdecDeclarations(SalaryDeclarations declarations)
{
    /// <summary>Presents a declaration.</summary>
    /// <param name="declaration">The declaration.</param>
    /// <returns>The presentation.</returns>
    public static SwissdecDeclarationDto Present(SalaryDeclaration declaration)
    {
        ArgumentNullException.ThrowIfNull(declaration);
        return new SwissdecDeclarationDto
        {
            Version = declaration.Version,
            Year = declaration.Year,
            Employees =
            [
                .. declaration.Employees.Select(e => new SwissdecEmployeeDto
                {
                    EmployeeId = e.EmployeeId,
                    Name = e.Name,
                    AhvNumber = e.AhvNumber,
                    MonthsPaid = e.MonthsPaid,
                    GrossSalary = FrontierDecimals.Money(e.GrossSalary),
                    WithholdingTaxBasis = FrontierDecimals.Money(e.WithholdingTaxBasis),
                }),
            ],
            EmployeeCount = declaration.Employees.Count,
            TotalGrossSalary = FrontierDecimals.Money(declaration.TotalGrossSalary),
            TotalWithholdingTaxBasis = FrontierDecimals.Money(declaration.TotalWithholdingTaxBasis),
            Certified = false,
        };
    }

    /// <summary>Builds the declaration of a year.</summary>
    /// <param name="year">The year.</param>
    /// <param name="version">The version of the declaration (null for the default one).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The declaration.</returns>
    public async Task<SwissdecDeclarationDto> PresentAsync(int year, string? version, CancellationToken cancellationToken)
    {
        var declaration = await declarations.BuildAsync(year, version ?? SalaryDeclarationVersions.Default, cancellationToken).ConfigureAwait(false);
        return Present(declaration);
    }

    /// <summary>Checks the declaration of a year.</summary>
    /// <param name="year">The year.</param>
    /// <param name="version">The version of the declaration (null for the default one).</param>
    /// <param name="cancellationToken">The cancellation token.</param>
    /// <returns>The readiness.</returns>
    public async Task<SwissdecReadinessDto> CheckAsync(int year, string? version, CancellationToken cancellationToken)
    {
        var declaration = await declarations.BuildAsync(year, version ?? SalaryDeclarationVersions.Default, cancellationToken).ConfigureAwait(false);
        var validation = SalaryDeclarationChecker.Check(Encoding.UTF8.GetString(SalaryDeclarationXml.ToBytes(declaration)));
        var missing = declaration.Employees.Count(e => string.IsNullOrWhiteSpace(e.AhvNumber));
        List<SwissdecCheckDto> checks =
        [
            new("final_payslips", declaration.Employees.Count > 0, "The year has employees with final payslips."),
            new("ahv_numbers", missing == 0, "Every employee has an AHV number."),
            new("xml_valid", validation.Valid, "The declaration passes the structure check."),
        ];
        return new SwissdecReadinessDto
        {
            Year = year,
            Version = declaration.Version,
            Ready = checks.TrueForAll(c => c.Passed),
            Certified = false,
            Checks = checks,
        };
    }
}
