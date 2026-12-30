// <copyright file="PosPriceRow.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.PointOfSale;

/// <summary>A price of a list.</summary>
/// <param name="ProductId">The product.</param>
/// <param name="Price">The price, adjusted by the child lists.</param>
/// <param name="MinQuantity">The minimum quantity.</param>
public sealed record PosPriceRow(Guid ProductId, decimal Price, decimal MinQuantity);
