// <copyright file="NetSalaryCalculation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Payroll.Swiss;
using FatturaFacile.Application.PayrollManagement;
using FatturaFacile.Application.Strategies.Italian;
using FatturaFacile.Application.Tools.Payroll;
using FatturaFacile.Domain.PayrollManagement;

namespace FatturaFacile.Application.Tools.NetSalary;

/// <summary>Estimates a net salary; pure, the tariff rows and the rules come in as parameters.</summary>
internal static class NetSalaryCalculation
{
    private const decimal Hundred = 100m;
    private const decimal MonthsPerYear = 12m;

    /// <summary>Calculates the estimate. The input must be valid.</summary>
    /// <param name="input">What was entered.</param>
    /// <param name="rules">The frontier rules of the year.</param>
    /// <param name="tariffs">The imported tariff of the situation.</param>
    /// <returns>The estimate.</returns>
    public static NetSalaryDto Calculate(NetSalaryInput input, FrontierRules rules, NetSalaryTariff tariffs)
    {
        var basis = ToolPayrollBasis.Of(
            input.Year.GetValueOrDefault(),
            input.Amount.GetValueOrDefault(),
            input.Period!,
            input.SalariesPerYear.GetValueOrDefault(),
            input.BirthYear.GetValueOrDefault());
        List<string> warnings = [];
        if (!basis.Rates.FederalRatesConfirmed)
        {
            warnings.Add(ToolPayrollWarnings.FederalRatesUnconfirmed);
        }

        var pension = basis.Pension();
        var lines = Contributions(input, basis, pension, warnings);
        var social = ToolPayrollBasis.Sum(lines);

        NetSalarySourceDto? source = null;
        var sourceYear = 0m;
        if (!string.Equals(input.Situation, NetSalarySituations.Resident, StringComparison.Ordinal))
        {
            var (info, line) = SourceTax(input, basis, rules, tariffs, warnings);
            source = info;
            sourceYear = line.Year;
            lines.Add(line);
        }

        var deductions = ToolPayrollBasis.Sum(lines);
        var gross = new ToolPayrollAmountDto(ToolAmounts.Round(basis.PerInstalment), ToolAmounts.Round(basis.Annual));
        var net = new ToolPayrollAmountDto(gross.Month - deductions.Month, gross.Year - deductions.Year);

        ToolPayrollAmountDto? netEur = null;
        NetSalaryItalyDto? italy = null;
        if (NetSalarySituations.IsCrossBorder(input.Situation))
        {
            if (input.EurPerChf is { } rate)
            {
                netEur = new ToolPayrollAmountDto(ToolAmounts.Round(net.Month * rate), ToolAmounts.Round(net.Year * rate));
                if (string.Equals(input.Situation, NetSalarySituations.CrossBorderNew, StringComparison.Ordinal))
                {
                    italy = Italy(input, rules, new ItalyFigures(gross.Year, social.Year, sourceYear, rate, netEur.Year), warnings);
                }
            }
            else
            {
                warnings.Add(ToolPayrollWarnings.ExchangeRateMissing);
            }
        }

        return new NetSalaryDto(
            basis.Rates.Year,
            basis.Instalments,
            gross,
            lines,
            deductions,
            net,
            ToolAmounts.Round(pension.CoordinatedSalary),
            ToolPayrollBasis.PensionMonthly(pension.EmployeeYear),
            source,
            netEur,
            italy,
            warnings);
    }

    private static List<ToolPayrollLineDto> Contributions(
        NetSalaryInput input,
        ToolPayrollBasis basis,
        ToolPayrollPension pension,
        List<string> warnings)
    {
        var rates = basis.Rates;
        List<ToolPayrollLineDto> lines =
        [
            basis.Contribution(ToolPayrollLineCodes.Ahv, basis.ContributionAge ? rates.AhvRatePercent : 0m),
            basis.Contribution(ToolPayrollLineCodes.Alv, basis.ContributionAge ? rates.AlvRatePercent : 0m, rates.AlvCeiling),
            basis.Contribution(ToolPayrollLineCodes.Nbu, input.NbuRatePercent.GetValueOrDefault(), rates.UvgCeiling),
            ToolPayrollBasis.PensionLine(
                pension.EmployeeYear,
                input.BvgMonthly,
                pension.CreditPercent * (Hundred - rates.BvgEmployerSharePercent) / Hundred),
        ];

        // Employees living abroad pay it too: it follows the place of work.
        if (string.Equals(input.Canton, "VS", StringComparison.Ordinal) && basis.ContributionAge)
        {
            lines.Add(basis.Contribution(ToolPayrollLineCodes.EmployeeFamilyFund, rates.ValaisEmployeeFamilyFundPercent));
        }

        if (input.NbuRatePercent is null)
        {
            warnings.Add(ToolPayrollWarnings.NbuRateMissing);
        }

        if (input.BvgMonthly is { } own && own < ToolPayrollBasis.PensionMonthly(pension.EmployeeYear))
        {
            warnings.Add(ToolPayrollWarnings.BvgBelowLegal);
        }

        return lines;
    }

    private static (NetSalarySourceDto Info, ToolPayrollLineDto Line) SourceTax(
        NetSalaryInput input,
        ToolPayrollBasis basis,
        FrontierRules rules,
        NetSalaryTariff tariffs,
        List<string> warnings)
    {
        var (code, rows) = input.ManualSourceRatePercent is null
            ? Select(NetSalaryTariffCodes.Candidates(input, rules), tariffs, warnings)
            : (string.Empty, []);

        // Annual model cantons read the rate at a twelfth of the year, the others at the salary actually paid in the month.
        decimal Determining(decimal paid)
        {
            var income = SwissPayrollRules.UsesAnnualWithholdingTaxModel(input.Canton) ? basis.Annual / MonthsPerYear : paid;
            var here = input.WorkloadHerePercent ?? Hundred;
            var total = input.WorkloadTotalPercent ?? Hundred;
            return total > here ? income / here * total : income;
        }

        (decimal Tax, decimal? Rate, bool Minimum) Tax(decimal paid)
        {
            if (input.ManualSourceRatePercent is { } manual)
            {
                return (SwissPayrollRules.RoundTo5Centimes(paid * manual / Hundred), manual, false);
            }

            if (rows.Count == 0)
            {
                return (0m, null, false);
            }

            var income = Determining(paid);
            var row = rows.LastOrDefault(r => r.IncomeFrom <= income) ?? rows[0];
            var byRate = paid * row.RatePercent / Hundred;
            var minimum = byRate < row.MinimumTax;
            return (SwissPayrollRules.RoundTo5Centimes(minimum ? row.MinimumTax : byRate), row.RatePercent, minimum);
        }

        var regular = Tax(basis.PerInstalment);

        // The thirteenth salary is paid together with a regular one, so that month is taxed on both.
        var year = basis.Instalments > MonthsPerYear
            ? (regular.Tax * (MonthsPerYear - 1)) + Tax(basis.PerInstalment * 2).Tax
            : regular.Tax * MonthsPerYear;

        if (regular.Rate is null)
        {
            warnings.Add(ToolPayrollWarnings.SourceRateMissing);
        }

        var info = new NetSalarySourceDto(
            code,
            regular.Rate,
            ToolAmounts.Round(Determining(basis.PerInstalment)),
            regular.Minimum,
            input.ManualSourceRatePercent is not null);
        return (info, new ToolPayrollLineDto(ToolPayrollLineCodes.SourceTax, regular.Rate, regular.Tax, year));
    }

    private static (string Code, IReadOnlyList<PayrollWithholdingTaxTariffRecord> Rows) Select(
        IReadOnlyList<string> candidates,
        NetSalaryTariff tariffs,
        List<string> warnings)
    {
        var wanted = candidates[0];
        foreach (var code in candidates)
        {
            var own = tariffs.Rows.Where(r => string.Equals(r.TariffCode, code, StringComparison.Ordinal)).ToList();
            if (own.Count == 0)
            {
                continue;
            }

            if (code[^1] != wanted[^1])
            {
                warnings.Add(ToolPayrollWarnings.TariffChurchFallback);
            }

            if (code[1] != wanted[1])
            {
                warnings.Add(ToolPayrollWarnings.TariffChildrenCapped);
            }

            // A later file of the same year replaces an earlier one.
            var latest = own.Max(r => r.ValidFrom);
            return (code, [.. own.Where(r => r.ValidFrom == latest).OrderBy(r => r.IncomeFrom)]);
        }

        warnings.Add(tariffs.Imported ? ToolPayrollWarnings.TariffCodeMissing : ToolPayrollWarnings.TariffNotImported);
        return (wanted, []);
    }

    private static NetSalaryItalyDto Italy(NetSalaryInput input, FrontierRules rules, ItalyFigures figures, List<string> warnings)
    {
        if (input.Year > ItalianPayrollParameters.Year)
        {
            warnings.Add(ToolPayrollWarnings.ItalianRulesUnconfirmed);
        }

        var taxable = Math.Max(
            0m,
            ToolAmounts.Round(figures.GrossChf * figures.Rate) - ToolAmounts.Round(figures.SocialChf * figures.Rate) - rules.FranchigiaEur);
        var deductions = ToolAmounts.Round(
            ItalianPayrollParameters.ComputeWorkDeduction(taxable) + ItalianPayrollParameters.ComputeTaxWedgeDeduction(taxable));
        var statement = Art165Calculator.Calculate(
            new Art165Input(PayrollFrontierRegimes.New, figures.GrossChf, figures.SocialChf, figures.SwissTaxChf, figures.Rate)
            {
                ItalianTaxCreditsEur = deductions,
            },
            rules);
        var grossIrpef = statement.Irpef.Brackets.Sum(b => Number(b.AmountEur));
        var residual = Number(statement.ResidualIrpefEur);

        // Surcharges are only owed when national tax remains after the deductions and the foreign tax credit.
        var surcharges = residual > 0m
            ? ToolAmounts.Round(taxable * input.ItalianSurchargePercent.GetValueOrDefault() / Hundred)
            : 0m;
        if (input.ItalianSurchargePercent is null)
        {
            warnings.Add(ToolPayrollWarnings.SurchargeMissing);
        }

        var due = residual + surcharges;
        var netYear = figures.NetEur - due;
        return new NetSalaryItalyDto(
            taxable,
            grossIrpef,
            Math.Min(grossIrpef, deductions),
            Number(statement.CreditArt165Eur),
            residual,
            surcharges,
            due,
            netYear,
            ToolAmounts.Round(netYear / input.SalariesPerYear.GetValueOrDefault()));
    }

    private static decimal Number(string text) => decimal.Parse(text, CultureInfo.InvariantCulture);

    private sealed record ItalyFigures(decimal GrossChf, decimal SocialChf, decimal SwissTaxChf, decimal Rate, decimal NetEur);
}
