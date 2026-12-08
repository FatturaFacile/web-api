// <copyright file="ItalianFiscalFund.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Sales.Fiscal;

/// <summary>
/// The social security fund (cassa previdenziale) applied on the eligible lines.
/// </summary>
/// <param name="Type">The fund type.</param>
/// <param name="Percent">The percentage.</param>
/// <param name="VatRate">The VAT rate of the fund, when set.</param>
/// <param name="Nature">The natura of the fund, when set.</param>
/// <param name="WithholdingApplies">Whether the fund is subject to withholding.</param>
public sealed record ItalianFiscalFund(string Type, decimal Percent, decimal? VatRate = null, string? Nature = null, bool WithholdingApplies = false);
