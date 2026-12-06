// <copyright file="ListPriceQuote.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Pricing;

/// <summary>
/// The list price of a product before any discount policy.
/// </summary>
/// <param name="Price">The list price.</param>
/// <param name="Source">Where the price comes from ("price_list" or "none").</param>
/// <param name="PriceListId">The price list the price comes from.</param>
public sealed record ListPriceQuote(decimal Price, string Source, Guid? PriceListId);
