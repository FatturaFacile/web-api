// <copyright file="CustomerLedgerEntryDto.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Sales.Receivables;

/// <summary>
/// An entry of the customer sub-ledger (Laravel "CustomerLedgerEntryResource").
/// </summary>
/// <param name="Id">The entry identifier.</param>
/// <param name="TenantId">The tenant.</param>
/// <param name="CustomerId">The customer.</param>
/// <param name="InvoiceId">The invoice.</param>
/// <param name="EntryNumber">The entry number.</param>
/// <param name="EntryDate">The date of the movement.</param>
/// <param name="DueDate">The due date.</param>
/// <param name="EntryType">"invoice", "credit_note" or "payment".</param>
/// <param name="DocumentReference">The reference of the document.</param>
/// <param name="DebitAmount">The debit amount.</param>
/// <param name="CreditAmount">The credit amount.</param>
/// <param name="BalanceAfter">The balance after the entry.</param>
/// <param name="ClearedAmount">The amount collected.</param>
/// <param name="OutstandingAmount">The amount still to collect.</param>
/// <param name="Currency">The currency.</param>
/// <param name="Status">The status.</param>
public sealed record CustomerLedgerEntryDto(
    Guid Id,
    Guid? TenantId,
    Guid CustomerId,
    Guid? InvoiceId,
    string EntryNumber,
    DateOnly EntryDate,
    DateOnly? DueDate,
    string EntryType,
    string? DocumentReference,
    decimal DebitAmount,
    decimal CreditAmount,
    decimal BalanceAfter,
    decimal ClearedAmount,
    decimal OutstandingAmount,
    string Currency,
    string Status);
