// <copyright file="CustomerLedgerEntryDetails.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Domain.Sales;

/// <summary>
/// The amounts and references of a <see cref="CustomerLedgerEntry"/>.
/// </summary>
/// <param name="InvoiceId">The invoice or credit note the entry belongs to.</param>
/// <param name="DueDate">The due date of an invoice entry.</param>
/// <param name="Reference">The reference of the source document.</param>
/// <param name="Debit">The debit amount.</param>
/// <param name="Credit">The credit amount.</param>
/// <param name="BalanceAfter">The balance of the customer after the entry.</param>
/// <param name="Currency">The currency.</param>
/// <param name="ExchangeRate">The exchange rate.</param>
/// <param name="Notes">The notes.</param>
public sealed record CustomerLedgerEntryDetails(
    Guid? InvoiceId,
    DateOnly? DueDate,
    string? Reference,
    decimal Debit,
    decimal Credit,
    decimal BalanceAfter,
    string Currency,
    decimal ExchangeRate,
    string? Notes);
