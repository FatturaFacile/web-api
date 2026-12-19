// <copyright file="CrossBorderPayrollCalculatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Payroll.Swiss;
using FatturaFacile.Application.PayrollManagement;
using FatturaFacile.Domain.PayrollManagement;

namespace FatturaFacile.UnitTests.Application;

/// <summary>The cross-border breakdown of a payslip.</summary>
public sealed class CrossBorderPayrollCalculatorTests
{
    /// <summary>An old regime worker pays the whole withholding tax; the breakdown converts to euro with the rate.</summary>
    [Fact]
    public void OldRegime_KeepsTheWholeTax_AndConvertsToEuro()
    {
        var payslip = Payslip(5000m);
        var lines = new[]
        {
            Line(SwissWageTypeCodes.Ahv, -265m),
            Line(SwissWageTypeCodes.Alv, -55m),
            Line(SwissWageTypeCodes.Nbu, -40m),
            Line(SwissWageTypeCodes.Ktg, -20m),
            Line(SwissWageTypeCodes.Bvg, -300m),
            Line(SwissWageTypeCodes.WithholdingTax, -450m),
        };

        var result = CrossBorderPayrollCalculator.FromPayslip(payslip, lines, new FrontierTaxTreatment(PayrollFrontierRegimes.Old, 80m, false), 0.95m);

        Assert.Equal(payslip.Id, result.PayslipId);
        Assert.Equal("2026-01", result.Period);
        Assert.Equal("100", result.SwissSharePercent);
        Assert.Equal("5000.00", result.GrossChf);
        Assert.Equal(("265.00", "55.00", "40.00", "20.00", "300.00", "680.00"), (result.Social.Avs, result.Social.Alv, result.Social.Nbu, result.Social.Ijm, result.Social.Bvg, result.Social.Total));
        Assert.Equal("450.00", result.TheoreticalTax100Chf);
        Assert.Equal("450.00", result.WithheldTaxChf);
        Assert.Equal("450.00", result.ExpectedWithheldTaxChf);
        Assert.Equal("3870.00", result.NetChf);
        Assert.Equal("0.950000", result.ExchangeRate);
        Assert.Equal("4750.00", result.GrossEur);
        Assert.Equal("646.00", result.SocialTotalEur);
        Assert.Equal("427.50", result.WithheldTaxEur);
        Assert.Equal("3676.50", result.NetEur);
        Assert.Empty(result.Warnings);
    }

    /// <summary>Without a rate the euro figures stay empty.</summary>
    [Fact]
    public void WithoutARate_TheEuroFiguresAreEmpty()
    {
        var result = CrossBorderPayrollCalculator.FromPayslip(Payslip(1000m), [], new FrontierTaxTreatment(PayrollFrontierRegimes.Old, 80m, false), null);

        Assert.Null(result.ExchangeRate);
        Assert.Null(result.GrossEur);
        Assert.Null(result.SocialTotalEur);
        Assert.Null(result.WithheldTaxEur);
        Assert.Null(result.NetEur);
        Assert.Equal("1000.00", result.NetChf);
    }

    /// <summary>When the Swiss share was already applied to the basis, the theoretical tax is the withheld tax over the share.</summary>
    [Fact]
    public void NewRegime_WithTheShareApplied_RebuildsTheTheoreticalTax()
    {
        var lines = new[] { Line(SwissWageTypeCodes.Ahv, -424m), Line(SwissWageTypeCodes.WithholdingTax, -480m) };

        var result = CrossBorderPayrollCalculator.FromPayslip(Payslip(8000m), lines, new FrontierTaxTreatment(PayrollFrontierRegimes.New, 80m, true), null);

        Assert.Equal("80", result.SwissSharePercent);
        Assert.Equal("600.00", result.TheoreticalTax100Chf);
        Assert.Equal("480.00", result.WithheldTaxChf);
        Assert.Equal("480.00", result.ExpectedWithheldTaxChf);
        Assert.Equal("7096.00", result.NetChf);
        Assert.Empty(result.Warnings);
    }

    /// <summary>When the engine withheld the whole tariff of a new regime worker, the difference to the share is reported, not corrected.</summary>
    [Fact]
    public void NewRegime_WithoutTheShare_ReportsTheDifference()
    {
        var lines = new[] { Line(SwissWageTypeCodes.WithholdingTax, -480m) };

        var result = CrossBorderPayrollCalculator.FromPayslip(Payslip(8000m), lines, new FrontierTaxTreatment(PayrollFrontierRegimes.New, 80m, false), null);

        Assert.Equal("480.00", result.TheoreticalTax100Chf);
        Assert.Equal("480.00", result.WithheldTaxChf);
        Assert.Equal("384.00", result.ExpectedWithheldTaxChf);
        Assert.Equal(["share_not_applied"], result.Warnings);
    }

    /// <summary>A share of zero is never divided by.</summary>
    [Fact]
    public void NewRegime_WithAZeroShare_DoesNotDivide()
    {
        var lines = new[] { Line(SwissWageTypeCodes.WithholdingTax, -480m) };

        var result = CrossBorderPayrollCalculator.FromPayslip(Payslip(8000m), lines, new FrontierTaxTreatment(PayrollFrontierRegimes.New, 0m, true), null);

        Assert.Equal("480.00", result.TheoreticalTax100Chf);
    }

    /// <summary>The calculator rejects missing arguments.</summary>
    [Fact]
    public void FromPayslip_RejectsMissingArguments()
    {
        var treatment = new FrontierTaxTreatment(PayrollFrontierRegimes.Old, 80m, false);

        Assert.Throws<ArgumentNullException>(() => CrossBorderPayrollCalculator.FromPayslip(null!, [], treatment, null));
        Assert.Throws<ArgumentNullException>(() => CrossBorderPayrollCalculator.FromPayslip(Payslip(1m), null!, treatment, null));
        Assert.Throws<ArgumentNullException>(() => CrossBorderPayrollCalculator.FromPayslip(Payslip(1m), [], null!, null));
    }

    private static PayrollPayslip Payslip(decimal gross) => new() { Year = 2026, Month = 1, GrossSalary = gross };

    private static PayrollPayslipLine Line(string code, decimal amount) => new() { WageTypeCode = code, Amount = amount };
}
