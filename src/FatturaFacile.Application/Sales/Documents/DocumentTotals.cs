// <copyright file="DocumentTotals.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Documents;

/// <summary>
/// The totals of a sales document, rounded to the cent.
/// </summary>
/// <param name="Subtotal">The total of the lines before discounts and taxes.</param>
/// <param name="DiscountTotal">The total line discount.</param>
/// <param name="TotalNet">The net total after discounts.</param>
/// <param name="TotalTax">The total VAT.</param>
/// <param name="TotalGross">The grand total including VAT.</param>
public sealed record DocumentTotals(decimal Subtotal, decimal DiscountTotal, decimal TotalNet, decimal TotalTax, decimal TotalGross);
