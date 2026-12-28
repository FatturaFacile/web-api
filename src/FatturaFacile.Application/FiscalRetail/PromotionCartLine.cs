// <copyright file="PromotionCartLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.FiscalRetail;

/// <summary>A line the promotions work on.</summary>
/// <param name="ProductId">The product.</param>
/// <param name="Quantity">The quantity.</param>
/// <param name="UnitPrice">The net unit price.</param>
/// <param name="TaxRate">The VAT rate.</param>
public sealed record PromotionCartLine(Guid? ProductId, decimal Quantity, decimal UnitPrice, decimal TaxRate);
