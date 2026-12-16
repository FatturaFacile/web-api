// <copyright file="FxForwardPricer.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.FxHedging.Common;
using FatturaFacile.Domain.FxHedging;

namespace FatturaFacile.Application.FxHedging.Pricing;

/// <summary>
/// The mark-to-market of FX forwards, swaps and zero-cost collars with the discounted forward method (Laravel "ForwardPricer"):
/// forward N x (F - K) x DF, with F the market forward of the maturity and K the contract rate; swap the far leg as a forward plus the near leg
/// (opposite sign) while the near value date lies ahead; collar the intrinsic value of the cap and the floor, N x (max(F - cap, 0) - max(floor - F, 0))
/// x DF (the time value is not valued). DF = 1 / (1 + r x days / 365), with r the money market rate of the sell currency.
/// </summary>
public static class FxForwardPricer
{
    private const decimal Percent = 100m;
    private const decimal DaysInYear = 365m;
    private const int DiscountDecimals = 8;

    /// <summary>Values a derivative.</summary>
    /// <param name="terms">The terms.</param>
    /// <param name="market">The market inputs.</param>
    /// <param name="valuationDate">The valuation day.</param>
    /// <returns>The valuation.</returns>
    public static FxDerivativeValuation Value(FxDerivativeTerms terms, FxMarketSnapshot market, DateOnly valuationDate)
    {
        ArgumentNullException.ThrowIfNull(terms);
        ArgumentNullException.ThrowIfNull(market);
        var days = Math.Max(0, terms.MaturityDate.DayNumber - valuationDate.DayNumber);
        var discount = DiscountFactor(market.DiscountRatePercent, days);
        var inceptionForward = terms.SpotAtInception is { } spot ? spot + terms.SwapPoints : terms.Strike;
        var isCollar = string.Equals(terms.Instrument, FxInstrumentTypes.OptionCollar, StringComparison.Ordinal);
        var fair = terms.Instrument switch
        {
            FxInstrumentTypes.OptionCollar => CollarValue(terms, market.Forward, discount),
            FxInstrumentTypes.Swap => SwapValue(terms, market, valuationDate, discount),
            _ => terms.Notional * (market.Forward - terms.Strike) * discount,
        };
        var hypothetical = isCollar ? fair : terms.Notional * (market.Forward - inceptionForward) * discount;
        return new FxDerivativeValuation(
            FxFormat.Money(fair),
            FxFormat.Money(fair * market.SellToReportingRate),
            FxFormat.Money(hypothetical * market.SellToReportingRate),
            Math.Round(discount, DiscountDecimals, MidpointRounding.AwayFromZero),
            market.Forward,
            market.Spot,
            days,
            market.Observable);
    }

    /// <summary>Computes the discount factor of a maturity with simple interest on ACT/365.</summary>
    /// <param name="ratePercent">The money market rate, in percent per year.</param>
    /// <param name="days">The days to the maturity.</param>
    /// <returns>The discount factor.</returns>
    public static decimal DiscountFactor(decimal ratePercent, int days) => 1m / (1m + (ratePercent / Percent * days / DaysInYear));

    private static decimal SwapValue(FxDerivativeTerms terms, FxMarketSnapshot market, DateOnly valuationDate, decimal discount)
    {
        var far = terms.Notional * (market.Forward - terms.Strike) * discount;
        return terms.SpotAtInception is not { } inception || valuationDate >= terms.ValueDate
            ? far
            : far - (terms.Notional * (market.Spot - inception));
    }

    private static decimal CollarValue(FxDerivativeTerms terms, decimal forward, decimal discount)
    {
        var upper = terms.OptionCap is { } cap && forward > cap ? forward - cap : 0m;
        var lower = terms.OptionFloor is { } floor && floor > forward ? floor - forward : 0m;
        return terms.Notional * (upper - lower) * discount;
    }
}
