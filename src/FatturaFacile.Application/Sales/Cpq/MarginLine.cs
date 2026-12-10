// <copyright file="MarginLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// A quote line as the margin calculator sees it.
/// </summary>
/// <param name="Quantity">The quantity.</param>
/// <param name="UnitPrice">The unit selling price.</param>
/// <param name="DiscountPercentage">The line discount percentage.</param>
/// <param name="UnitCost">The unit industrial cost.</param>
/// <param name="LaborCost">The unit labor cost.</param>
/// <param name="CostExchangeRate">The rate that converts a cost kept in another currency, or null for 1.</param>
public sealed record MarginLine(decimal Quantity, decimal UnitPrice, decimal DiscountPercentage, decimal UnitCost, decimal LaborCost, decimal? CostExchangeRate = null);
