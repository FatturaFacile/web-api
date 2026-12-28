// <copyright file="PayrollMonthCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;
using FatturaFacile.Application.Payroll.Swiss;
using FatturaFacile.Domain.Entities;
using FatturaFacile.Domain.PayrollManagement;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>
/// Calculates the Swiss payslip of an employee for a month with the default contribution rates of <see cref="SwissPayrollSettings"/>:
/// the base salary of the employee or the hourly wage of the profile, the variable inputs of the month, AHV, ALV, accident, daily sickness,
/// pension fund and withholding tax of the employee and the contributions of the employer. It is an estimate, not a Swissdec calculation.
/// </summary>
public static class PayrollMonthCalculator
{
    /// <summary>The warning of an employee without any pay.</summary>
    public const string NoPayWarning = "no_pay";

    /// <summary>The warning of a withholding tax subject without a rate.</summary>
    public const string WithholdingTaxRateMissingWarning = "withholding_tax_rate_missing";

    private const decimal Hundred = 100m;
    private const decimal MonthsPerYear = 12m;
    private const decimal DaysPerMonth = 30m;
    private const decimal WeeksPerYear = 52m;

    /// <summary>Calculates a payslip.</summary>
    /// <param name="basis">The employee, the profile and the inputs.</param>
    /// <param name="year">The calendar year.</param>
    /// <param name="month">The month (1-12).</param>
    /// <returns>The payslip, or <see langword="null"/> when the employee is not employed in the month.</returns>
    public static PayrollMonthResult? Calculate(PayrollMonthBasis basis, int year, int month)
    {
        ArgumentNullException.ThrowIfNull(basis);
        var employee = basis.Employee;
        var profile = basis.Profile;
        var hired = employee.HireDate.ToDateTime(TimeOnly.MinValue);
        var terminated = employee.TerminationDate?.ToDateTime(TimeOnly.MinValue);
        var paidDays = SwissPayrollRules.PaidDays(year, month, hired, terminated);
        if (paidDays <= 0m)
        {
            return null;
        }

        var settings = Settings(basis.Settings);
        var installments = Math.Max(profile?.SalaryInstallmentsPerYear ?? 12, 1);
        var fte = employee.FteRatio > 0m ? employee.FteRatio : 1m;
        var warnings = new List<string>();
        var lines = new List<PayrollPayslipLine>();

        AddPay(lines, basis, paidDays, installments);
        foreach (var input in basis.Inputs.OrderBy(i => i.WageTypeCode, StringComparer.Ordinal))
        {
            var amount = FrontierDecimals.Round(input.Amount);
            lines.Add(Line(input.WageTypeCode, input.Note, amount, amount < 0m ? PayrollPayslipLineKinds.Deduction : PayrollPayslipLineKinds.Earning, input.Quantity, input.Rate));
        }

        var gross = FrontierDecimals.Round(lines.Where(l => string.Equals(l.Kind, PayrollPayslipLineKinds.Earning, StringComparison.Ordinal)).Sum(l => l.Amount));
        if (gross <= 0m)
        {
            warnings.Add(NoPayWarning);
        }

        var ahvBasis = gross;
        var alvBasis = Math.Min(gross, settings.AlvAnnualCeiling / MonthsPerYear);
        var uvgBasis = Math.Min(gross, settings.UvgAnnualCeiling / MonthsPerYear);
        var ktgBasis = gross;
        var insured = FrontierDecimals.Round(SwissPayrollRules.BvgCoordinatedSalary(gross * installments / fte, year) * fte);
        var pensionRate = profile?.PensionFundEmployeeRatePercent
            ?? (SwissPayrollRules.BvgAgeCreditPercent(dateOfBirth: null, year) * ((Hundred - settings.BvgEmployerSharePercent) / Hundred));
        var bvg = FrontierDecimals.Round(insured * pensionRate / Hundred / installments);
        var subject = profile?.IsWithholdingTaxSubject == true;
        var taxRate = profile?.WithholdingTaxRatePercent ?? 0m;
        if (subject && profile?.WithholdingTaxRatePercent is null)
        {
            warnings.Add(WithholdingTaxRateMissingWarning);
        }

        var tax = subject ? FrontierDecimals.Round(gross * taxRate / Hundred) : 0m;
        var deductions = new (string Code, string Description, decimal Amount)[]
        {
            (SwissWageTypeCodes.Ahv, "AHV/IV/EO", FrontierDecimals.Round(ahvBasis * settings.AhvEmployeeRatePercent / Hundred)),
            (SwissWageTypeCodes.Alv, "ALV", FrontierDecimals.Round(alvBasis * settings.AlvEmployeeRatePercent / Hundred)),
            (SwissWageTypeCodes.Nbu, "Non-occupational accident", FrontierDecimals.Round(uvgBasis * (profile?.NonOccupationalAccidentRatePercent ?? settings.NbuEmployeeRatePercent) / Hundred)),
            (SwissWageTypeCodes.Ktg, "Daily sickness allowance", FrontierDecimals.Round(ktgBasis * (profile?.DailySicknessRatePercent ?? settings.KtgEmployeeRatePercent) / Hundred)),
            (SwissWageTypeCodes.Bvg, "Pension fund", bvg),
            (SwissWageTypeCodes.WithholdingTax, "Withholding tax", tax),
        };
        foreach (var (code, description, amount) in deductions.Where(d => d.Amount != 0m || string.Equals(d.Code, SwissWageTypeCodes.Ahv, StringComparison.Ordinal)))
        {
            lines.Add(Line(code, description, -amount, PayrollPayslipLineKinds.Deduction));
        }

        var employerShare = settings.BvgEmployerSharePercent;
        var employer = new (string Code, string Description, decimal Amount)[]
        {
            (SwissWageTypeCodes.AhvEmployer, "AHV/IV/EO employer", FrontierDecimals.Round(ahvBasis * settings.AhvEmployerRatePercent / Hundred)),
            (SwissWageTypeCodes.AlvEmployer, "ALV employer", FrontierDecimals.Round(alvBasis * settings.AlvEmployerRatePercent / Hundred)),
            (SwissWageTypeCodes.BuEmployer, "Occupational accident", FrontierDecimals.Round(uvgBasis * (profile?.OccupationalAccidentRatePercent ?? settings.BuEmployerRatePercent) / Hundred)),
            (SwissWageTypeCodes.KtgEmployer, "Daily sickness allowance employer", FrontierDecimals.Round(ktgBasis * settings.KtgEmployerRatePercent / Hundred)),
            (SwissWageTypeCodes.BvgEmployer, "Pension fund employer", FrontierDecimals.Round(bvg * employerShare / (Hundred - employerShare))),
            (SwissWageTypeCodes.FakEmployer, "Family allowance fund", FrontierDecimals.Round(ahvBasis * (profile?.FamilyAllowanceFundRatePercent ?? settings.FakEmployerRatePercent) / Hundred)),
        };
        foreach (var (code, description, amount) in employer.Where(e => e.Amount != 0m))
        {
            lines.Add(Line(code, description, amount, PayrollPayslipLineKinds.Employer));
        }

        for (var index = 0; index < lines.Count; index++)
        {
            lines[index].SortOrder = index + 1;
        }

        var totalDeductions = FrontierDecimals.Round(-lines.Where(l => string.Equals(l.Kind, PayrollPayslipLineKinds.Deduction, StringComparison.Ordinal)).Sum(l => l.Amount));
        var net = FrontierDecimals.Round(gross - totalDeductions);
        var payslip = new PayrollPayslip
        {
            EmployeeId = employee.Id,
            Year = year,
            Month = month,
            EmployeeName = employee.FullName,
            PaidDays = paidDays,
            GrossSalary = gross,
            AhvBasis = FrontierDecimals.Round(ahvBasis),
            AlvBasis = FrontierDecimals.Round(alvBasis),
            UvgBasis = FrontierDecimals.Round(uvgBasis),
            KtgBasis = FrontierDecimals.Round(ktgBasis),
            BvgInsuredSalary = insured,
            WithholdingTaxBasis = subject ? gross : 0m,
            WithholdingTaxRatePercent = subject ? taxRate : 0m,
            WithholdingTaxCode = subject ? profile?.WithholdingTaxCode : null,
            WithholdingTaxCanton = subject ? profile?.WorkCanton : null,
            EmployeeDeductions = totalDeductions,
            NetSalary = net,
            PayoutAmount = SwissPayrollRules.RoundTo5Centimes(net),
            EmployerContributions = FrontierDecimals.Round(lines.Where(l => string.Equals(l.Kind, PayrollPayslipLineKinds.Employer, StringComparison.Ordinal)).Sum(l => l.Amount)),
            Warnings = JsonSerializer.Serialize(warnings),
        };
        foreach (var line in lines)
        {
            line.PayslipId = payslip.Id;
        }

        return new PayrollMonthResult(payslip, lines);
    }

    private static void AddPay(List<PayrollPayslipLine> lines, PayrollMonthBasis basis, decimal paidDays, int installments)
    {
        var profile = basis.Profile;
        if (profile is not null && string.Equals(profile.PayType, PayrollPayTypes.Hourly, StringComparison.Ordinal))
        {
            var wage = profile.HourlyWage ?? basis.Employee.HourlyCostRate;
            var hours = FrontierDecimals.Round(profile.WeeklyHours * WeeksPerYear / MonthsPerYear * paidDays / DaysPerMonth);
            var pay = FrontierDecimals.Round(hours * wage);
            lines.Add(Line(SwissWageTypeCodes.HourlyWage, "Hourly wage", pay, PayrollPayslipLineKinds.Earning, hours, wage));
            var holiday = FrontierDecimals.Round(pay * SwissPayrollRules.HolidayCompensationPercent(profile.HolidayWeeks) / Hundred);
            if (holiday != 0m)
            {
                lines.Add(Line(SwissWageTypeCodes.HolidayCompensation, "Holiday compensation", holiday, PayrollPayslipLineKinds.Earning));
            }

            return;
        }

        var installment = basis.Employee.BaseAnnualSalary / installments;
        var rate = installment / DaysPerMonth;
        lines.Add(Line(SwissWageTypeCodes.MonthlySalary, "Monthly salary", FrontierDecimals.Round(rate * paidDays), PayrollPayslipLineKinds.Earning, paidDays, FrontierDecimals.Round(rate, 4)));
    }

    private static PayrollPayslipLine Line(string code, string? description, decimal amount, string kind, decimal quantity = 0m, decimal rate = 0m) => new()
    {
        WageTypeCode = code,
        Description = description,
        Amount = amount,
        Kind = kind,
        Quantity = quantity,
        Rate = rate,
    };

    private static SwissPayrollSettings Settings(PayrollSwissSettings? saved) => saved is null
        ? new SwissPayrollSettings()
        : new SwissPayrollSettings
        {
            AhvEmployeeRatePercent = saved.AhvEmployeeRatePercent,
            AhvEmployerRatePercent = saved.AhvEmployerRatePercent,
            AhvAdministrationCostPercent = saved.AhvAdministrationCostPercent,
            AlvEmployeeRatePercent = saved.AlvEmployeeRatePercent,
            AlvEmployerRatePercent = saved.AlvEmployerRatePercent,
            AlvAnnualCeiling = saved.AlvAnnualCeiling,
            UvgAnnualCeiling = saved.UvgAnnualCeiling,
            NbuEmployeeRatePercent = saved.NbuEmployeeRatePercent,
            BuEmployerRatePercent = saved.BuEmployerRatePercent,
            KtgEmployeeRatePercent = saved.KtgEmployeeRatePercent,
            KtgEmployerRatePercent = saved.KtgEmployerRatePercent,
            FakEmployerRatePercent = saved.FakEmployerRatePercent,
            BvgEmployerSharePercent = saved.BvgEmployerSharePercent,
            BvgRiskRatePercent = saved.BvgRiskRatePercent,
            PensionerAllowanceMonthly = saved.PensionerAllowanceMonthly,
            DefaultWorkCanton = saved.DefaultCanton,
        };
}
