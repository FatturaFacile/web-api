// <copyright file="ToolNetSalaryCalculationTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.PayrollManagement;
using FatturaFacile.Application.Tools.NetSalary;
using FatturaFacile.Application.Tools.Payroll;
using FatturaFacile.Domain.PayrollManagement;

namespace FatturaFacile.UnitTests.Application;

/// <summary>Net salary estimates.</summary>
public sealed class ToolNetSalaryCalculationTests
{
    /// <summary>A resident pays the social contributions of the statutory rates and no withholding tax.</summary>
    [Fact]
    public void Resident_PaysTheContributions()
    {
        var result = Calculate(new ToolNetSalaryCase().ToInput());

        Assert.Equal(new ToolPayrollAmountDto(6500m, 84500m), result.Gross);
        Assert.Equal(
            [
                new ToolPayrollLineDto("ahv", 5.3m, 344.50m, 4478.50m),
                new ToolPayrollLineDto("alv", 1.1m, 71.50m, 929.50m),
                new ToolPayrollLineDto("nbu", 1.2m, 78m, 1014m),
                new ToolPayrollLineDto("bvg", 5m, 241.85m, 2902m),
            ],
            result.Lines);
        Assert.Equal(new ToolPayrollAmountDto(735.85m, 9324m), result.Deductions);
        Assert.Equal(new ToolPayrollAmountDto(5764.15m, 75176m), result.Net);
        Assert.Equal(58040m, result.BvgCoordinatedSalary);
        Assert.Null(result.Source);
        Assert.Null(result.Italy);
        Assert.Empty(result.Warnings);
    }

    /// <summary>An annual amount is split over the salaries; Valais adds the family fund contribution of the employee.</summary>
    /// <param name="year">The year.</param>
    /// <param name="fund">The expected contribution of the year.</param>
    /// <param name="coordinated">The expected coordinated salary.</param>
    [Theory]
    [InlineData(2026, "109.85", 58040)]
    [InlineData(2027, "84.50", 57620)]
    public void Valais_AddsTheFamilyFund(int year, string fund, decimal coordinated)
    {
        var result = Calculate(new ToolNetSalaryCase { Year = year, Amount = 84500m, Period = "year", Canton = "VS" }.ToInput());

        var line = Line(result, "family_fund");
        Assert.Equal(decimal.Parse(fund, System.Globalization.CultureInfo.InvariantCulture), line.Year);
        Assert.Equal(coordinated, result.BvgCoordinatedSalary);
        Assert.Equal(year == 2027, result.Warnings.Contains(ToolPayrollWarnings.FederalRatesUnconfirmed));
    }

    /// <summary>Young people pay no AHV; a high salary is capped for ALV; an own pension amount replaces the minimum.</summary>
    [Fact]
    public void AgeCeilingAndOwnPension_AreApplied()
    {
        var young = Calculate(new ToolNetSalaryCase { BirthYear = 2009, Amount = 1000m, Nbu = null }.ToInput());
        var high = Calculate(new ToolNetSalaryCase { Amount = 20000m, Bvg = 100m }.ToInput());

        Assert.Equal(0m, Line(young, "ahv").Year);
        Assert.Contains(ToolPayrollWarnings.NbuRateMissing, young.Warnings);
        Assert.Equal(1630.20m, Line(high, "alv").Year);
        Assert.Equal(new ToolPayrollLineDto("bvg", null, 100m, 1200m), Line(high, "bvg"));
        Assert.Contains(ToolPayrollWarnings.BvgBelowLegal, high.Warnings);
    }

    /// <summary>An annual model canton reads the rate at a twelfth of the year, also in the month of the thirteenth salary.</summary>
    /// <param name="canton">The canton.</param>
    /// <param name="month">The expected tax of a month.</param>
    /// <param name="year">The expected tax of the year.</param>
    [Theory]
    [InlineData("TI", 650, 8450)]
    [InlineData("ZH", 325, 4875)]
    public void SourceTax_FollowsTheModelOfTheCanton(string canton, decimal month, decimal year)
    {
        var rows = new[] { Row(canton, "A0N", 0m, 5m), Row(canton, "A0N", 7000m, 10m) };

        var result = Calculate(new ToolNetSalaryCase { Situation = "source", Canton = canton }.ToInput(), rows);

        var line = Line(result, "source");
        Assert.Equal((month, year), (line.Month, line.Year));
        Assert.Equal("A0N", result.Source!.TariffCode);
        Assert.False(result.Source.MinimumTaxApplied);
    }

    /// <summary>The minimum tax of the tariff applies when the rate gives less.</summary>
    [Fact]
    public void SourceTax_KeepsTheMinimum()
    {
        var result = Calculate(new ToolNetSalaryCase { Situation = "source", Canton = "ZH" }.ToInput(), [Row("ZH", "A0N", 0m, 0.5m, minimum: 100m)]);

        Assert.True(result.Source!.MinimumTaxApplied);
        Assert.Equal(1200m, Line(result, "source").Year);
    }

    /// <summary>With several employments the rate is read at the income of the total workload.</summary>
    [Fact]
    public void SourceTax_UsesTheTotalWorkload()
    {
        var rows = new[] { Row("ZH", "A0N", 0m, 5m), Row("ZH", "A0N", 7000m, 10m) };
        var input = new ToolNetSalaryCase { Situation = "source", Canton = "ZH", Here = 50m, Total = 100m }.ToInput();

        var result = Calculate(input, rows);

        Assert.Equal(13000m, result.Source!.DeterminingIncome);
        Assert.Equal(650m, Line(result, "source").Month);
    }

    /// <summary>A canton that publishes only one church variant still gives a rate (Jura without the church box).</summary>
    [Fact]
    public void Tariff_FallsBackToTheOtherChurchSetting()
    {
        var result = Calculate(new ToolNetSalaryCase { Situation = "source", Canton = "JU" }.ToInput(), [Row("JU", "A0Y", 0m, 8m)]);

        Assert.Equal("A0Y", result.Source!.TariffCode);
        Assert.Contains(ToolPayrollWarnings.TariffChurchFallback, result.Warnings);
        Assert.DoesNotContain(ToolPayrollWarnings.SourceRateMissing, result.Warnings);
    }

    /// <summary>The situation selects the tariff letter; more children than published use the highest number.</summary>
    /// <param name="situation">The situation.</param>
    /// <param name="married">Married.</param>
    /// <param name="spouse">Spouse with income.</param>
    /// <param name="children">The children.</param>
    /// <param name="code">The expected code.</param>
    [Theory]
    [InlineData("source", false, false, 0, "A0N")]
    [InlineData("source", false, false, 2, "H2N")]
    [InlineData("source", true, false, 1, "B1N")]
    [InlineData("source", true, true, 0, "C0N")]
    [InlineData("cross_old", false, false, 0, "A0N")]
    [InlineData("cross_new", false, false, 0, "R0N")]
    [InlineData("cross_new", true, false, 2, "S2N")]
    [InlineData("cross_new", true, true, 0, "T0N")]
    [InlineData("cross_new", false, false, 3, "U3N")]
    public void Tariff_LetterFollowsTheSituation(string situation, bool married, bool spouse, int children, string code)
    {
        var input = new ToolNetSalaryCase { Situation = situation, Married = married, Spouse = spouse, Children = children }.ToInput();

        Assert.Equal(code, NetSalaryTariffCodes.Candidates(input, FrontierRules.Default)[0]);
    }

    /// <summary>Missing children fall back downwards; a single parent never falls back to the tariff without children.</summary>
    [Fact]
    public void Tariff_CapsTheChildren()
    {
        var married = Calculate(new ToolNetSalaryCase { Situation = "source", Married = true, Children = 5 }.ToInput(), [Row("TI", "B2N", 0m, 2m)]);
        var parent = NetSalaryTariffCodes.Candidates(new ToolNetSalaryCase { Situation = "source", Children = 2 }.ToInput(), FrontierRules.Default);

        Assert.Equal("B2N", married.Source!.TariffCode);
        Assert.Contains(ToolPayrollWarnings.TariffChildrenCapped, married.Warnings);
        Assert.Equal(["H2N", "H2Y", "H1N", "H1Y"], parent);
    }

    /// <summary>Without a tariff the net is before tax and the reason is told.</summary>
    /// <param name="imported">Whether a tariff of the canton exists.</param>
    /// <param name="warning">The expected warning.</param>
    [Theory]
    [InlineData(false, ToolPayrollWarnings.TariffNotImported)]
    [InlineData(true, ToolPayrollWarnings.TariffCodeMissing)]
    public void Tariff_MissingIsReported(bool imported, string warning)
    {
        var result = NetSalaryCalculation.Calculate(new ToolNetSalaryCase { Situation = "source" }.ToInput(), FrontierRules.Default, new NetSalaryTariff([], imported));

        Assert.Contains(warning, result.Warnings);
        Assert.Contains(ToolPayrollWarnings.SourceRateMissing, result.Warnings);
        Assert.Null(result.Source!.RatePercent);
        Assert.Equal(0m, Line(result, "source").Year);
    }

    /// <summary>A new cross-border worker pays Italian tax with the Swiss tax as a credit.</summary>
    [Fact]
    public void NewCrossBorder_GetsTheItalianEstimate()
    {
        var result = Calculate(new ToolNetSalaryCase { Situation = "cross_new", Manual = 10m, Fx = 1m, Surcharge = 2m }.ToInput());

        Assert.True(result.Source!.Manual);
        Assert.Equal(new ToolPayrollAmountDto(5114.15m, 66726m), result.NetEur);
        var italy = result.Italy!;
        Assert.Equal(65176m, italy.TaxableIncome);
        Assert.Equal(20225.68m, italy.GrossIrpef);
        Assert.Equal(0m, italy.Deductions);
        Assert.Equal(8450m, italy.SwissTaxCredit);
        Assert.Equal(11775.68m, italy.ResidualIrpef);
        Assert.Equal(1303.52m, italy.Surcharges);
        Assert.Equal(13079.20m, italy.Due);
        Assert.Equal(53646.80m, italy.NetYear);
        Assert.Equal(4126.68m, italy.NetPerInstalment);
        Assert.DoesNotContain(ToolPayrollWarnings.ItalianRulesUnconfirmed, result.Warnings);
    }

    /// <summary>Missing exchange rate and surcharge are told; later years carry the Italian figures over.</summary>
    [Fact]
    public void CrossBorder_WarnsAboutMissingFigures()
    {
        var noRate = Calculate(new ToolNetSalaryCase { Situation = "cross_new", Manual = 10m }.ToInput());
        var later = Calculate(new ToolNetSalaryCase { Year = 2027, Situation = "cross_new", Manual = 10m, Fx = 1m }.ToInput());
        var old = Calculate(new ToolNetSalaryCase { Situation = "cross_old", Manual = 10m, Fx = 1.05m }.ToInput());

        Assert.Null(noRate.NetEur);
        Assert.Contains(ToolPayrollWarnings.ExchangeRateMissing, noRate.Warnings);
        Assert.Contains(ToolPayrollWarnings.SurchargeMissing, later.Warnings);
        Assert.Contains(ToolPayrollWarnings.ItalianRulesUnconfirmed, later.Warnings);
        Assert.NotNull(old.NetEur);
        Assert.Null(old.Italy);
    }

    /// <summary>Wrong values are refused, never replaced.</summary>
    [Fact]
    public void Validator_RefusesWrongValues()
    {
        var validator = new CalculateNetSalaryQueryValidator();
        var wrong = new NetSalaryInput
        {
            Year = 2025,
            Amount = 0m,
            Period = "week",
            SalariesPerYear = 14,
            BirthYear = 1900,
            Situation = "other",
            Canton = "XX",
            Children = 10,
            NbuRatePercent = -1m,
            BvgMonthly = -1m,
            ManualSourceRatePercent = 60m,
            ItalianSurchargePercent = 9m,
            WorkloadHerePercent = 0m,
            WorkloadTotalPercent = 400m,
            EurPerChf = 3m,
        };

        var errors = validator.Validate(new CalculateNetSalaryQuery(wrong)).Errors.Select(e => e.PropertyName).ToHashSet();
        var zurich = new ExportNetSalaryQueryValidator().Validate(new ExportNetSalaryQuery(new ToolNetSalaryCase { Situation = "cross_old", Canton = "ZH" }.ToInput()));

        Assert.Superset(
            new HashSet<string>
            {
                "year", "amount", "period", "salaries_per_year", "birth_year", "situation", "canton", "children",
                "nbu_rate_percent", "bvg_monthly", "manual_source_rate_percent", "italian_surcharge_percent",
                "workload_here_percent", "workload_total_percent", "eur_per_chf",
            },
            errors);
        Assert.False(zurich.IsValid);
        Assert.True(validator.Validate(new CalculateNetSalaryQuery(new ToolNetSalaryCase().ToInput())).IsValid);
    }

    private static NetSalaryDto Calculate(NetSalaryInput input, IReadOnlyList<PayrollWithholdingTaxTariffRecord>? rows = null) =>
        NetSalaryCalculation.Calculate(input, FrontierRules.Default, new NetSalaryTariff(rows ?? [], rows is not null));

    private static ToolPayrollLineDto Line(NetSalaryDto result, string code) =>
        result.Lines.Single(l => string.Equals(l.Code, code, StringComparison.Ordinal));

    private static PayrollWithholdingTaxTariffRecord Row(string canton, string code, decimal from, decimal rate, decimal minimum = 0m) => new()
    {
        Canton = canton,
        TariffCode = code,
        ValidFrom = new DateOnly(2026, 1, 1),
        IncomeFrom = from,
        IncomeStep = 100m,
        MinimumTax = minimum,
        RatePercent = rate,
    };
}
