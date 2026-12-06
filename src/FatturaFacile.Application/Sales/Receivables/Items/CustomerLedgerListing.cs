// <copyright file="CustomerLedgerListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Receivables.Items;

/// <summary>
/// The columns of the customer ledger grid.
/// </summary>
public static class CustomerLedgerListing
{
    /// <summary>
    /// Gets the column map.
    /// </summary>
    public static GridColumnMap<CustomerLedgerEntry> Columns { get; } = new GridColumnMap<CustomerLedgerEntry>()
        .Add("id", e => e.Id)
        .Add("invoice_id", e => e.InvoiceId)
        .Add("entry_number", e => e.EntryNumber)
        .Add("entry_date", e => e.EntryDate)
        .Add("due_date", e => e.DueDate)
        .Add("entry_type", e => e.EntryType)
        .Add("document_reference", e => e.DocumentReference)
        .Add("debit_amount", e => e.DebitAmount)
        .Add("credit_amount", e => e.CreditAmount)
        .Add("balance_after", e => e.BalanceAfter)
        .Add("cleared_amount", e => e.ClearedAmount)
        .Add("currency", e => e.Currency)
        .Add("status", e => e.Status)
        .Add("created_at", e => e.CreatedAt);
}
