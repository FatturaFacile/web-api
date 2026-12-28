// <copyright file="HiringSimulator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Payroll.Swiss;
using FatturaFacile.Domain.Entities;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>Simulates the pay and the cost of a Swiss hire with the default contribution rates; it is an estimate, not a payroll run.</summary>
public static class HiringSimulator
{
    private const decimal Hundred = 100m;
    private const int SolverSteps = 80;

    /// <summary>Simulates a hire.</summary>
    /// <param name="query">The request.</param>
    /// <returns>The simulation.</returns>
    public static HiringSimulationDto Simulate(SimulateHiringQuery query)
    {
        ArgumentNullException.ThrowIfNull(query);
        var settings = new SwissPayrollSettings();
        var year = query.Year.Value!.Value;
        var fte = query.FteRatio.Value ?? 1m;
        var installments = query.SalaryInstallmentsPerYear.Value ?? 12;
        var taxRate = query.WithholdingTaxRatePercent.Value ?? 0m;
        var birth = query.DateOfBirth.Value;
        var pensionRate = query.PensionFundEmployeeRatePercent.Value;
        var assumptions = new List<string> { "default_contribution_rates", "withholding_tax_on_gross" };

        Figures Calculate(decimal gross) => Figures.Of(gross, settings, year, fte, birth, pensionRate, taxRate);

        var annual = query.AnnualGross.Value ?? Solve(query.TargetNetMonthly.Value!.Value * installments, Calculate);
        if (query.AnnualGross.Value is null)
        {
            assumptions.Add("gross_solved_from_target_net");
        }

        var figures = Calculate(annual);
        var employerAhv = FrontierDecimals.Round(figures.AhvBasis * settings.AhvEmployerRatePercent / Hundred);
        var employerAlv = FrontierDecimals.Round(figures.AlvBasis * settings.AlvEmployerRatePercent / Hundred);
        var employerBvg = figures.BvgEmployee;
        var employerTotal = employerAhv + employerAlv + employerBvg;
        return new HiringSimulationDto
        {
            Year = year,
            AnnualGross = FrontierDecimals.Money(annual),
            InstallmentGross = FrontierDecimals.Money(annual / installments),
            SalaryInstallmentsPerYear = installments,
            FteRatio = FrontierDecimals.Money(fte),
            BvgInsuredSalary = FrontierDecimals.Money(figures.BvgInsured),
            AhvEmployee = FrontierDecimals.Money(figures.Ahv),
            AlvEmployee = FrontierDecimals.Money(figures.Alv),
            BvgEmployee = FrontierDecimals.Money(figures.BvgEmployee),
            WithholdingTax = FrontierDecimals.Money(figures.Tax),
            TotalDeductions = FrontierDecimals.Money(figures.Deductions),
            NetAnnual = FrontierDecimals.Money(figures.Net),
            NetMonthly = FrontierDecimals.Money(figures.Net / installments),
            AhvEmployer = FrontierDecimals.Money(employerAhv),
            AlvEmployer = FrontierDecimals.Money(employerAlv),
            BvgEmployer = FrontierDecimals.Money(employerBvg),
            TotalEmployerContributions = FrontierDecimals.Money(employerTotal),
            TotalCost = FrontierDecimals.Money(annual + employerTotal),
            Assumptions = assumptions,
        };
    }

    private static decimal Solve(decimal targetNetAnnual, Func<decimal, Figures> calculate)
    {
        var low = 0m;
        var high = Math.Max(targetNetAnnual * 4m, 1000m);
        for (var step = 0; step < SolverSteps; step++)
        {
            var middle = (low + high) / 2m;
            if (calculate(middle).Net < targetNetAnnual)
            {
                low = middle;
            }
            else
            {
                high = middle;
            }
        }

        return FrontierDecimals.Round(high);
    }

    private sealed record Figures(decimal AhvBasis, decimal AlvBasis, decimal Ahv, decimal Alv, decimal BvgInsured, decimal BvgEmployee, decimal Tax, decimal Deductions, decimal Net)
    {
        public static Figures Of(decimal gross, SwissPayrollSettings settings, int year, decimal fte, DateTime? birth, decimal? pensionRate, decimal taxRate)
        {
            var contributes = SwissPayrollRules.IsContributionAge(birth, year);
            var ahvBasis = contributes ? gross : 0m;
            var alvBasis = contributes ? Math.Min(gross, settings.AlvAnnualCeiling) : 0m;
            var ahv = FrontierDecimals.Round(ahvBasis * settings.AhvEmployeeRatePercent / Hundred);
            var alv = FrontierDecimals.Round(alvBasis * settings.AlvEmployeeRatePercent / Hundred);
            var insured = FrontierDecimals.Round(SwissPayrollRules.BvgCoordinatedSalary(gross / fte, year) * fte);
            var rate = pensionRate ?? (SwissPayrollRules.BvgAgeCreditPercent(birth, year) * ((Hundred - settings.BvgEmployerSharePercent) / Hundred));
            var bvg = FrontierDecimals.Round(insured * rate / Hundred);
            var tax = FrontierDecimals.Round(gross * taxRate / Hundred);
            var deductions = ahv + alv + bvg + tax;
            return new Figures(ahvBasis, alvBasis, ahv, alv, insured, bvg, tax, deductions, gross - deductions);
        }
    }
}
