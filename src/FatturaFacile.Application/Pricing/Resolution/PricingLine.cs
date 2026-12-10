// <copyright file="PricingLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Pricing.Resolution;

/// <summary>
/// A validated line the price resolution engine prices.
/// </summary>
/// <param name="ProductId">The product.</param>
/// <param name="Quantity">The quantity, greater than zero.</param>
/// <param name="ManualDiscountCascade">The manual discount cascade of the line, or <see langword="null"/>.</param>
public sealed record PricingLine(Guid ProductId, decimal Quantity, string? ManualDiscountCascade);
