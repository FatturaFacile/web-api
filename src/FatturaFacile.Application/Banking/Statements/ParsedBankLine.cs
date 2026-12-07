// <copyright file="ParsedBankLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Banking.Statements;

/// <summary>
/// One movement read from a camt statement.
/// </summary>
/// <param name="Direction">"credit" or "debit".</param>
/// <param name="BookingDate">The booking date.</param>
/// <param name="ValueDate">The value date.</param>
/// <param name="Amount">The amount (positive, two decimals).</param>
/// <param name="FeeAmount">The charges kept out of the movement (two decimals).</param>
/// <param name="Currency">The ISO 4217 currency code.</param>
/// <param name="Reference">The end-to-end reference.</param>
/// <param name="QrReference">The structured creditor reference (QR or SCOR), without spaces.</param>
/// <param name="Description">The remittance information.</param>
/// <param name="CounterpartName">The name of the counterpart.</param>
/// <param name="CounterpartIban">The IBAN of the counterpart.</param>
/// <param name="EntryReference">The reference of the booking in the books of the bank.</param>
/// <param name="DedupeKey">The hash that recognises the same movement in another file.</param>
public sealed record ParsedBankLine(
    string Direction,
    DateOnly BookingDate,
    DateOnly ValueDate,
    decimal Amount,
    decimal FeeAmount,
    string Currency,
    string? Reference,
    string? QrReference,
    string? Description,
    string? CounterpartName,
    string? CounterpartIban,
    string? EntryReference,
    string DedupeKey);
