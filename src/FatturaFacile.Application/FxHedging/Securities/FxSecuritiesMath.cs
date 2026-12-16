// <copyright file="FxSecuritiesMath.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.FxHedging.Common;
using FatturaFacile.Domain.FxHedging;

namespace FatturaFacile.Application.FxHedging.Securities;

/// <summary>
/// The valuation maths of the securities portfolio (Laravel "SecuritiesMath"). Bonds and time deposits are quoted in percent of the nominal (price
/// 100 is par), funds and equities per unit. The accrued interest (rateo) of a bond runs from the last coupon date: the coupon schedule is walked
/// back from the maturity date in steps of 12 divided by the frequency months; a time deposit accrues simple interest ACT/365 from the purchase date.
/// </summary>
public static class FxSecuritiesMath
{
    private const decimal Percent = 100m;
    private const int DaysPerYear = 365;
    private const int MonthsPerYear = 12;
    private const int QuantityDecimals = 4;
    private const int PriceDecimals = 6;

    private static readonly Dictionary<string, int> CouponsPerYear = new(StringComparer.Ordinal)
    {
        [FxCouponFrequencies.None] = 0,
        [FxCouponFrequencies.AtMaturity] = 0,
        [FxCouponFrequencies.Annual] = 1,
        [FxCouponFrequencies.Semiannual] = 2,
        [FxCouponFrequencies.Quarterly] = 4,
        [FxCouponFrequencies.Monthly] = 12,
    };

    /// <summary>Tells whether the price of an asset class is a percentage of the nominal.</summary>
    /// <param name="assetClass">The asset class.</param>
    /// <returns><see langword="true"/> for time deposits and bonds.</returns>
    public static bool IsQuotedInPercent(string assetClass) =>
        string.Equals(assetClass, FxAssetClasses.TimeDeposit, StringComparison.Ordinal)
        || string.Equals(assetClass, FxAssetClasses.GovernmentBond, StringComparison.Ordinal)
        || string.Equals(assetClass, FxAssetClasses.CorporateBond, StringComparison.Ordinal);

    /// <summary>Rounds a quantity to four decimals.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The rounded value.</returns>
    public static decimal Quantity(decimal value) => FxFormat.Round(value, QuantityDecimals);

    /// <summary>Rounds a price to six decimals.</summary>
    /// <param name="value">The value.</param>
    /// <returns>The rounded value.</returns>
    public static decimal Price(decimal value) => FxFormat.Round(value, PriceDecimals);

    /// <summary>Gets the amount of a quantity at a price: quantity times price over 100 for the percent-quoted classes, quantity times price otherwise.</summary>
    /// <param name="assetClass">The asset class.</param>
    /// <param name="quantity">The quantity.</param>
    /// <param name="price">The price.</param>
    /// <returns>The amount.</returns>
    public static decimal Amount(string assetClass, decimal quantity, decimal price)
    {
        var gross = quantity * price;
        return FxFormat.Money(IsQuotedInPercent(assetClass) ? gross / Percent : gross);
    }

    /// <summary>Gets the unrealised result of a position.</summary>
    /// <param name="assetClass">The asset class.</param>
    /// <param name="quantity">The quantity.</param>
    /// <param name="averagePrice">The average purchase price.</param>
    /// <param name="marketPrice">The market price.</param>
    /// <returns>The market value less the cost.</returns>
    public static decimal UnrealizedPnl(string assetClass, decimal quantity, decimal averagePrice, decimal marketPrice) =>
        FxFormat.Money(Amount(assetClass, quantity, marketPrice) - Amount(assetClass, quantity, averagePrice));

    /// <summary>Gets the interest a position accrued up to a day.</summary>
    /// <param name="assetClass">The asset class.</param>
    /// <param name="nominal">The nominal.</param>
    /// <param name="couponRate">The coupon rate, in percent.</param>
    /// <param name="frequency">The coupon frequency.</param>
    /// <param name="purchaseDate">The purchase date.</param>
    /// <param name="maturityDate">The maturity date.</param>
    /// <param name="asOf">The day.</param>
    /// <returns>The accrued interest.</returns>
    public static decimal AccruedInterest(string assetClass, decimal nominal, decimal? couponRate, string frequency, DateOnly? purchaseDate, DateOnly? maturityDate, DateOnly asOf)
    {
        if (couponRate is not { } rate || rate == 0m || !IsQuotedInPercent(assetClass))
        {
            return 0m;
        }

        if (string.Equals(assetClass, FxAssetClasses.TimeDeposit, StringComparison.Ordinal))
        {
            return AccruedDepositInterest(nominal, rate, purchaseDate, maturityDate, asOf);
        }

        var perYear = CouponsPerYear.GetValueOrDefault(frequency);
        if (perYear == 0 || (maturityDate ?? purchaseDate) is not { } anchor || (maturityDate is { } due && asOf >= due))
        {
            return 0m;
        }

        var step = MonthsPerYear / perYear;
        DateOnly last;
        DateOnly next;
        if (maturityDate is not null)
        {
            next = anchor;
            last = next.AddMonths(-step);
            while (last > asOf)
            {
                next = last;
                last = next.AddMonths(-step);
            }
        }
        else
        {
            last = anchor;
            next = last.AddMonths(step);
            while (next <= asOf)
            {
                last = next;
                next = last.AddMonths(step);
            }
        }

        var period = next.DayNumber - last.DayNumber;
        var elapsed = asOf.DayNumber - last.DayNumber;
        if (period <= 0 || elapsed <= 0)
        {
            return 0m;
        }

        var coupon = nominal * (rate / Percent) / perYear;
        return FxFormat.Money(coupon * ((decimal)elapsed / period));
    }

    /// <summary>Gets the annual interest income of a position at its coupon.</summary>
    /// <param name="assetClass">The asset class.</param>
    /// <param name="nominal">The nominal.</param>
    /// <param name="couponRate">The coupon rate, in percent.</param>
    /// <returns>The nominal times the coupon rate.</returns>
    public static decimal AnnualIncome(string assetClass, decimal nominal, decimal? couponRate) =>
        couponRate is { } rate && IsQuotedInPercent(assetClass) ? FxFormat.Money(nominal * (rate / Percent)) : 0m;

    /// <summary>Gets the weighted average price after a purchase on top of an existing position.</summary>
    /// <param name="heldQuantity">The quantity held.</param>
    /// <param name="heldAveragePrice">The average price of the quantity held.</param>
    /// <param name="boughtQuantity">The quantity bought.</param>
    /// <param name="price">The price paid.</param>
    /// <returns>The new average price.</returns>
    public static decimal AveragePrice(decimal heldQuantity, decimal heldAveragePrice, decimal boughtQuantity, decimal price)
    {
        var total = heldQuantity + boughtQuantity;
        return total == 0m ? Price(price) : Price(((heldQuantity * heldAveragePrice) + (boughtQuantity * price)) / total);
    }

    /// <summary>Recomputes the unrealised result and the accrued coupon (rateo) of a position at a day.</summary>
    /// <param name="holding">The position; it is changed.</param>
    /// <param name="asOf">The day.</param>
    public static void Refresh(FxSecuritiesHolding holding, DateOnly asOf)
    {
        ArgumentNullException.ThrowIfNull(holding);
        var open = holding.QuantityNominal > 0m;
        holding.UnrealizedPnl = open ? UnrealizedPnl(holding.AssetClass, holding.QuantityNominal, holding.AveragePurchasePrice, holding.CurrentMarketPrice) : 0m;
        holding.AccruedCouponRateo = open
            ? AccruedInterest(holding.AssetClass, holding.QuantityNominal, holding.CouponRate, holding.CouponFrequency, holding.PurchaseDate, holding.MaturityDate, asOf)
            : 0m;
    }

    private static decimal AccruedDepositInterest(decimal nominal, decimal rate, DateOnly? purchaseDate, DateOnly? maturityDate, DateOnly asOf)
    {
        if (purchaseDate is not { } start || asOf <= start)
        {
            return 0m;
        }

        var end = maturityDate is { } due && asOf > due ? due : asOf;
        var days = end.DayNumber - start.DayNumber;
        return FxFormat.Money(nominal * (rate / Percent) * days / DaysPerYear);
    }
}
