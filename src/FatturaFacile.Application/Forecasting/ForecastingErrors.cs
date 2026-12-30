// <copyright file="ForecastingErrors.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Domain.Exceptions;

namespace FatturaFacile.Application.Forecasting;

/// <summary>The refusals of the forecasting endpoints.</summary>
public static class ForecastingErrors
{
    /// <summary>The tenant has no liquidity run that matches.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException RunNotFound() => new("forecast_run_not_found", "There is no liquidity run yet.", parameters: null);

    /// <summary>A forecast does not exist in the company.</summary>
    /// <returns>The exception (404).</returns>
    public static EntityNotFoundException ForecastNotFound() => new("forecast_not_found", "A forecast does not exist.", parameters: null);

    /// <summary>No forecast matches the products or identifiers.</summary>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException NothingToApply() => new("forecast_nothing_to_apply", "There is no forecast to apply.");

    /// <summary>A product has no stock item to hold a reorder rule.</summary>
    /// <param name="product">The product code or identifier.</param>
    /// <returns>The exception (422).</returns>
    public static BusinessRuleViolationException NoStockItem(string product) =>
        new(
            "forecast_no_stock_item",
            $"The product {product} has no stock item to hold a reorder rule.",
            new Dictionary<string, object?>(StringComparer.Ordinal) { ["product"] = product });
}
