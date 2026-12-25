// <copyright file="RoundingCodes.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.StatutoryFinancials;

/// <summary>The lines the rounding quadrature works on.</summary>
/// <param name="BsProfit">The result of the year in the balance sheet.</param>
/// <param name="BsReserve">The rounding reserve.</param>
/// <param name="BsAssets">The total assets.</param>
/// <param name="BsLiabilities">The total liabilities and equity.</param>
/// <param name="IsProfit">The net result of the income statement.</param>
/// <param name="IsRoundIncome">The rounding income.</param>
/// <param name="IsRoundCost">The rounding cost.</param>
public sealed record RoundingCodes(
    string BsProfit,
    string BsReserve,
    string BsAssets,
    string BsLiabilities,
    string IsProfit,
    string IsRoundIncome,
    string IsRoundCost);
