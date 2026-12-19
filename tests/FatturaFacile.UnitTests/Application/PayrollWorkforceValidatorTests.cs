// <copyright file="PayrollWorkforceValidatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Grid;
using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.PayrollManagement;
using FatturaFacile.Domain.PayrollManagement;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The validators of the variable inputs, legal parameters, frontier nights, payslip lists and hiring simulations, and the simulator.</summary>
public sealed class PayrollWorkforceValidatorTests
{
    /// <summary>An input needs the employee and the wage type; the figures are numbers of a sane size.</summary>
    [Fact]
    public void Input_IsValidated()
    {
        var validator = new CreatePayrollInputCommandValidator();
        var valid = ValidInput();

        Assert.True(validator.Validate(valid).IsValid);
        Assert.True(validator.Validate(valid with
        {
            Year = new Optional<int?>(2026),
            Month = new Optional<int?>(12),
            Quantity = new Optional<decimal?>(8m),
            Rate = new Optional<decimal?>(-2m),
            Amount = new Optional<decimal?>(PayrollInputFields.MaximumFigure),
            Note = new Optional<string?>(new string('n', 255)),
        }).IsValid);
        Assert.Equal(["employee_id", "wage_type_code"], validator.Validate(new CreatePayrollInputCommand()).Errors.Select(e => e.PropertyName));
        Assert.Equal("wage_type_code", Assert.Single(validator.Validate(valid with { WageTypeCode = new Optional<string?>("1234567") }).Errors).PropertyName);
        Assert.Equal("year", Assert.Single(validator.Validate(valid with { Year = new Optional<int?>(1999) }).Errors).PropertyName);
        Assert.Equal("year", Assert.Single(validator.Validate(valid with { Year = new Optional<int?>(value: null) }).Errors).PropertyName);
        Assert.Equal("month", Assert.Single(validator.Validate(valid with { Month = new Optional<int?>(13) }).Errors).PropertyName);
        Assert.Equal("quantity", Assert.Single(validator.Validate(valid with { Quantity = new Optional<decimal?>(value: null) }).Errors).PropertyName);
        Assert.Equal("rate", Assert.Single(validator.Validate(valid with { Rate = new Optional<decimal?>(PayrollInputFields.MaximumFigure + 1m) }).Errors).PropertyName);
        Assert.Equal("amount", Assert.Single(validator.Validate(valid with { Amount = new Optional<decimal?>(-PayrollInputFields.MaximumFigure - 1m) }).Errors).PropertyName);
        Assert.Equal("note", Assert.Single(validator.Validate(valid with { Note = new Optional<string?>(new string('n', 256)) }).Errors).PropertyName);
        Assert.True(new UpdatePayrollInputCommandValidator().Validate(new UpdatePayrollInputCommand { Id = Guid.NewGuid(), EmployeeId = valid.EmployeeId, WageTypeCode = valid.WageTypeCode }).IsValid);
    }

    /// <summary>The lists of the inputs and the payslips accept the periods of the calendar.</summary>
    [Fact]
    public void Lists_AreValidated()
    {
        var inputs = new ListPayrollInputsQueryValidator();
        var payslips = new ListPayslipsQueryValidator();
        var grid = new GridRequest();

        Assert.True(inputs.Validate(new ListPayrollInputsQuery(grid, null, null, null)).IsValid);
        Assert.True(inputs.Validate(new ListPayrollInputsQuery(grid, Guid.NewGuid(), 2100, 12)).IsValid);
        Assert.Equal("year", Assert.Single(inputs.Validate(new ListPayrollInputsQuery(grid, null, 1999, null)).Errors).PropertyName);
        Assert.Equal("month", Assert.Single(inputs.Validate(new ListPayrollInputsQuery(grid, null, 2026, 0)).Errors).PropertyName);
        Assert.True(payslips.Validate(new ListPayslipsQuery(grid, null, null, null)).IsValid);
        Assert.True(payslips.Validate(new ListPayslipsQuery(grid, Guid.NewGuid(), 2000, 1)).IsValid);
        Assert.Equal("year", Assert.Single(payslips.Validate(new ListPayslipsQuery(grid, null, 2101, null)).Errors).PropertyName);
        Assert.Equal("month", Assert.Single(payslips.Validate(new ListPayslipsQuery(grid, null, 2026, 13)).Errors).PropertyName);
    }

    /// <summary>The legal parameters need figures with names and a source of 5 to 2000 characters, for a year of the calendar.</summary>
    [Fact]
    public void LegalParameters_AreValidated()
    {
        var validator = new SavePayrollLegalParametersCommandValidator();
        var valid = new SavePayrollLegalParametersCommand
        {
            Topic = "ahv",
            Year = 2026,
            Parameters = new Optional<IReadOnlyDictionary<string, decimal>?>(new Dictionary<string, decimal> { ["rate"] = 5.3m }),
            Source = new Optional<string?>("AHVG art. 5"),
        };

        Assert.True(validator.Validate(valid).IsValid);
        Assert.True(validator.Validate(valid with { Source = new Optional<string?>(new string('s', 2000)) }).IsValid);
        Assert.Equal(["parameters", "source"], validator.Validate(new SavePayrollLegalParametersCommand { Year = 2026 }).Errors.Select(e => e.PropertyName));
        Assert.Equal("year", Assert.Single(validator.Validate(valid with { Year = 1999 }).Errors).PropertyName);
        Assert.Equal("parameters", Assert.Single(validator.Validate(valid with { Parameters = new Optional<IReadOnlyDictionary<string, decimal>?>(new Dictionary<string, decimal>()) }).Errors).PropertyName);
        Assert.Equal("parameters", Assert.Single(validator.Validate(valid with { Parameters = new Optional<IReadOnlyDictionary<string, decimal>?>(new Dictionary<string, decimal> { [" "] = 1m }) }).Errors).PropertyName);
        Assert.Equal("source", Assert.Single(validator.Validate(valid with { Source = new Optional<string?>("abcd") }).Errors).PropertyName);
        Assert.Equal("source", Assert.Single(validator.Validate(valid with { Source = new Optional<string?>(new string('s', 2001)) }).Errors).PropertyName);
        Assert.Equal("source", Assert.Single(validator.Validate(valid with { Source = new Optional<string?>("  ") }).Errors).PropertyName);
    }

    /// <summary>The nights need a year of the agreement and 0 to 366 nights.</summary>
    [Fact]
    public void Nights_AreValidated()
    {
        var validator = new SaveFrontierNightsCommandValidator();
        var valid = new SaveFrontierNightsCommand { EmployeeId = Guid.NewGuid(), Year = new Optional<int?>(2026), NightsAway = new Optional<int?>(0) };

        Assert.True(validator.Validate(valid).IsValid);
        Assert.True(validator.Validate(valid with { Year = new Optional<int?>(2100), NightsAway = new Optional<int?>(366) }).IsValid);
        Assert.Equal(["year", "nights_away"], validator.Validate(new SaveFrontierNightsCommand()).Errors.Select(e => e.PropertyName));
        Assert.Equal("year", Assert.Single(validator.Validate(valid with { Year = new Optional<int?>(2023) }).Errors).PropertyName);
        Assert.Equal("nights_away", Assert.Single(validator.Validate(valid with { NightsAway = new Optional<int?>(-1) }).Errors).PropertyName);
        Assert.Equal("nights_away", Assert.Single(validator.Validate(valid with { NightsAway = new Optional<int?>(367) }).Errors).PropertyName);
    }

    /// <summary>The overview needs a year and a known version.</summary>
    [Fact]
    public void FrontierOverview_IsValidated()
    {
        var validator = new GetFrontierOverviewQueryValidator();

        Assert.True(validator.Validate(new GetFrontierOverviewQuery(2026, null)).IsValid);
        Assert.True(validator.Validate(new GetFrontierOverviewQuery(2026, "6.0")).IsValid);
        Assert.Equal("year", Assert.Single(validator.Validate(new GetFrontierOverviewQuery(null, null)).Errors).PropertyName);
        Assert.Equal("version", Assert.Single(validator.Validate(new GetFrontierOverviewQuery(2026, "7.0")).Errors).PropertyName);
    }

    /// <summary>A hiring simulation needs a year and exactly one of the gross and the target net; the other fields have ranges.</summary>
    [Fact]
    public void Hiring_IsValidated()
    {
        var validator = new SimulateHiringQueryValidator();
        var valid = ValidHiring();

        Assert.True(validator.Validate(valid).IsValid);
        Assert.True(validator.Validate(new SimulateHiringQuery { Year = valid.Year, TargetNetMonthly = new Optional<decimal?>(5000m) }).IsValid);
        Assert.True(validator.Validate(valid with
        {
            FteRatio = new Optional<decimal?>(1m),
            SalaryInstallmentsPerYear = new Optional<int?>(14),
            WithholdingTaxRatePercent = new Optional<decimal?>(0m),
            PensionFundEmployeeRatePercent = new Optional<decimal?>(100m),
            ResidenceCountry = new Optional<string?>("IT"),
        }).IsValid);
        Assert.Equal(["year", "annual_gross", "target_net_monthly"], validator.Validate(new SimulateHiringQuery()).Errors.Select(e => e.PropertyName));
        Assert.Equal("annual_gross", Assert.Single(validator.Validate(valid with { TargetNetMonthly = new Optional<decimal?>(1m) }).Errors).PropertyName);
        Assert.Equal("annual_gross", Assert.Single(validator.Validate(valid with { AnnualGross = new Optional<decimal?>(0m) }).Errors).PropertyName);
        Assert.Equal("annual_gross", Assert.Single(validator.Validate(valid with { AnnualGross = new Optional<decimal?>(SimulateHiringQuery.MaximumAnnualGross + 1m) }).Errors).PropertyName);
        Assert.Equal("target_net_monthly", Assert.Single(validator.Validate(new SimulateHiringQuery { Year = valid.Year, TargetNetMonthly = new Optional<decimal?>(0m) }).Errors).PropertyName);
        Assert.Equal("target_net_monthly", Assert.Single(validator.Validate(new SimulateHiringQuery { Year = valid.Year, TargetNetMonthly = new Optional<decimal?>(SimulateHiringQuery.MaximumTargetNet + 1m) }).Errors).PropertyName);
        Assert.Equal("fte_ratio", Assert.Single(validator.Validate(valid with { FteRatio = new Optional<decimal?>(0m) }).Errors).PropertyName);
        Assert.Equal("fte_ratio", Assert.Single(validator.Validate(valid with { FteRatio = new Optional<decimal?>(1.01m) }).Errors).PropertyName);
        Assert.Equal("salary_installments_per_year", Assert.Single(validator.Validate(valid with { SalaryInstallmentsPerYear = new Optional<int?>(11) }).Errors).PropertyName);
        Assert.Equal("salary_installments_per_year", Assert.Single(validator.Validate(valid with { SalaryInstallmentsPerYear = new Optional<int?>(15) }).Errors).PropertyName);
        Assert.Equal("withholding_tax_rate_percent", Assert.Single(validator.Validate(valid with { WithholdingTaxRatePercent = new Optional<decimal?>(100.5m) }).Errors).PropertyName);
        Assert.Equal("pension_fund_employee_rate_percent", Assert.Single(validator.Validate(valid with { PensionFundEmployeeRatePercent = new Optional<decimal?>(-1m) }).Errors).PropertyName);
        Assert.Equal("residence_country", Assert.Single(validator.Validate(valid with { ResidenceCountry = new Optional<string?>("ITA") }).Errors).PropertyName);
    }

    /// <summary>The simulator charges the contributions of the default rates and finds the gross of a target net.</summary>
    [Fact]
    public void Simulator_ComputesTheFigures()
    {
        var gross = HiringSimulator.Simulate(ValidHiring());

        Assert.Equal("90000.00", gross.AnnualGross);
        Assert.Equal("7500.00", gross.InstallmentGross);
        Assert.Equal("4770.00", gross.AhvEmployee);
        Assert.Equal("990.00", gross.AlvEmployee);
        Assert.Equal("63540.00", gross.BvgInsuredSalary);
        Assert.Equal("0.00", gross.WithholdingTax);
        Assert.Equal("4770.00", gross.AhvEmployer);
        Assert.Contains("default_contribution_rates", gross.Assumptions);
        Assert.DoesNotContain("gross_solved_from_target_net", gross.Assumptions);
        Assert.Equal(
            decimal.Parse(gross.AnnualGross, CultureInfo.InvariantCulture) + decimal.Parse(gross.TotalEmployerContributions, CultureInfo.InvariantCulture),
            decimal.Parse(gross.TotalCost, CultureInfo.InvariantCulture));
        Assert.Equal(
            decimal.Parse(gross.AnnualGross, CultureInfo.InvariantCulture) - decimal.Parse(gross.TotalDeductions, CultureInfo.InvariantCulture),
            decimal.Parse(gross.NetAnnual, CultureInfo.InvariantCulture));

        var solved = HiringSimulator.Simulate(new SimulateHiringQuery
        {
            Year = new Optional<int?>(2026),
            TargetNetMonthly = new Optional<decimal?>(6000m),
            SalaryInstallmentsPerYear = new Optional<int?>(13),
            DateOfBirth = new Optional<DateTime?>(new DateTime(1990, 5, 1, 0, 0, 0, DateTimeKind.Utc)),
            WithholdingTaxRatePercent = new Optional<decimal?>(10m),
            PensionFundEmployeeRatePercent = new Optional<decimal?>(5m),
        });
        var net = decimal.Parse(solved.NetMonthly, CultureInfo.InvariantCulture);

        Assert.InRange(net, 5999.9m, 6000.2m);
        Assert.Equal(13, solved.SalaryInstallmentsPerYear);
        Assert.Contains("gross_solved_from_target_net", solved.Assumptions);
        Assert.NotEqual("0.00", solved.WithholdingTax);
    }

    /// <summary>A minor pays no contribution, a part time employee has the pension threshold of the full time salary and a high salary stops the unemployment contribution at the ceiling.</summary>
    [Fact]
    public void Simulator_HandlesTheEdges()
    {
        var minor = HiringSimulator.Simulate(ValidHiring() with { DateOfBirth = new Optional<DateTime?>(new DateTime(2012, 1, 1, 0, 0, 0, DateTimeKind.Utc)) });
        var partTime = HiringSimulator.Simulate(ValidHiring() with { AnnualGross = new Optional<decimal?>(30_000m), FteRatio = new Optional<decimal?>(0.5m) });
        var high = HiringSimulator.Simulate(ValidHiring() with { AnnualGross = new Optional<decimal?>(300_000m) });
        var low = HiringSimulator.Simulate(ValidHiring() with { AnnualGross = new Optional<decimal?>(10_000m) });

        Assert.Equal("0.00", minor.AhvEmployee);
        Assert.Equal("0.00", minor.AlvEmployee);
        Assert.Equal("0.50", partTime.FteRatio);
        Assert.Equal("16770.00", partTime.BvgInsuredSalary);
        Assert.Equal("1630.20", high.AlvEmployee);
        Assert.Equal("0.00", low.BvgInsuredSalary);
        Assert.Throws<ArgumentNullException>(() => HiringSimulator.Simulate(null!));
    }

    /// <summary>The figures are formatted with a fixed number of decimals and the legal topics are the documented ones.</summary>
    [Fact]
    public void Figures_AndTopics_AreDefined()
    {
        Assert.Equal("8.0000", PayrollFigures.Fixed(8m, 4));
        Assert.Equal("0.13", PayrollFigures.Fixed(0.125m, 2));
        Assert.Equal(8, PayrollLegalTopics.All.Count);
        Assert.Equal(4, PayrollPayslipLineKinds.All.Count);
        Assert.Equal(["a"], PayrollPayslipWarnings.Read("[\"a\"]"));
        Assert.Empty(PayrollPayslipWarnings.Read(null));
        Assert.Empty(PayrollPayslipWarnings.Read("not json"));
        Assert.Empty(PayrollPayslipWarnings.Read("null"));
    }

    private static CreatePayrollInputCommand ValidInput() => new()
    {
        EmployeeId = new Optional<Guid?>(Guid.NewGuid()),
        WageTypeCode = new Optional<string?>("1000"),
    };

    private static SimulateHiringQuery ValidHiring() => new()
    {
        Year = new Optional<int?>(2026),
        AnnualGross = new Optional<decimal?>(90_000m),
    };
}
