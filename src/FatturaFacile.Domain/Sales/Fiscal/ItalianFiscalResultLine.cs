// <copyright file="ItalianFiscalResultLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Sales.Fiscal;

/// <summary>
/// The computed figures of one line.
/// </summary>
/// <param name="Net">The net amount.</param>
/// <param name="TaxRate">The applied VAT rate.</param>
/// <param name="Nature">The natura.</param>
/// <param name="WithholdingApplies">Whether the line is subject to withholding.</param>
/// <param name="FundApplies">Whether the line is subject to the fund.</param>
public sealed record ItalianFiscalResultLine(decimal Net, decimal TaxRate, string? Nature, bool WithholdingApplies, bool FundApplies);
