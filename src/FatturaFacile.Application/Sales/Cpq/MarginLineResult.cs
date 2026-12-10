// <copyright file="MarginLineResult.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// The figures of one line.
/// </summary>
/// <param name="ListTotal">Quantity times the unit price.</param>
/// <param name="DiscountPercentage">The discount percentage, clamped between 0 and 100.</param>
/// <param name="NetTotal">The list total less the discount.</param>
/// <param name="CostTotal">The industrial cost of the line.</param>
/// <param name="MarginAmount">The net price less the cost.</param>
/// <param name="MarginPercent">The margin as a percentage of the net price, or null for a zero net price.</param>
public sealed record MarginLineResult(decimal ListTotal, decimal DiscountPercentage, decimal NetTotal, decimal CostTotal, decimal MarginAmount, decimal? MarginPercent);
