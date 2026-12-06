// <copyright file="PaymentImportLineDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.PaymentImports;

/// <summary>
/// A credit of an imported bank statement, as the sales API returns it.
/// </summary>
/// <param name="Id">The identifier.</param>
/// <param name="PaymentImportId">The import the credit belongs to.</param>
/// <param name="InvoiceId">The invoice the credit was booked on.</param>
/// <param name="PaymentId">The payment that books the credit.</param>
/// <param name="BookingDate">The booking date of the bank.</param>
/// <param name="Amount">The credited amount.</param>
/// <param name="Currency">The ISO 4217 currency code.</param>
/// <param name="Reference">The structured creditor reference.</param>
/// <param name="RemittanceInfo">The unstructured remittance text.</param>
/// <param name="DebtorName">The name of the debtor.</param>
/// <param name="Status">The status ("unmatched" or "matched").</param>
/// <param name="Note">The note that tells why the credit could not be booked.</param>
/// <param name="FeeAmount">The bank charges kept out of the credit.</param>
/// <param name="ReferenceType">The payment channel of the reference.</param>
public sealed record PaymentImportLineDto(
    Guid Id,
    Guid PaymentImportId,
    Guid? InvoiceId,
    Guid? PaymentId,
    DateOnly? BookingDate,
    decimal Amount,
    string Currency,
    string? Reference,
    string? RemittanceInfo,
    string? DebtorName,
    string Status,
    string? Note,
    decimal FeeAmount,
    string? ReferenceType);
