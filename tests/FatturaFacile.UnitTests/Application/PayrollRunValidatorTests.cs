// <copyright file="PayrollRunValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Payroll.Swiss;
using FatturaFacile.Application.PayrollManagement;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Domain.PayrollManagement;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The validators of the payroll run routes, the totals of a run and the calculation of a month.</summary>
public sealed class PayrollRunValidatorTests
{
    /// <summary>The list of the runs accepts the years of the calendar.</summary>
    [Fact]
    public void RunList_IsValidated()
    {
        var validator = new ListPayrollRunsQueryValidator();

        Assert.True(validator.Validate(new ListPayrollRunsQuery(new GridRequest(), null)).IsValid);
        Assert.True(validator.Validate(new ListPayrollRunsQuery(new GridRequest(), 2000)).IsValid);
        Assert.Equal("year", Assert.Single(validator.Validate(new ListPayrollRunsQuery(new GridRequest(), 2101)).Errors).PropertyName);
    }

    /// <summary>A calculation takes an optional year, month and payment day.</summary>
    [Fact]
    public void Calculation_IsValidated()
    {
        var validator = new CalculatePayrollMonthCommandValidator();

        Assert.True(validator.Validate(new CalculatePayrollMonthCommand()).IsValid);
        Assert.True(validator.Validate(new CalculatePayrollMonthCommand
        {
            Year = new Optional<int?>(2026),
            Month = new Optional<int?>(12),
            PaymentDate = new Optional<DateOnly?>(new DateOnly(2026, 12, 20)),
        }).IsValid);
        Assert.Equal("year", Assert.Single(validator.Validate(new CalculatePayrollMonthCommand { Year = new Optional<int?>(1999) }).Errors).PropertyName);
        Assert.Equal("month", Assert.Single(validator.Validate(new CalculatePayrollMonthCommand { Month = new Optional<int?>(0) }).Errors).PropertyName);
    }

    /// <summary>A preview needs the employee and a day between the years 2000 and 2100.</summary>
    [Fact]
    public void Preview_IsValidated()
    {
        var validator = new PreviewPayrollQueryValidator();
        var valid = new PreviewPayrollQuery { EmployeeId = new Optional<Guid?>(Guid.NewGuid()) };

        Assert.True(validator.Validate(valid).IsValid);
        Assert.True(validator.Validate(valid with { TargetMonth = new Optional<DateOnly?>(new DateOnly(2026, 4, 15)) }).IsValid);
        Assert.Equal("employee_id", Assert.Single(validator.Validate(new PreviewPayrollQuery()).Errors).PropertyName);
        Assert.Equal("target_month", Assert.Single(validator.Validate(valid with { TargetMonth = new Optional<DateOnly?>(new DateOnly(1999, 1, 1)) }).Errors).PropertyName);
        Assert.True(new SimulatePayrollQueryValidator().Validate(new SimulatePayrollQuery()).IsValid);
    }

    /// <summary>A reopening needs a reason of 5 to 1000 characters.</summary>
    [Fact]
    public void Reopening_IsValidated()
    {
        var validator = new ReopenPayrollMonthCommandValidator();
        var valid = new ReopenPayrollMonthCommand { Id = Guid.NewGuid(), Reason = new Optional<string?>("A correction") };

        Assert.True(validator.Validate(valid).IsValid);
        Assert.True(validator.Validate(valid with { Reason = new Optional<string?>(new string('r', ReopenPayrollMonthCommand.MaximumReasonLength)) }).IsValid);
        Assert.Equal("reason", Assert.Single(validator.Validate(new ReopenPayrollMonthCommand { Id = valid.Id }).Errors).PropertyName);
        Assert.Equal("reason", Assert.Single(validator.Validate(valid with { Reason = new Optional<string?>("   ") }).Errors).PropertyName);
        Assert.Equal("reason", Assert.Single(validator.Validate(valid with { Reason = new Optional<string?>("four") }).Errors).PropertyName);
        Assert.Equal("reason", Assert.Single(validator.Validate(valid with { Reason = new Optional<string?>(new string('r', ReopenPayrollMonthCommand.MaximumReasonLength + 1)) }).Errors).PropertyName);
    }

    /// <summary>The allocations of the payment batches need a bank account and valid employees, at most 50.</summary>
    [Fact]
    public void PaymentBatches_AreValidated()
    {
        var validator = new CreatePayrollPaymentBatchesCommandValidator();
        var account = Guid.NewGuid();
        var valid = new CreatePayrollPaymentBatchesCommand
        {
            Id = Guid.NewGuid(),
            Allocations = [new PayrollPaymentAllocation(account, [Guid.NewGuid()], DepartmentId: null), new PayrollPaymentAllocation(account, EmployeeIds: null, Guid.NewGuid())],
        };

        Assert.True(validator.Validate(valid).IsValid);
        Assert.Equal("allocations", Assert.Single(validator.Validate(new CreatePayrollPaymentBatchesCommand { Id = valid.Id }).Errors).PropertyName);
        Assert.Equal("allocations", Assert.Single(validator.Validate(valid with { Allocations = [] }).Errors).PropertyName);
        Assert.Equal("allocations", Assert.Single(validator.Validate(valid with { Allocations = [.. Enumerable.Repeat(new PayrollPaymentAllocation(account, null, null), CreatePayrollPaymentBatchesCommand.MaximumAllocations + 1)] }).Errors).PropertyName);
        Assert.True(validator.Validate(valid with { Allocations = [.. Enumerable.Repeat(new PayrollPaymentAllocation(account, null, null), CreatePayrollPaymentBatchesCommand.MaximumAllocations)] }).IsValid);
        var invalid = validator.Validate(valid with { Allocations = [new PayrollPaymentAllocation(null, [null], DepartmentId: null)] }).Errors.Select(e => e.PropertyName).ToArray();
        Assert.Equal(["allocations.0.bank_account_id", "allocations.0.employee_ids"], invalid);
    }

    /// <summary>The labour cost report needs a year; the month and the grouping are optional.</summary>
    [Fact]
    public void LabourCost_IsValidated()
    {
        var validator = new GetLabourCostReportQueryValidator();

        Assert.True(validator.Validate(new GetLabourCostReportQuery(2026, null, null)).IsValid);
        Assert.True(validator.Validate(new GetLabourCostReportQuery(2026, 12, GetLabourCostReportQuery.Sites)).IsValid);
        Assert.True(validator.Validate(new GetLabourCostReportQuery(2026, 1, GetLabourCostReportQuery.Departments)).IsValid);
        Assert.Equal("year", Assert.Single(validator.Validate(new GetLabourCostReportQuery(null, null, null)).Errors).PropertyName);
        Assert.Equal("month", Assert.Single(validator.Validate(new GetLabourCostReportQuery(2026, 0, null)).Errors).PropertyName);
        Assert.Equal("group_by", Assert.Single(validator.Validate(new GetLabourCostReportQuery(2026, null, "team")).Errors).PropertyName);
        Assert.Equal(GetLabourCostReportQuery.Departments, new GetLabourCostReportQuery(2026, null, null).Grouping);
        Assert.Equal(GetLabourCostReportQuery.Sites, new GetLabourCostReportQuery(2026, null, GetLabourCostReportQuery.Sites).Grouping);
    }

    /// <summary>The year end report needs a year and a known version of the layout.</summary>
    [Fact]
    public void YearEnd_IsValidated()
    {
        var report = new GetYearEndReportQueryValidator();
        var export = new ExportYearEndReportQueryValidator();

        Assert.True(report.Validate(new GetYearEndReportQuery(2026, null)).IsValid);
        Assert.True(report.Validate(new GetYearEndReportQuery(2026, "6.0")).IsValid);
        Assert.Equal("year", Assert.Single(report.Validate(new GetYearEndReportQuery(null, null)).Errors).PropertyName);
        Assert.Equal("version", Assert.Single(report.Validate(new GetYearEndReportQuery(2026, "7.0")).Errors).PropertyName);
        Assert.True(export.Validate(new ExportYearEndReportQuery(2026, "5.0")).IsValid);
        Assert.Equal("year", Assert.Single(export.Validate(new ExportYearEndReportQuery(1999, null)).Errors).PropertyName);
    }

    /// <summary>The totals of a run are added up, kept as JSON and read back; a broken row reads as empty.</summary>
    [Fact]
    public void Totals_AreAddedUp_AndKept()
    {
        var totals = PayrollRunTotals.Of(
        [
            new PayrollPayslip { GrossSalary = 100.005m, NetSalary = 80m },
            new PayrollPayslip { GrossSalary = 50m, NetSalary = 40.5m },
        ]);

        Assert.Equal(2, totals.Employees);
        Assert.Equal(150.01m, totals.Gross);
        Assert.Equal(120.5m, totals.Net);
        Assert.Equal(0, PayrollRunTotals.None.Employees);
        var read = PayrollRunTotals.Read(totals.ToJson());
        Assert.Equal("2", read["employees_count"]);
        Assert.Equal("150.01", read["total_gross"]);
        Assert.Equal("120.50", read["total_net"]);
        Assert.Empty(PayrollRunTotals.Read(null));
        Assert.Empty(PayrollRunTotals.Read(" "));
        Assert.Empty(PayrollRunTotals.Read("{broken"));
        Assert.Empty(PayrollRunTotals.Read("null"));
    }

    /// <summary>The errors of the run routes carry their codes and fields.</summary>
    [Fact]
    public void Errors_CarryTheirCodes()
    {
        Assert.Equal("payroll_run_not_found", PayrollErrors.RunNotFound().Code);
        Assert.Equal("payroll_run_locked", PayrollErrors.RunLocked().Code);
        Assert.Equal("payroll_run_not_calculated", PayrollErrors.RunNotCalculated().Code);
        Assert.Equal("payroll_run_not_approved", PayrollErrors.RunNotApproved().Code);
        Assert.Equal("payroll_run_not_final", PayrollErrors.RunNotFinal().Code);
        Assert.Equal("payroll_run_not_reopenable", PayrollErrors.RunNotReopenable().Code);
        Assert.Equal("payroll_run_no_employees", PayrollErrors.NoEmployeesInMonth().Code);
        Assert.Equal("payroll_employee_not_employed", PayrollErrors.EmployeeNotEmployed().Code);
        Assert.Equal("payroll_nothing_to_pay", PayrollErrors.NothingToPay().Code);
        Assert.Equal("allocations.2.bank_account_id", PayrollErrors.AllocationBankAccountInvalid(2).Field);
        Assert.Equal("allocations.3.employee_ids", PayrollErrors.AllocationEmployeeInvalid(3).Field);
    }

    /// <summary>A monthly salary is paid with the default Swiss contributions.</summary>
    [Fact]
    public void MonthlySalary_IsCalculated()
    {
        var result = PayrollMonthCalculator.Calculate(Basis(Person(120_000m)), 2026, 3)!;
        var lines = result.Lines.ToDictionary(l => l.WageTypeCode);
        var insured = SwissPayrollRules.BvgCoordinatedSalary(120_000m, 2026);
        var bvg = FrontierDecimals.Round(insured * 5m / 100m / 12m);

        Assert.Equal(30m, result.Payslip.PaidDays);
        Assert.Equal(10_000m, result.Payslip.GrossSalary);
        Assert.Equal(10_000m, result.Payslip.AhvBasis);
        Assert.Equal(10_000m, result.Payslip.AlvBasis);
        Assert.Equal(insured, result.Payslip.BvgInsuredSalary);
        Assert.Equal(0m, result.Payslip.WithholdingTaxBasis);
        Assert.Equal(10_000m, lines["1000"].Amount);
        Assert.Equal(-530m, lines["9000"].Amount);
        Assert.Equal(-110m, lines["9010"].Amount);
        Assert.Equal(-bvg, lines["9040"].Amount);
        Assert.Equal(530m, lines["9500"].Amount);
        Assert.Equal(110m, lines["9510"].Amount);
        Assert.Equal(bvg, lines["9540"].Amount);
        Assert.Equal(640m + bvg, result.Payslip.EmployeeDeductions);
        Assert.Equal(10_000m - 640m - bvg, result.Payslip.NetSalary);
        Assert.Equal(640m + bvg, result.Payslip.EmployerContributions);
        Assert.Equal(Enumerable.Range(1, result.Lines.Count), result.Lines.Select(l => l.SortOrder));
        Assert.All(result.Lines, l => Assert.Equal(result.Payslip.Id, l.PayslipId));
        Assert.Empty(PayrollPayslipWarnings.Read(result.Payslip.Warnings));
        Assert.Equal(SwissPayrollRules.RoundTo5Centimes(result.Payslip.NetSalary), result.Payslip.PayoutAmount);
    }

    /// <summary>A part-time employee is insured on the full-time salary and the unemployment insurance has a ceiling.</summary>
    [Fact]
    public void PartTimeAndHighSalaries_AreHandled()
    {
        var part = Person(60_000m);
        part.FteRatio = 0.5m;
        var zero = Person(60_000m);
        zero.FteRatio = 0m;
        var rich = PayrollMonthCalculator.Calculate(Basis(Person(600_000m)), 2026, 3)!;

        var half = PayrollMonthCalculator.Calculate(Basis(part), 2026, 3)!;
        var fallback = PayrollMonthCalculator.Calculate(Basis(zero), 2026, 3)!;

        Assert.Equal(FrontierDecimals.Round(SwissPayrollRules.BvgCoordinatedSalary(120_000m, 2026) * 0.5m), half.Payslip.BvgInsuredSalary);
        Assert.Equal(SwissPayrollRules.BvgCoordinatedSalary(60_000m, 2026), fallback.Payslip.BvgInsuredSalary);
        Assert.Equal(50_000m, rich.Payslip.AhvBasis);
        Assert.Equal(12_350m, rich.Payslip.AlvBasis);
        Assert.Equal(12_350m, rich.Payslip.UvgBasis);
        Assert.Equal(50_000m, rich.Payslip.KtgBasis);
    }

    /// <summary>The month of hiring and of leaving is paid with the 30 day convention; nothing is paid outside the employment.</summary>
    [Fact]
    public void PartialMonths_AreProRated()
    {
        var hired = Person(60_000m, hired: new DateOnly(2026, 3, 16));
        var left = Person(60_000m, terminated: new DateOnly(2026, 3, 10));
        var later = Person(60_000m, hired: new DateOnly(2026, 5, 1));
        var gone = Person(60_000m, terminated: new DateOnly(2026, 2, 28));

        Assert.Equal(2_500m, PayrollMonthCalculator.Calculate(Basis(hired), 2026, 3)!.Payslip.GrossSalary);
        Assert.Equal(15m, PayrollMonthCalculator.Calculate(Basis(hired), 2026, 3)!.Payslip.PaidDays);
        Assert.Equal(10m, PayrollMonthCalculator.Calculate(Basis(left), 2026, 3)!.Payslip.PaidDays);
        Assert.Null(PayrollMonthCalculator.Calculate(Basis(later), 2026, 3));
        Assert.Null(PayrollMonthCalculator.Calculate(Basis(gone), 2026, 3));
    }

    /// <summary>An hourly employee is paid the hours of the month with the holiday compensation.</summary>
    [Fact]
    public void HourlyWage_IsCalculated()
    {
        var profile = new PayrollEmployeeProfile { PayType = PayrollPayTypes.Hourly, HourlyWage = 30m, WeeklyHours = 40m, HolidayWeeks = 4 };
        var noHoliday = new PayrollEmployeeProfile { PayType = PayrollPayTypes.Hourly, HourlyWage = null, WeeklyHours = 40m, HolidayWeeks = 0 };
        var person = Person(0m);
        person.HourlyCostRate = 25m;

        var result = PayrollMonthCalculator.Calculate(Basis(Person(0m), profile), 2026, 3)!;
        var fallback = PayrollMonthCalculator.Calculate(Basis(person, noHoliday), 2026, 3)!;

        Assert.Equal(173.33m, ByCode(result, "1005").Quantity);
        Assert.Equal(5_199.9m, ByCode(result, "1005").Amount);
        Assert.Equal(433.15m, ByCode(result, "1006").Amount);
        Assert.Equal(5_633.05m, result.Payslip.GrossSalary);
        Assert.Equal(4_333.25m, fallback.Payslip.GrossSalary);
        Assert.False(HasCode(fallback, "1006"));
    }

    /// <summary>The withholding tax is taken on the gross salary of a subject; a missing rate is warned about.</summary>
    [Fact]
    public void WithholdingTax_IsTaken_FromTheProfile()
    {
        var profile = new PayrollEmployeeProfile { IsWithholdingTaxSubject = true, WithholdingTaxRatePercent = 10m, WithholdingTaxCode = "A0N", WorkCanton = "TI", PensionFundEmployeeRatePercent = 0m };
        var noRate = new PayrollEmployeeProfile { IsWithholdingTaxSubject = true };

        var taxed = PayrollMonthCalculator.Calculate(Basis(Person(120_000m), profile), 2026, 3)!;
        var warned = PayrollMonthCalculator.Calculate(Basis(Person(120_000m), noRate), 2026, 3)!;

        Assert.Equal(-1_000m, ByCode(taxed, "9050").Amount);
        Assert.Equal(10_000m, taxed.Payslip.WithholdingTaxBasis);
        Assert.Equal(10m, taxed.Payslip.WithholdingTaxRatePercent);
        Assert.Equal("A0N", taxed.Payslip.WithholdingTaxCode);
        Assert.Equal("TI", taxed.Payslip.WithholdingTaxCanton);
        Assert.False(HasCode(taxed, "9040", "9540"));
        Assert.Equal(["withholding_tax_rate_missing"], PayrollPayslipWarnings.Read(warned.Payslip.Warnings));
        Assert.False(HasCode(warned, "9050"));
    }

    /// <summary>The rates of the profile replace the defaults and the inputs add earnings or deductions.</summary>
    [Fact]
    public void ProfileRates_AndInputs_AreApplied()
    {
        var profile = new PayrollEmployeeProfile
        {
            NonOccupationalAccidentRatePercent = 1m,
            DailySicknessRatePercent = 0.5m,
            OccupationalAccidentRatePercent = 0.2m,
            FamilyAllowanceFundRatePercent = 2m,
            SalaryInstallmentsPerYear = 13,
        };
        var inputs = new List<PayrollTimeInput>
        {
            new() { WageTypeCode = "1100", Amount = 500m, Quantity = 2m, Rate = 250m, Note = "Overtime" },
            new() { WageTypeCode = "2000", Amount = -100m, Note = "Advance" },
        };

        var result = PayrollMonthCalculator.Calculate(new PayrollMonthBasis(Person(130_000m), profile, inputs), 2026, 3)!;
        var lines = result.Lines.ToDictionary(l => l.WageTypeCode);

        Assert.Equal(10_500m, result.Payslip.GrossSalary);
        Assert.Equal("earning", lines["1100"].Kind);
        Assert.Equal("Overtime", lines["1100"].Description);
        Assert.Equal("deduction", lines["2000"].Kind);
        Assert.Equal(-100m, lines["2000"].Amount);
        Assert.Equal(-105m, lines["9020"].Amount);
        Assert.Equal(-52.5m, lines["9030"].Amount);
        Assert.Equal(21m, lines["9520"].Amount);
        Assert.Equal(210m, lines["9550"].Amount);
        Assert.Equal(result.Payslip.GrossSalary - result.Payslip.EmployeeDeductions, result.Payslip.NetSalary);
    }

    /// <summary>An employee without any pay is warned about.</summary>
    [Fact]
    public void NoPay_IsWarnedAbout()
    {
        var result = PayrollMonthCalculator.Calculate(Basis(Person(0m)), 2026, 3)!;

        Assert.Equal(0m, result.Payslip.GrossSalary);
        Assert.Equal(["no_pay"], PayrollPayslipWarnings.Read(result.Payslip.Warnings));
        Assert.Throws<ArgumentNullException>(() => PayrollMonthCalculator.Calculate(null!, 2026, 3));
    }

    private static PayrollPayslipLine ByCode(PayrollMonthResult result, string code) =>
        result.Lines.Single(l => string.Equals(l.WageTypeCode, code, StringComparison.Ordinal));

    private static bool HasCode(PayrollMonthResult result, params string[] codes) =>
        result.Lines.Any(l => codes.Contains(l.WageTypeCode, StringComparer.Ordinal));

    private static PayrollMonthBasis Basis(Employee employee, PayrollEmployeeProfile? profile = null) => new(employee, profile, []);

    private static Employee Person(decimal annualSalary, DateOnly? hired = null, DateOnly? terminated = null) => new()
    {
        FullName = "Anna Verdi",
        BaseAnnualSalary = annualSalary,
        HireDate = hired ?? new DateOnly(2018, 1, 1),
        TerminationDate = terminated,
    };
}
