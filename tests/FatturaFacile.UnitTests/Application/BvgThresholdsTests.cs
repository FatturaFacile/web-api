// <copyright file="BvgThresholdsTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;
using FatturaFacile.Application.Payroll.Employees;
using FatturaFacile.Application.Payroll.Swiss;
using FatturaFacile.Application.PayrollManagement;
using FatturaFacile.Application.Strategies.Swiss;
using FatturaFacile.Domain.HumanResources;
using FatturaFacile.Infrastructure.Persistence.Seeding;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The BVG limit amounts are chosen by the year of the payroll period: 2026 and 2027 differ.</summary>
public sealed class BvgThresholdsTests
{
    /// <summary>Each year takes the last set that started before it.</summary>
    /// <param name="year">The payroll year.</param>
    /// <param name="entry">The entry threshold.</param>
    /// <param name="deduction">The coordination deduction.</param>
    /// <param name="maximum">The upper limit.</param>
    /// <param name="minimum">The minimum coordinated salary.</param>
    [Theory]
    [InlineData(2020, 22680, 26460, 90720, 3780)]
    [InlineData(2025, 22680, 26460, 90720, 3780)]
    [InlineData(2026, 22680, 26460, 90720, 3780)]
    [InlineData(2027, 23040, 26880, 92160, 3840)]
    [InlineData(2028, 23040, 26880, 92160, 3840)]
    public void ForYear_SelectsTheAmountsInForce(int year, int entry, int deduction, int maximum, int minimum)
    {
        var thresholds = BvgThresholds.ForYear(year);

        Assert.Equal(entry, thresholds.EntryThreshold);
        Assert.Equal(deduction, thresholds.CoordinationDeduction);
        Assert.Equal(maximum, thresholds.MaximumSalary);
        Assert.Equal(minimum, thresholds.MinimumCoordinatedSalary);
    }

    /// <summary>The coordinated salary follows the threshold, the floor and the upper limit of the year.</summary>
    /// <param name="year">The payroll year.</param>
    /// <param name="annual">The annual salary.</param>
    /// <param name="expected">The coordinated salary.</param>
    [Theory]
    [InlineData(2026, 22679, 0)]
    [InlineData(2026, 22680, 3780)]
    [InlineData(2027, 22680, 0)]
    [InlineData(2027, 23039, 0)]
    [InlineData(2027, 23040, 3840)]
    [InlineData(2026, 60000, 33540)]
    [InlineData(2027, 60000, 33120)]
    [InlineData(2026, 200000, 64260)]
    [InlineData(2027, 200000, 65280)]
    public void CoordinatedSalary_UsesTheYear(int year, int annual, int expected) =>
        Assert.Equal(expected, SwissPayrollRules.BvgCoordinatedSalary(annual, year));

    /// <summary>A payslip of 2026 keeps the 2026 amounts, a payslip of 2027 takes the new ones.</summary>
    /// <param name="year">The payroll year.</param>
    /// <param name="expected">The insured salary of the payslip.</param>
    [Theory]
    [InlineData(2026, 33540)]
    [InlineData(2027, 33120)]
    public void Engine_UsesTheYearOfThePeriod(int year, int expected)
    {
        var result = SwissPayrollEngine.Calculate(new SwissPayrollContext
        {
            Employee = new PayrollEmployee { BaseAnnualSalary = 60_000m, HireDate = new DateTime(2018, 1, 1, 0, 0, 0, DateTimeKind.Unspecified) },
            Year = year,
            Month = 3,
            WageTypes = SwissWageTypeCatalog.Create().ToDictionary(t => t.Code, StringComparer.Ordinal),
        })!;

        Assert.Equal(expected, result.Payslip.BvgInsuredSalary);
    }

    /// <summary>The monthly run and the hiring simulation take the amounts of their year.</summary>
    /// <param name="year">The payroll year.</param>
    /// <param name="expected">The insured salary.</param>
    [Theory]
    [InlineData(2026, 33540)]
    [InlineData(2027, 33120)]
    public void RunAndSimulation_UseTheirYear(int year, int expected)
    {
        var person = new Employee { FullName = "Anna Verdi", BaseAnnualSalary = 60_000m, HireDate = new DateOnly(2018, 1, 1) };

        var run = PayrollMonthCalculator.Calculate(new PayrollMonthBasis(person, null, []), year, 3)!;
        var hiring = HiringSimulator.Simulate(new SimulateHiringQuery
        {
            Year = new Optional<int?>(year),
            AnnualGross = new Optional<decimal?>(60_000m),
        });

        Assert.Equal(expected, run.Payslip.BvgInsuredSalary);
        Assert.Equal(string.Create(System.Globalization.CultureInfo.InvariantCulture, $"{expected}.00"), hiring.BvgInsuredSalary);
    }

    /// <summary>The preview of an employee takes the amounts of the month asked for.</summary>
    [Fact]
    public void Preview_UsesTheTargetMonth()
    {
        var employee = new PayrollEmployee
        {
            BaseAnnualSalary = 60_000m,
            SalaryInstallmentsPerYear = 12,
            PensionFundEmployeeRatePercent = 10m,
        };
        var strategy = new SwissPayrollStrategy();

        var before = strategy.CalculatePayroll(employee, new DateTime(2026, 12, 1, 0, 0, 0, DateTimeKind.Unspecified));
        var after = strategy.CalculatePayroll(employee, new DateTime(2027, 1, 1, 0, 0, 0, DateTimeKind.Unspecified));

        Assert.Equal(279.50m, before.DeductionBreakdown["LPP/BVG"]);
        Assert.Equal(276.00m, after.DeductionBreakdown["LPP/BVG"]);
    }

    /// <summary>The seeded reference figures of 2026 stay those of 2026.</summary>
    [Fact]
    public void ReferenceData_Of2026_KeepsThe2026Amounts()
    {
        Assert.Equal(22_680m, PayrollReferenceData.Swiss2026["bvg_entry_threshold"]);
        Assert.Equal(26_460m, PayrollReferenceData.Swiss2026["bvg_coordination_deduction"]);
        Assert.Equal(90_720m, PayrollReferenceData.Swiss2026["bvg_maximum_salary"]);
        Assert.Equal(3_780m, PayrollReferenceData.Swiss2026["bvg_minimum_coordinated_salary"]);
    }
}
