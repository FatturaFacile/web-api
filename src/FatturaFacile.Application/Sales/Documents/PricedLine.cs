// <copyright file="PricedLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Documents;

/// <summary>
/// The pricing attributes of a sales document line, the input of <see cref="DocumentTotalsCalculator"/>.
/// </summary>
/// <param name="Quantity">The quantity.</param>
/// <param name="UnitPrice">The unit price before tax and discount.</param>
/// <param name="TaxRate">The VAT rate percentage.</param>
/// <param name="DiscountPercentage">The line discount percentage.</param>
public readonly record struct PricedLine(decimal Quantity, decimal UnitPrice, decimal TaxRate, decimal DiscountPercentage);
