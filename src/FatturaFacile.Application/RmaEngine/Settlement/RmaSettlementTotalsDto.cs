// <copyright file="RmaSettlementTotalsDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.RmaEngine.Settlement;

/// <summary>
/// The totals of the settlement of a return.
/// </summary>
/// <param name="Base">The value of the lines.</param>
/// <param name="Fee">The restocking fees.</param>
/// <param name="Net">The net refund.</param>
/// <param name="Vat">The VAT of the refund.</param>
/// <param name="Gross">The gross refund.</param>
/// <param name="CreditNoteGross">The gross refund by credit note.</param>
/// <param name="StoreCreditGross">The gross refund as store credit.</param>
/// <param name="RevenueBase">The value of the lines that reverse revenue.</param>
public sealed record RmaSettlementTotalsDto(
    decimal Base,
    decimal Fee,
    decimal Net,
    decimal Vat,
    decimal Gross,
    decimal CreditNoteGross,
    decimal StoreCreditGross,
    decimal RevenueBase);
