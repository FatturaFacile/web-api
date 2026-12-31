// <copyright file="ToolEmployerCostCalculationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.PayrollManagement;
using FatturaFacile.Application.Tools.EmployerCost;
using FatturaFacile.Application.Tools.Payroll;

namespace FatturaFacile.UnitTests.Application;

/// <summary>Employer cost estimates.</summary>
public sealed class ToolEmployerCostCalculationTests
{
    /// <summary>The contributions add up to the total cost; the employee net comes with it.</summary>
    [Fact]
    public void Contributions_AddUp()
    {
        var result = EmployerCostCalculation.Calculate(Input(), FrontierRules.Default);

        Assert.Equal(
            [
                new ToolPayrollLineDto("ahv", 5.3m, 344.50m, 4478.50m),
                new ToolPayrollLineDto("alv", 1.1m, 71.50m, 929.50m),
                new ToolPayrollLineDto("bvg", 5m, 241.85m, 2902m),
                new ToolPayrollLineDto("bu", 0m, 0m, 0m),
                new ToolPayrollLineDto("fak", 1.6m, 104m, 1352m),
                new ToolPayrollLineDto("other", 0.395m, 25.70m, 333.80m),
                new ToolPayrollLineDto("admin", 1.5m, 10.35m, 134.35m),
            ],
            result.Lines);
        Assert.Equal(new ToolPayrollAmountDto(797.90m, 10130.15m), result.Contributions);
        Assert.Equal(new ToolPayrollAmountDto(7297.90m, 94630.15m), result.Total);
        Assert.Equal(7885.85m, result.AverageMonth);
        Assert.Equal(11.99m, result.SurchargePercent);
        Assert.Equal(new ToolPayrollAmountDto(5764.15m, 75176m), result.EmployeeNet);
        Assert.Equal([ToolPayrollWarnings.BuRateMissing], result.Warnings);
    }

    /// <summary>Optional insurances appear when entered; missing rates and a low pension amount are told.</summary>
    [Fact]
    public void Warnings_TellWhatIsMissing()
    {
        var result = EmployerCostCalculation.Calculate(
            new EmployerCostInput
            {
                Year = 2027,
                Amount = 84500m,
                Period = "year",
                SalariesPerYear = 12,
                BirthYear = 1992,
                Canton = "VS",
                BvgMonthly = 10m,
                KtgRatePercent = 0.5m,
            },
            FrontierRules.Default);

        Assert.Equal(422.50m, result.Lines.Single(l => string.Equals(l.Code, "ktg", StringComparison.Ordinal)).Year);
        Assert.DoesNotContain(result.Lines, l => string.Equals(l.Code, "other", StringComparison.Ordinal));
        Assert.Equal(
            [
                ToolPayrollWarnings.FederalRatesUnconfirmed,
                ToolPayrollWarnings.BuRateMissing,
                ToolPayrollWarnings.FakRateMissing,
                ToolPayrollWarnings.NbuRateMissing,
                ToolPayrollWarnings.BvgBelowLegal,
            ],
            result.Warnings);
    }

    /// <summary>Wrong values are refused.</summary>
    [Fact]
    public void Validator_RefusesWrongValues()
    {
        var wrong = new EmployerCostInput
        {
            Year = 2026,
            Amount = -1m,
            Period = "month",
            SalariesPerYear = 13,
            BirthYear = 1990,
            Canton = "xx",
            BuRatePercent = 30m,
            KtgRatePercent = 30m,
            FakRatePercent = 30m,
            OtherFundsRatePercent = 30m,
            AdministrationRatePercent = 6m,
            NbuRatePercent = 11m,
            BvgMonthly = -5m,
        };

        var errors = new CalculateEmployerCostQueryValidator().Validate(new CalculateEmployerCostQuery(wrong)).Errors;

        Assert.Equal(9, errors.Select(e => e.PropertyName).Distinct().Count());
        Assert.True(new ExportEmployerCostQueryValidator().Validate(new ExportEmployerCostQuery(Input())).IsValid);
    }

    /// <summary>Only the listed years have rates.</summary>
    [Fact]
    public void Rates_ExistPerYear()
    {
        Assert.Equal([2026, 2027], ToolPayrollRates.Years);
        Assert.Throws<ArgumentOutOfRangeException>(() => ToolPayrollRates.ForYear(2025));
    }

    internal static EmployerCostInput Input() => new()
    {
        Year = 2026,
        Amount = 6500m,
        Period = "month",
        SalariesPerYear = 13,
        BirthYear = 1991,
        Canton = "TI",
        FakRatePercent = 1.6m,
        OtherFundsRatePercent = 0.395m,
        AdministrationRatePercent = 1.5m,
        NbuRatePercent = 1.2m,
    };
}
