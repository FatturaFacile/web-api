// <copyright file="TaxLedgerEntryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.TaxEngine;

/// <summary>A line written to the cross-border ledger.</summary>
/// <param name="Id">The line.</param>
/// <param name="DocumentNumber">The document number.</param>
/// <param name="SupplyDate">The first day of the part.</param>
/// <param name="Regime">The regime.</param>
/// <param name="NetAmountEur">Net in euro.</param>
/// <param name="VatAmountEur">VAT in euro.</param>
public sealed record TaxLedgerEntryDto(
    Guid Id,
    string DocumentNumber,
    DateOnly SupplyDate,
    string Regime,
    decimal NetAmountEur,
    decimal VatAmountEur);
