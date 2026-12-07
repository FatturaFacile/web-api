// <copyright file="VatRegisterDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Ledger.TaxSettlements;

/// <summary>
/// A VAT register: its lines and totals.
/// </summary>
/// <param name="Lines">The lines, oldest first.</param>
/// <param name="Totals">The totals.</param>
public sealed record VatRegisterDto(IReadOnlyList<VatRegisterLineDto> Lines, VatRegisterTotalsDto Totals);
