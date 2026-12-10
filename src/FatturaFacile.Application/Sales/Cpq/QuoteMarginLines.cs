// <copyright file="QuoteMarginLines.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Cpq;

/// <summary>
/// Builds the margin lines of a quote (Laravel "QuoteMarginSimulator::lines()"): an optional line the customer did not take
/// is not part of the price.
/// </summary>
public static class QuoteMarginLines
{
    /// <summary>
    /// Gets the billable lines of a quote.
    /// </summary>
    /// <param name="items">The lines of the quote.</param>
    /// <param name="costExchangeRate">The rate that converts the costs into the currency of the quote, or null for 1.</param>
    /// <returns>The margin lines.</returns>
    public static IReadOnlyList<MarginLine> From(IEnumerable<QuoteItem> items, decimal? costExchangeRate = null)
    {
        ArgumentNullException.ThrowIfNull(items);
        return
        [
            .. items
                .Where(item => !item.IsOptional || item.IsSelected)
                .Select(item => new MarginLine(item.Quantity, item.UnitPrice, item.DiscountPercentage, item.CostPrice, item.LaborCost, costExchangeRate)),
        ];
    }
}
