// <copyright file="ItalianFiscalCalculatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.Sales.Fiscal;

namespace FatturaFacile.UnitTests.Domain.Sales;

/// <summary>
/// Tests of <see cref="ItalianFiscalCalculator"/>.
/// </summary>
public sealed class ItalianFiscalCalculatorTests
{
    private static readonly ItalianFiscalLine Taxed = new(1m, 1000m, 22m);

    [Fact]
    public void Lines_AreRoundedDiscountedAndSummarised()
    {
        var result = ItalianFiscalCalculator.Calculate(new ItalianFiscalInput([new(3m, 0.335m, 22m, 10m), new(1m, 50m, 22m), new(1m, 10m, 0m)]));

        Assert.Equal([0.91m, 50m, 10m], result.Lines.Select(l => l.Net));
        Assert.Equal([3], result.ZeroRateLinesWithoutNature);
        Assert.Equal((60.91m, 50.91m, 11.20m, 72.11m, 72.11m), (result.Net, result.TaxableVat, result.Vat, result.Gross, result.Due));
        Assert.Equal(["I", "I"], result.VatSummary.Select(r => r.Payability));
    }

    [Fact]
    public void FundAndWithholding_FollowTheirBases()
    {
        var input = new ItalianFiscalInput([Taxed, new(1m, 500m, 10m, WithholdingApplies: false)])
        {
            Fund = new ItalianFiscalFund("TC22", 4m, WithholdingApplies: true),
            Withholding = new ItalianFiscalWithholding("RT01", "A", 20m, 50m),
            VatPayability = "D",
        };

        var result = ItalianFiscalCalculator.Calculate(input);

        Assert.Equal((1500m, 60m, 22m), (result.FundBase, result.Fund, result.FundRate));
        Assert.Equal((530m, 106m, true), (result.WithholdingBase, result.Withholding, result.WithholdingIncludesFund));
        Assert.Equal((1060m, 233.20m, "D"), (result.VatSummary[0].Taxable, result.VatSummary[0].Tax, result.VatSummary[0].Payability));
    }

    [Theory]
    [InlineData(null, null, false, 22, null)]
    [InlineData(10, null, false, 10, null)]
    [InlineData(null, "N4", false, 0, "N4")]
    [InlineData(null, null, true, 0, "N6.9")]
    public void Fund_VatFollowsItsSettings(int? vatRate, string? nature, bool reverseCharge, int expectedRate, string? expectedNature)
    {
        var input = new ItalianFiscalInput([Taxed])
        {
            Fund = new ItalianFiscalFund("TC22", 4m, vatRate, nature),
            ReverseCharge = reverseCharge,
        };

        var result = ItalianFiscalCalculator.Calculate(input);

        Assert.Equal((expectedRate, expectedNature), (result.FundRate, result.FundNature));
    }

    [Fact]
    public void Fund_WithoutVatedLines_TakesTheFirstNature()
    {
        var exempt = new ItalianFiscalInput([new(1m, 100m, 0m, Nature: "N4")]) { Fund = new ItalianFiscalFund("TC22", 4m) };
        var none = new ItalianFiscalInput([new(1m, 100m, 22m, FundApplies: false)]) { Fund = new ItalianFiscalFund("TC22", 4m) };

        Assert.Equal("N4", ItalianFiscalCalculator.Calculate(exempt).FundNature);
        Assert.Equal((0m, null), (ItalianFiscalCalculator.Calculate(none).Fund, ItalianFiscalCalculator.Calculate(none).FundNature));
    }

    [Theory]
    [InlineData("77.47", false, true, "0", "77.47")]
    [InlineData("77.48", true, true, "2", "79.48")]
    [InlineData("100", true, false, "2", "100")]
    public void StampDuty_IsDueStrictlyAboveTheThreshold(string amount, bool applied, bool charged, string duty, string gross)
    {
        var input = new ItalianFiscalInput([new(1m, decimal.Parse(amount, System.Globalization.CultureInfo.InvariantCulture), 0m, Nature: "N4")])
        {
            StampDutyChargedToCustomer = charged,
        };

        var result = ItalianFiscalCalculator.Calculate(input);

        Assert.Equal(applied, result.StampDutyApplied);
        Assert.Equal(decimal.Parse(duty, System.Globalization.CultureInfo.InvariantCulture), result.StampDuty);
        Assert.Equal(decimal.Parse(gross, System.Globalization.CultureInfo.InvariantCulture), result.Gross);
    }

    [Fact]
    public void FlatRate_ForcesTheNatureAndAddsTheNotices()
    {
        var input = new ItalianFiscalInput([Taxed]) { Regime = "RF19", Fund = new ItalianFiscalFund("TC22", 4m) };

        var result = ItalianFiscalCalculator.Calculate(input);

        Assert.Equal(("N2.2", "N2.2", 0m, 2), (result.Lines[0].Nature, result.FundNature, result.Vat, result.LegalNotices.Count));
        Assert.Equal(1042m, result.Gross);
    }

    [Fact]
    public void SplitPayment_LeavesTheVatToTheTreasury()
    {
        var result = ItalianFiscalCalculator.Calculate(new ItalianFiscalInput([Taxed]) { SplitPayment = true });

        Assert.Equal((220m, 1220m, 1000m, "S"), (result.SplitPaymentVat, result.Gross, result.Due, result.VatSummary[0].Payability));
    }

    [Fact]
    public void Enasarco_IsCappedAndRaisedToTheMinimum()
    {
        var capped = ItalianFiscalCalculator.Calculate(new ItalianFiscalInput([Taxed]) { Enasarco = new ItalianFiscalEnasarco(8.50m, 28000m, YtdCommissions: 27500m) });
        var minimum = ItalianFiscalCalculator.Calculate(new ItalianFiscalInput([Taxed]) { Enasarco = new ItalianFiscalEnasarco(8.50m, 28000m, AnnualMinimumContribution: 439m, YtdContribution: 100m) });

        Assert.Equal((1000m, 500m, 42.50m, 1177.50m), (capped.EnasarcoCommissions, capped.EnasarcoTaxable, capped.Enasarco, capped.Due));
        Assert.Equal(339m, minimum.Enasarco);
        Assert.Equal(0m, ItalianFiscalCalculator.EnasarcoContributionAmount(0m, 8.5m, 439m, 0m));
    }

    [Theory]
    [InlineData("withholding")]
    [InlineData("split_payment")]
    [InlineData("reverse_charge")]
    public void FlatRate_RefusesIncompatibleOptions(string field)
    {
        var input = new ItalianFiscalInput([Taxed])
        {
            Regime = "RF19",
            Withholding = string.Equals(field, "withholding", StringComparison.Ordinal) ? new ItalianFiscalWithholding("RT01", "A", 20m) : null,
            SplitPayment = string.Equals(field, "split_payment", StringComparison.Ordinal),
            ReverseCharge = string.Equals(field, "reverse_charge", StringComparison.Ordinal),
        };

        var error = Assert.Throws<FieldRuleViolationException>(() => ItalianFiscalCalculator.Calculate(input));

        Assert.Equal((ItalianFiscalCalculator.FlatRateIncompatible, field), (error.Code, error.Field));
    }

    [Fact]
    public void ImpossibleCombinations_AreRefused()
    {
        var both = Refusal(new ItalianFiscalInput([Taxed]) { SplitPayment = true, ReverseCharge = true });
        var untaxed = Refusal(new ItalianFiscalInput([new(1m, 1m, 0m)]) { SplitPayment = true });
        var line = Refusal(new ItalianFiscalInput([new(1m, 1m, 0m, Nature: "N9")]));
        var fund = Refusal(new ItalianFiscalInput([Taxed]) { Fund = new ItalianFiscalFund("TC22", 4m, Nature: "N9") });
        var large = Refusal(new ItalianFiscalInput([new(1_000_000m, 1_000_000m, 22m)]));
        var overflow = Refusal(new ItalianFiscalInput([new(decimal.MaxValue, 2m, 22m)]));

        Assert.Equal(
            ["split_payment_incompatible", "split_payment_requires_vat", "invalid_natura", "invalid_natura", "amount_out_of_range", "amount_out_of_range"],
            new[] { both, untaxed, line, fund, large, overflow }.Select(e => e.Code));
        Assert.Equal(("items.0.natura", "fund.natura"), (line.Field, fund.Field));
        Assert.Throws<ArgumentNullException>(() => ItalianFiscalCalculator.Calculate(null!));
    }

    [Fact]
    public void FieldRuleViolation_HasTheStandardConstructors()
    {
        var inner = new InvalidOperationException();

        Assert.Equal("request", new FieldRuleViolationException().Field);
        Assert.Equal("m", new FieldRuleViolationException("m").Message);
        Assert.Same(inner, new FieldRuleViolationException("m", inner).InnerException);
    }

    private static FieldRuleViolationException Refusal(ItalianFiscalInput input) =>
        Assert.Throws<FieldRuleViolationException>(() => ItalianFiscalCalculator.Calculate(input));
}
