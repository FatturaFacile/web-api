// <copyright file="FxMarketSnapshot.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.Pricing;

/// <summary>
/// The market inputs of one valuation (Laravel "MarketSnapshot"): the spot and the forward rate of the maturity, the discount rate of the sell
/// currency, the rate that converts the sell currency into the reporting currency, and whether the forward comes from observable market points
/// rather than from the interest rate parity fallback.
/// </summary>
/// <param name="Spot">The spot rate.</param>
/// <param name="Forward">The forward rate of the maturity.</param>
/// <param name="DiscountRatePercent">The money market rate of the sell currency, in percent per year.</param>
/// <param name="SellToReportingRate">The rate that converts the sell currency into the reporting currency.</param>
/// <param name="Observable">Whether the forward comes from observable points.</param>
public sealed record FxMarketSnapshot(decimal Spot, decimal Forward, decimal DiscountRatePercent, decimal SellToReportingRate, bool Observable);
