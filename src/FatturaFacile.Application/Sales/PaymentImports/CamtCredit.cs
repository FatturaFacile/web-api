// <copyright file="CamtCredit.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.PaymentImports;

/// <summary>
/// An incoming payment read from a camt.053 or camt.054 statement: one credit of one transaction detail.
/// </summary>
/// <param name="Hash">The hash that recognises the same credit in another file.</param>
/// <param name="BookingDate">The booking date of the bank.</param>
/// <param name="Amount">The credited amount (two decimals).</param>
/// <param name="Currency">The ISO 4217 currency code.</param>
/// <param name="EntryReference">The reference of the booking in the books of the bank (at most 100 characters).</param>
/// <param name="Reference">The structured creditor reference (QR or SCOR), without spaces.</param>
/// <param name="RemittanceInfo">The unstructured remittance text (at most 500 characters).</param>
/// <param name="DebtorName">The name of the debtor.</param>
/// <param name="FeeAmount">The bank charges kept out of the credit (two decimals).</param>
/// <param name="ReferenceType">The payment channel of the reference: "qr", "pvr", "scor" or "other".</param>
public sealed record CamtCredit(
    string Hash,
    DateOnly? BookingDate,
    decimal Amount,
    string Currency,
    string? EntryReference,
    string? Reference,
    string? RemittanceInfo,
    string? DebtorName,
    decimal FeeAmount,
    string? ReferenceType);
