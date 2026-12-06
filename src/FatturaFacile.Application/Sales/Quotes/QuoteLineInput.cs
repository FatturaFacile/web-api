// <copyright file="QuoteLineInput.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using System.Text.Json;

namespace FatturaFacile.Application.Sales.Quotes;

/// <summary>
/// A quote line of a request body, before validation: a missing mandatory value is reported by the validator.
/// </summary>
/// <param name="ProductId">The linked product.</param>
/// <param name="Description">The description.</param>
/// <param name="Quantity">The quantity (greater than zero).</param>
/// <param name="UnitPrice">The unit price (not negative).</param>
/// <param name="TaxRate">The VAT rate percentage (0 to 100).</param>
/// <param name="DiscountPercentage">The discount percentage (0 to 100); a missing value is zero.</param>
/// <param name="CostPrice">The industrial cost price (not negative); a missing value is zero.</param>
/// <param name="LaborCost">The labor cost (not negative); a missing value is zero.</param>
/// <param name="ConfigurationSnapshot">The configuration snapshot of a configured product.</param>
/// <param name="IsOptional">Whether the line is optional for the customer; a missing value is false.</param>
/// <param name="IsSelected">Whether an optional line is selected; a missing value is true.</param>
public sealed record QuoteLineInput(
    Guid? ProductId,
    string? Description,
    decimal? Quantity,
    decimal? UnitPrice,
    decimal? TaxRate,
    decimal? DiscountPercentage,
    decimal? CostPrice,
    decimal? LaborCost,
    JsonElement? ConfigurationSnapshot,
    bool? IsOptional,
    bool? IsSelected);
