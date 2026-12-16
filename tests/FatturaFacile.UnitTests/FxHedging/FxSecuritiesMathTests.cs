// <copyright file="FxSecuritiesMathTests.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.FxHedging.Securities;
using FatturaFacile.Domain.FxHedging;

namespace FatturaFacile.UnitTests.FxHedging;

/// <summary>The valuation maths of the securities portfolio and the ISIN check.</summary>
public sealed class FxSecuritiesMathTests
{
    [Theory]
    [InlineData("CH0038863350", true)]
    [InlineData("US0378331005", true)]
    [InlineData(" us0378331005 ", true)]
    [InlineData("DE0001102580", true)]
    [InlineData("US0378331006", false)]
    [InlineData("US037833100", false)]
    [InlineData("1S0378331005", false)]
    [InlineData("US037833100A", false)]
    [InlineData("US03783-1005", false)]
    [InlineData("", false)]
    [InlineData(null, false)]
    public void Isin_IsValid_OnlyWhenTheFormatAndTheCheckDigitAreRight(string? isin, bool expected) =>
        Assert.Equal(expected, FxIsin.IsValid(isin));

    [Fact]
    public void Isin_Normalise_TrimsAndCapitalises()
    {
        Assert.Equal("US0378331005", FxIsin.Normalise(" us0378331005 "));
        Assert.Equal(string.Empty, FxIsin.Normalise(null));
    }

    [Theory]
    [InlineData("time_deposit", true)]
    [InlineData("government_bond", true)]
    [InlineData("corporate_bond", true)]
    [InlineData("money_market_fund", false)]
    [InlineData("equity", false)]
    public void QuotedInPercent_IsTrue_ForDepositsAndBonds(string assetClass, bool expected) =>
        Assert.Equal(expected, FxSecuritiesMath.IsQuotedInPercent(assetClass));

    [Fact]
    public void Amount_DividesPercentQuotedClassesByOneHundred()
    {
        Assert.Equal(995m, FxSecuritiesMath.Amount(FxAssetClasses.GovernmentBond, 1000m, 99.5m));
        Assert.Equal(31m, FxSecuritiesMath.Amount(FxAssetClasses.Equity, 3m, 10.333333m));
        Assert.Equal(20m, FxSecuritiesMath.UnrealizedPnl(FxAssetClasses.CorporateBond, 1000m, 99m, 101m));
        Assert.Equal(-5m, FxSecuritiesMath.UnrealizedPnl(FxAssetClasses.Equity, 10m, 5m, 4.5m));
        Assert.Equal(1.2346m, FxSecuritiesMath.Quantity(1.23456m));
        Assert.Equal(1.234568m, FxSecuritiesMath.Price(1.2345678m));
    }

    [Fact]
    public void AccruedInterest_OfADeposit_IsSimpleActualOver365_UntilTheMaturity()
    {
        var purchase = new DateOnly(2030, 1, 1);
        Assert.Equal(50m, FxSecuritiesMath.AccruedInterest(FxAssetClasses.TimeDeposit, 36_500m, 5m, FxCouponFrequencies.AtMaturity, purchase, new DateOnly(2031, 1, 1), new DateOnly(2030, 1, 11)));
        Assert.Equal(25m, FxSecuritiesMath.AccruedInterest(FxAssetClasses.TimeDeposit, 36_500m, 5m, FxCouponFrequencies.AtMaturity, purchase, new DateOnly(2030, 1, 6), new DateOnly(2030, 3, 1)));
        Assert.Equal(0m, FxSecuritiesMath.AccruedInterest(FxAssetClasses.TimeDeposit, 36_500m, 5m, FxCouponFrequencies.None, purchase, null, purchase));
        Assert.Equal(0m, FxSecuritiesMath.AccruedInterest(FxAssetClasses.TimeDeposit, 36_500m, 5m, FxCouponFrequencies.None, null, null, purchase));
    }

    [Fact]
    public void AccruedInterest_OfABond_WalksTheCouponScheduleBackFromTheMaturity()
    {
        var maturity = new DateOnly(2032, 1, 1);
        Assert.Equal(2_991.78m, FxSecuritiesMath.AccruedInterest(FxAssetClasses.GovernmentBond, 100_000m, 4m, FxCouponFrequencies.Annual, new DateOnly(2030, 1, 1), maturity, new DateOnly(2030, 7, 2)));
        Assert.Equal(0m, FxSecuritiesMath.AccruedInterest(FxAssetClasses.GovernmentBond, 100_000m, 4m, FxCouponFrequencies.Annual, new DateOnly(2030, 1, 1), maturity, maturity));
        Assert.Equal(0m, FxSecuritiesMath.AccruedInterest(FxAssetClasses.GovernmentBond, 100_000m, 4m, FxCouponFrequencies.Annual, new DateOnly(2030, 1, 1), maturity, new DateOnly(2030, 1, 1)));
    }

    [Fact]
    public void AccruedInterest_OfABondWithoutMaturity_WalksTheScheduleForwardFromThePurchase()
    {
        var purchase = new DateOnly(2030, 1, 1);
        Assert.Equal(994.48m, FxSecuritiesMath.AccruedInterest(FxAssetClasses.CorporateBond, 100_000m, 4m, FxCouponFrequencies.Semiannual, purchase, null, new DateOnly(2030, 4, 1)));
        Assert.Equal(336.96m, FxSecuritiesMath.AccruedInterest(FxAssetClasses.CorporateBond, 100_000m, 4m, FxCouponFrequencies.Semiannual, purchase, null, new DateOnly(2030, 8, 1)));
        Assert.Equal(0m, FxSecuritiesMath.AccruedInterest(FxAssetClasses.CorporateBond, 100_000m, 4m, FxCouponFrequencies.Semiannual, purchase, null, new DateOnly(2029, 12, 1)));
        Assert.Equal(0m, FxSecuritiesMath.AccruedInterest(FxAssetClasses.CorporateBond, 100_000m, 4m, FxCouponFrequencies.Monthly, null, null, purchase));
    }

    [Fact]
    public void AccruedInterest_IsZero_WithoutACouponOrAFrequency_OrForAnEquity()
    {
        var day = new DateOnly(2030, 7, 2);
        var maturity = new DateOnly(2032, 1, 1);
        Assert.Equal(0m, FxSecuritiesMath.AccruedInterest(FxAssetClasses.GovernmentBond, 1_000m, null, FxCouponFrequencies.Annual, null, maturity, day));
        Assert.Equal(0m, FxSecuritiesMath.AccruedInterest(FxAssetClasses.GovernmentBond, 1_000m, 0m, FxCouponFrequencies.Annual, null, maturity, day));
        Assert.Equal(0m, FxSecuritiesMath.AccruedInterest(FxAssetClasses.GovernmentBond, 1_000m, 4m, FxCouponFrequencies.None, null, maturity, day));
        Assert.Equal(0m, FxSecuritiesMath.AccruedInterest(FxAssetClasses.GovernmentBond, 1_000m, 4m, FxCouponFrequencies.AtMaturity, null, maturity, day));
        Assert.Equal(0m, FxSecuritiesMath.AccruedInterest(FxAssetClasses.Equity, 1_000m, 4m, FxCouponFrequencies.Annual, null, maturity, day));
    }

    [Fact]
    public void AnnualIncome_IsTheNominalTimesTheCoupon_ForInterestBearingClasses()
    {
        Assert.Equal(4_000m, FxSecuritiesMath.AnnualIncome(FxAssetClasses.GovernmentBond, 100_000m, 4m));
        Assert.Equal(0m, FxSecuritiesMath.AnnualIncome(FxAssetClasses.GovernmentBond, 100_000m, null));
        Assert.Equal(0m, FxSecuritiesMath.AnnualIncome(FxAssetClasses.Equity, 100_000m, 4m));
    }

    [Fact]
    public void AveragePrice_WeightsTheHeldAndTheBoughtQuantity()
    {
        Assert.Equal(100m, FxSecuritiesMath.AveragePrice(100_000m, 99m, 50_000m, 102m));
        Assert.Equal(5m, FxSecuritiesMath.AveragePrice(0m, 0m, 0m, 5m));
        Assert.Equal(7.5m, FxSecuritiesMath.AveragePrice(0m, 0m, 10m, 7.5m));
    }

    [Fact]
    public void Refresh_ValuesAnOpenPosition_AndZeroesAClosedOne()
    {
        var holding = new FxSecuritiesHolding
        {
            AssetClass = FxAssetClasses.GovernmentBond,
            QuantityNominal = 150_000m,
            AveragePurchasePrice = 100m,
            CurrentMarketPrice = 102m,
            CouponRate = 4m,
            CouponFrequency = FxCouponFrequencies.Annual,
            PurchaseDate = new DateOnly(2030, 1, 1),
            MaturityDate = new DateOnly(2032, 1, 1),
        };

        FxSecuritiesMath.Refresh(holding, new DateOnly(2030, 7, 2));
        var open = (holding.UnrealizedPnl, holding.AccruedCouponRateo);
        holding.QuantityNominal = 0m;
        FxSecuritiesMath.Refresh(holding, new DateOnly(2030, 7, 2));

        Assert.Equal((3_000m, 2_991.78m), open);
        Assert.Equal((0m, 0m), (holding.UnrealizedPnl, holding.AccruedCouponRateo));
        Assert.Throws<ArgumentNullException>(() => FxSecuritiesMath.Refresh(null!, new DateOnly(2030, 1, 1)));
    }
}
