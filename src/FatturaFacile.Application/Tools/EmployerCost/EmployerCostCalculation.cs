// <copyright file="EmployerCostCalculation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.PayrollManagement;
using FatturaFacile.Application.Tools.NetSalary;
using FatturaFacile.Application.Tools.Payroll;

namespace FatturaFacile.Application.Tools.EmployerCost;

/// <summary>Estimates what an employee costs; pure.</summary>
internal static class EmployerCostCalculation
{
    private const decimal Hundred = 100m;
    private const decimal MonthsPerYear = 12m;

    /// <summary>Calculates the estimate. The input must be valid.</summary>
    /// <param name="input">What was entered.</param>
    /// <param name="rules">The frontier rules of the year, needed by the employee net.</param>
    /// <returns>The estimate.</returns>
    public static EmployerCostDto Calculate(EmployerCostInput input, FrontierRules rules)
    {
        var basis = ToolPayrollBasis.Of(
            input.Year.GetValueOrDefault(),
            input.Amount.GetValueOrDefault(),
            input.Period!,
            input.SalariesPerYear.GetValueOrDefault(),
            input.BirthYear.GetValueOrDefault());
        var rates = basis.Rates;
        var pension = basis.Pension();
        var ahvRate = basis.ContributionAge ? rates.AhvRatePercent : 0m;

        List<ToolPayrollLineDto> lines =
        [
            basis.Contribution(ToolPayrollLineCodes.Ahv, ahvRate),
            basis.Contribution(ToolPayrollLineCodes.Alv, basis.ContributionAge ? rates.AlvRatePercent : 0m, rates.AlvCeiling),
            ToolPayrollBasis.PensionLine(
                pension.EmployerYear,
                input.BvgMonthly,
                pension.CreditPercent * rates.BvgEmployerSharePercent / Hundred),
            basis.Contribution(ToolPayrollLineCodes.Bu, input.BuRatePercent.GetValueOrDefault(), rates.UvgCeiling),
        ];
        AddIfPaid(lines, basis, ToolPayrollLineCodes.Ktg, input.KtgRatePercent);
        lines.Add(basis.Contribution(ToolPayrollLineCodes.Fak, basis.ContributionAge ? input.FakRatePercent.GetValueOrDefault() : 0m));
        AddIfPaid(lines, basis, ToolPayrollLineCodes.OtherFunds, input.OtherFundsRatePercent);

        // The fee is charged on the AHV contributions of both parties.
        var admin = input.AdministrationRatePercent.GetValueOrDefault();
        lines.Add(basis.Line(ToolPayrollLineCodes.Administration, admin, basis.Annual * ahvRate * 2 / Hundred * admin / Hundred));

        var gross = new ToolPayrollAmountDto(ToolAmounts.Round(basis.PerInstalment), ToolAmounts.Round(basis.Annual));
        var contributions = ToolPayrollBasis.Sum(lines);
        var total = new ToolPayrollAmountDto(gross.Month + contributions.Month, gross.Year + contributions.Year);
        var employee = NetSalaryCalculation.Calculate(Employee(input, basis), rules, NetSalaryTariff.None);

        return new EmployerCostDto(
            rates.Year,
            basis.Instalments,
            gross,
            lines,
            contributions,
            total,
            ToolAmounts.Round(total.Year / MonthsPerYear),
            ToolAmounts.Round(contributions.Year / basis.Annual * Hundred),
            ToolAmounts.Round(pension.CoordinatedSalary),
            ToolPayrollBasis.PensionMonthly(pension.EmployerYear),
            employee.Net,
            Warnings(input, basis, pension));
    }

    private static void AddIfPaid(List<ToolPayrollLineDto> lines, ToolPayrollBasis basis, string code, decimal? rate)
    {
        if (rate > 0m)
        {
            lines.Add(basis.Contribution(code, rate.Value));
        }
    }

    private static List<string> Warnings(EmployerCostInput input, ToolPayrollBasis basis, ToolPayrollPension pension)
    {
        List<string> warnings = [];
        if (!basis.Rates.FederalRatesConfirmed)
        {
            warnings.Add(ToolPayrollWarnings.FederalRatesUnconfirmed);
        }

        if (input.BuRatePercent is null)
        {
            warnings.Add(ToolPayrollWarnings.BuRateMissing);
        }

        if (input.FakRatePercent is null)
        {
            warnings.Add(ToolPayrollWarnings.FakRateMissing);
        }

        if (input.NbuRatePercent is null)
        {
            warnings.Add(ToolPayrollWarnings.NbuRateMissing);
        }

        if (input.BvgMonthly is { } own && own < ToolPayrollBasis.PensionMonthly(pension.EmployerYear))
        {
            warnings.Add(ToolPayrollWarnings.BvgBelowLegal);
        }

        return warnings;
    }

    /// <summary>The employee's side: the pension amount entered is the employer's, so the employee keeps the statutory deduction.</summary>
    /// <param name="input">What was entered.</param>
    /// <param name="basis">The gross salary.</param>
    /// <returns>The input of the net salary engine.</returns>
    private static NetSalaryInput Employee(EmployerCostInput input, ToolPayrollBasis basis) => new()
    {
        Year = input.Year,
        Amount = basis.Annual,
        Period = ToolPayrollPeriods.Year,
        SalariesPerYear = input.SalariesPerYear,
        BirthYear = input.BirthYear,
        Situation = NetSalarySituations.Resident,
        Canton = input.Canton,
        NbuRatePercent = input.NbuRatePercent,
    };
}
