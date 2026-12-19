// <copyright file="ExpenseListing.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Grid;
using FatturaFacile.Domain.ExpenseManagement;

namespace FatturaFacile.Application.ExpenseManagement;

/// <summary>The grid columns of the expense management listings.</summary>
public static class ExpenseListing
{
    /// <summary>Gets the card statement line columns.</summary>
    public static GridColumnMap<ExpenseCardTransaction> CardTransactions { get; } = new GridColumnMap<ExpenseCardTransaction>()
        .Add("id", x => x.Id)
        .Add("card_account_id", x => x.CardAccountId)
        .Add("merchant_name", x => x.MerchantName)
        .Add("transaction_date", x => x.TransactionDate)
        .Add("currency", x => x.Currency)
        .Add("status", x => x.Status);
}
