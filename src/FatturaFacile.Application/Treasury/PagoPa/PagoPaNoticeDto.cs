// <copyright file="PagoPaNoticeDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Treasury.PagoPa;

/// <summary>
/// A pagoPA payment notice, as the Laravel "PagoPaNoticeResource" shows it.
/// </summary>
/// <param name="Id">The notice.</param>
/// <param name="InvoiceId">The invoice the notice is issued for, if any.</param>
/// <param name="ReferenceType">The type of the other record the notice is issued for, if any.</param>
/// <param name="ReferenceId">The other record the notice is issued for, if any.</param>
/// <param name="DebtorName">The debtor.</param>
/// <param name="DebtorFiscalCode">The fiscal code of the debtor, if known.</param>
/// <param name="Amount">The amount to pay.</param>
/// <param name="Currency">The currency.</param>
/// <param name="DueDate">The due date.</param>
/// <param name="Causale">The reason of the payment.</param>
/// <param name="Iuv">The unique payment identifier.</param>
/// <param name="NoticeCode">The notice code.</param>
/// <param name="CreditorFiscalCode">The fiscal code of the creditor.</param>
/// <param name="Status">The status: pending, paid, expired or cancelled.</param>
/// <param name="PaidAt">The moment the notice was paid, if it was.</param>
public sealed record PagoPaNoticeDto(
    Guid Id,
    Guid? InvoiceId,
    string? ReferenceType,
    Guid? ReferenceId,
    string DebtorName,
    string? DebtorFiscalCode,
    decimal Amount,
    string Currency,
    DateOnly DueDate,
    string Causale,
    string Iuv,
    string NoticeCode,
    string CreditorFiscalCode,
    string Status,
    DateTime? PaidAt);
