// <copyright file="ItalianFiscalLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Sales.Fiscal;

/// <summary>
/// One invoice line as seen by the fiscal calculator.
/// </summary>
/// <param name="Quantity">The quantity.</param>
/// <param name="UnitPrice">The unit price.</param>
/// <param name="TaxRate">The VAT rate in percent.</param>
/// <param name="DiscountPercent">The discount in percent.</param>
/// <param name="Nature">The natura code.</param>
/// <param name="WithholdingApplies">Whether the line is subject to withholding.</param>
/// <param name="FundApplies">Whether the line is subject to the social security fund.</param>
public sealed record ItalianFiscalLine(
    decimal Quantity,
    decimal UnitPrice,
    decimal TaxRate,
    decimal DiscountPercent = 0m,
    string? Nature = null,
    bool WithholdingApplies = true,
    bool FundApplies = true);
