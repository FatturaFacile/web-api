// <copyright file="ItalianFiscalWithholding.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Sales.Fiscal;

/// <summary>
/// The withholding tax (ritenuta d'acconto).
/// </summary>
/// <param name="Type">The type.</param>
/// <param name="Reason">The reason (causale).</param>
/// <param name="Rate">The rate in percent.</param>
/// <param name="TaxablePercent">The part of the eligible amount that is taxable.</param>
/// <param name="IncludesFund">Whether the base includes the fund.</param>
public sealed record ItalianFiscalWithholding(string Type, string Reason, decimal Rate, decimal TaxablePercent = 100m, bool IncludesFund = false);
