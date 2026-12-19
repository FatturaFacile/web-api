// <copyright file="CrossBorderPayrollCalculator.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.Payroll.Swiss;
using FatturaFacile.Domain.PayrollManagement;

namespace FatturaFacile.Application.PayrollManagement;

/// <summary>
/// Gross to net of a worker resident in Italy with the Swiss withholding tax of the regime: 100 % for the old frontier workers,
/// the Swiss share (80 %) of the ordinary tax for the new ones. It keeps the theoretical 100 % tax next to the one really
/// withheld and converts to euro for the Italian fields.
/// </summary>
public static class CrossBorderPayrollCalculator
{
    /// <summary>Breaks a payslip down.</summary>
    /// <param name="payslip">The payslip.</param>
    /// <param name="lines">The lines of the payslip, with the deductions negative.</param>
    /// <param name="treatment">The regime of the worker and the Swiss share of the tax.</param>
    /// <param name="rate">The CHF/EUR rate, when there is one.</param>
    /// <returns>The breakdown.</returns>
    public static FrontierBreakdownDto FromPayslip(PayrollPayslip payslip, IReadOnlyList<PayrollPayslipLine> lines, FrontierTaxTreatment treatment, decimal? rate)
    {
        ArgumentNullException.ThrowIfNull(payslip);
        ArgumentNullException.ThrowIfNull(lines);
        ArgumentNullException.ThrowIfNull(treatment);
        var social = new Dictionary<string, decimal>(StringComparer.Ordinal)
        {
            ["avs"] = Absolute(lines, SwissWageTypeCodes.Ahv),
            ["alv"] = Absolute(lines, SwissWageTypeCodes.Alv),
            ["nbu"] = Absolute(lines, SwissWageTypeCodes.Nbu),
            ["ijm"] = Absolute(lines, SwissWageTypeCodes.Ktg),
            ["bvg"] = Absolute(lines, SwissWageTypeCodes.Bvg),
        };
        var withheld = Absolute(lines, SwissWageTypeCodes.WithholdingTax);
        var reduces = string.Equals(treatment.Regime, PayrollFrontierRegimes.New, StringComparison.Ordinal);
        var theoretical = reduces && treatment.ShareAlreadyApplied && treatment.SharePercent != 0m
            ? FrontierDecimals.Round(withheld * 100m / treatment.SharePercent)
            : withheld;
        var expected = reduces ? FrontierDecimals.Round(theoretical * treatment.SharePercent / 100m) : theoretical;
        var result = Result(payslip.GrossSalary, social, new TaxFigures(theoretical, withheld, expected), treatment, rate);
        return result with
        {
            PayslipId = payslip.Id,
            Period = string.Create(CultureInfo.InvariantCulture, $"{payslip.Year:0000}-{payslip.Month:00}"),
        };
    }

    private static decimal Absolute(IReadOnlyList<PayrollPayslipLine> lines, string code) =>
        FrontierDecimals.Absolute(lines.Where(line => string.Equals(line.WageTypeCode, code, StringComparison.Ordinal)).Sum(line => line.Amount));

    private static FrontierBreakdownDto Result(decimal grossValue, Dictionary<string, decimal> social, TaxFigures tax, FrontierTaxTreatment treatment, decimal? rate)
    {
        var gross = FrontierDecimals.Round(grossValue);
        var socialTotal = FrontierDecimals.Round(social.Values.Sum(value => FrontierDecimals.Round(value)));
        var net = FrontierDecimals.Round(gross - socialTotal - tax.Withheld);
        var breakdown = new FrontierBreakdownDto
        {
            Regime = treatment.Regime,
            SwissSharePercent = string.Equals(treatment.Regime, PayrollFrontierRegimes.New, StringComparison.Ordinal) ? FrontierDecimals.Trimmed(treatment.SharePercent) : "100",
            GrossChf = FrontierDecimals.Money(gross),
            Social = new FrontierSocialDto
            {
                Avs = FrontierDecimals.Money(social["avs"]),
                Alv = FrontierDecimals.Money(social["alv"]),
                Nbu = FrontierDecimals.Money(social["nbu"]),
                Ijm = FrontierDecimals.Money(social["ijm"]),
                Bvg = FrontierDecimals.Money(social["bvg"]),
                Total = FrontierDecimals.Money(socialTotal),
            },
            TheoreticalTax100Chf = FrontierDecimals.Money(tax.Theoretical),
            WithheldTaxChf = FrontierDecimals.Money(tax.Withheld),
            ExpectedWithheldTaxChf = FrontierDecimals.Money(tax.Expected),
            NetChf = FrontierDecimals.Money(net),
            Warnings = tax.Withheld == tax.Expected ? [] : ["share_not_applied"],
        };
        return rate is { } value
            ? breakdown with
            {
                ExchangeRate = FrontierDecimals.Rate(value),
                GrossEur = FrontierDecimals.Money(gross * value),
                SocialTotalEur = FrontierDecimals.Money(socialTotal * value),
                WithheldTaxEur = FrontierDecimals.Money(tax.Withheld * value),
                NetEur = FrontierDecimals.Money(net * value),
            }
            : breakdown;
    }

    private sealed record TaxFigures(decimal Theoretical, decimal Withheld, decimal Expected);
}
