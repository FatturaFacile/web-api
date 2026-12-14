// <copyright file="ItalianVatAmountCalculatorTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Globalization;
using FatturaFacile.Application.ItalianVat;
using FatturaFacile.Application.ItalianVat.Registers;
using FatturaFacile.Domain.Exceptions;
using FatturaFacile.Domain.ItalianVat;

namespace FatturaFacile.UnitTests.Application.ItalianVat;

public sealed class ItalianVatAmountCalculatorTests
{
    [Fact]
    public void Sales_ComputesTheVatAndIgnoresTheDeduction()
    {
        var amounts = ItalianVatAmountCalculator.Compute("sales", "ordinary", Input() with { DeductionPercentage = 40m, NonDeductibleReason = "other" }, null);

        Assert.Equal(new ItalianVatAmounts(100m, 22m, 22m, null, 122m, 100m, 0m, 0m, null), amounts);
    }

    [Fact]
    public void CreditNote_IsNegative()
    {
        var amounts = ItalianVatAmountCalculator.Compute("purchases", "credit_note", Input(), null);

        Assert.Equal(new ItalianVatAmounts(-100m, 22m, -22m, null, -122m, 100m, -22m, 0m, null), amounts);
    }

    [Fact]
    public void Purchases_SplitTheVatByTheChosenPercentage()
    {
        var amounts = ItalianVatAmountCalculator.Compute("purchases", "ordinary", Input() with { DeductionPercentage = 40m, ApplyProRata = true }, 80);

        Assert.Equal((40m, 8.8m, 13.2m, "other"), (amounts.DeductionPercentage, amounts.DeductibleVat, amounts.NonDeductibleVat, amounts.NonDeductibleReason));
    }

    [Theory]
    [InlineData(80, 80, "17.6")]
    [InlineData(100, 100, "22")]
    [InlineData(null, 100, "22")]
    public void Purchases_ApplyTheProRata(int? percentage, int expected, string deductible)
    {
        var amounts = ItalianVatAmountCalculator.Compute("purchases", "ordinary", Input() with { ApplyProRata = true }, percentage);

        Assert.Equal((expected, decimal.Parse(deductible, CultureInfo.InvariantCulture), "pro_rata"), ((int)amounts.DeductionPercentage, amounts.DeductibleVat, amounts.NonDeductibleReason));
    }

    [Fact]
    public void Purchases_FullyDeductible_DropTheReason()
    {
        var amounts = ItalianVatAmountCalculator.Compute("purchases", "ordinary", Input() with { NonDeductibleReason = "art_19_bis_1" }, null);

        Assert.Null(amounts.NonDeductibleReason);
    }

    [Fact]
    public void Purchases_RefuseAPercentageOutOfRange()
    {
        var refusal = Assert.Throws<BusinessRuleViolationException>(() =>
            ItalianVatAmountCalculator.Compute("purchases", "ordinary", Input() with { DeductionPercentage = 101m }, null));

        Assert.Equal(ItalianVatRefusals.DeductionPercentageInvalid, refusal.Code);
    }

    [Fact]
    public void Vat_IsToleratedWithinFiveCents()
    {
        var accepted = ItalianVatAmountCalculator.Compute("sales", "ordinary", Input() with { VatAmount = 22.05m }, null);
        var refusal = Assert.Throws<BusinessRuleViolationException>(() =>
            ItalianVatAmountCalculator.Compute("sales", "ordinary", Input() with { VatAmount = 22.06m }, null));

        Assert.Equal(22.05m, accepted.VatAmount);
        Assert.Equal(ItalianVatRefusals.VatAmountMismatch, refusal.Code);
        Assert.Equal("The VAT amount 22.06 does not match the taxable amount and rate (22.00 expected).", refusal.Message);
    }

    [Fact]
    public void ZeroVat_NeedsAKnownNature()
    {
        var missing = Assert.Throws<BusinessRuleViolationException>(() => ItalianVatAmountCalculator.Compute("sales", "ordinary", Input(rate: null), null));
        var unknown = Assert.Throws<BusinessRuleViolationException>(() => ItalianVatAmountCalculator.Compute("sales", "ordinary", Input(rate: 0m) with { VatNature = "N9" }, null));
        var exempt = ItalianVatAmountCalculator.Compute("sales", "ordinary", Input(rate: 0m) with { VatNature = "N4" }, null);
        var charged = ItalianVatAmountCalculator.Compute("sales", "ordinary", Input(taxable: 0m) with { VatNature = "N4" }, null);

        Assert.Equal((ItalianVatRefusals.VatNatureRequired, ItalianVatRefusals.VatNatureInvalid), (missing.Code, unknown.Code));
        Assert.Equal(("N4", 100m), (exempt.VatNature, exempt.GrossAmount));
        Assert.Null(charged.VatNature);
    }

    [Fact]
    public void AnUnknownKind_IsRefused()
    {
        var refusal = Assert.Throws<BusinessRuleViolationException>(() => ItalianVatAmountCalculator.Compute("sales", "x", Input(), null));

        Assert.Equal(ItalianVatRefusals.DocumentKindInvalid, refusal.Code);
    }

    [Fact]
    public void Money_RoundsHalfAwayFromZero() =>
        Assert.Equal((0.13m, -0.13m, "1.00"), (ItalianVatMoney.Round2(0.125m), ItalianVatMoney.Round2(-0.125m), ItalianVatMoney.Text(1m)));

    private static ItalianVatRegisterInput Input(decimal taxable = 100m, decimal? rate = 22m) =>
        new(new DateOnly(2026, 2, 1), taxable, new ItalianVatDocumentDetails("ordinary")) { VatRate = rate };
}
