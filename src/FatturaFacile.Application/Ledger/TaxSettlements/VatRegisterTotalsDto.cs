// <copyright file="VatRegisterTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.TaxSettlements;

/// <summary>
/// The totals of a VAT register.
/// </summary>
/// <param name="Count">The number of lines.</param>
/// <param name="TaxableAmount">The taxable base.</param>
/// <param name="VatAmount">The VAT.</param>
public sealed record VatRegisterTotalsDto(int Count, decimal TaxableAmount, decimal VatAmount);
