// <copyright file="FxDerivativeValuation.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FxHedging.Pricing;

/// <summary>
/// The result of the valuation of a derivative (Laravel "DerivativeValuation"): the fair value in the sell and in the reporting currency, the
/// fair value of the hypothetical derivative (the perfect hedge of the hedged item) and the discount factor.
/// </summary>
/// <param name="FairValueSellCurrency">The fair value in the sell currency.</param>
/// <param name="FairValueReporting">The fair value in the reporting currency.</param>
/// <param name="HypotheticalFairValueReporting">The fair value of the hypothetical derivative in the reporting currency.</param>
/// <param name="DiscountFactor">The discount factor of the maturity.</param>
/// <param name="ForwardRate">The forward rate of the maturity.</param>
/// <param name="SpotRate">The spot rate.</param>
/// <param name="DaysToMaturity">The days from the valuation to the maturity.</param>
/// <param name="Observable">Whether the forward comes from observable points.</param>
public sealed record FxDerivativeValuation(
    decimal FairValueSellCurrency,
    decimal FairValueReporting,
    decimal HypotheticalFairValueReporting,
    decimal DiscountFactor,
    decimal ForwardRate,
    decimal SpotRate,
    int DaysToMaturity,
    bool Observable);
