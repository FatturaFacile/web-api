// <copyright file="SalesJournalLine.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Ledger.Journals;
using FatturaFacile.Domain.Sales;

namespace FatturaFacile.Application.Sales.Invoices;

/// <summary>
/// Builds the journal lines of a sales document in its currency and at its rate.
/// </summary>
public static class SalesJournalLine
{
    /// <summary>
    /// The partner type of the receivable line.
    /// </summary>
    public const string CustomerPartner = "customer";

    /// <summary>
    /// Builds a line from a signed amount: a positive one is a debit, a negative one a credit.
    /// </summary>
    /// <param name="invoice">The document.</param>
    /// <param name="account">The account.</param>
    /// <param name="debit">The signed debit.</param>
    /// <param name="description">The description.</param>
    /// <returns>The line.</returns>
    public static JournalPostingLine Of(Invoice invoice, Guid account, decimal debit, string description)
    {
        ArgumentNullException.ThrowIfNull(invoice);
        return new JournalPostingLine
        {
            AccountId = account,
            DebitAmount = Math.Max(debit, 0m),
            CreditAmount = Math.Max(-debit, 0m),
            Currency = invoice.Currency,
            ExchangeRate = invoice.ExchangeRate,
            Description = description,
        };
    }
}
