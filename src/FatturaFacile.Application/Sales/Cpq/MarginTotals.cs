// <copyright file="MarginTotals.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// The figures of a whole quote.
/// </summary>
/// <param name="ListTotal">The sum of the list totals.</param>
/// <param name="LineDiscountTotal">The list total less the net lines.</param>
/// <param name="GlobalDiscountPercent">The global discount percentage.</param>
/// <param name="GlobalDiscountAmount">The global discount amount.</param>
/// <param name="SurchargeAmount">The surcharge.</param>
/// <param name="NetTotal">The net price after the global discount and the surcharge.</param>
/// <param name="CostTotal">The cost including the setup cost.</param>
/// <param name="MarginAmount">The net price less the cost.</param>
/// <param name="MarginPercent">The margin as a percentage of the net price, or null for a zero net price.</param>
public sealed record MarginTotals(
    decimal ListTotal,
    decimal LineDiscountTotal,
    decimal GlobalDiscountPercent,
    decimal GlobalDiscountAmount,
    decimal SurchargeAmount,
    decimal NetTotal,
    decimal CostTotal,
    decimal MarginAmount,
    decimal? MarginPercent);
