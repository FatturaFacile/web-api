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

    /// <summary>Gets the columns of the expense reports.</summary>
    public static GridColumnMap<ExpenseReport> Reports { get; } = new GridColumnMap<ExpenseReport>()
        .Add("id", x => x.Id)
        .Add("report_number", x => x.ReportNumber)
        .Add("title", x => x.Title)
        .Add("employee_id", x => x.EmployeeId)
        .Add("user_id", x => x.UserId)
        .Add("status", x => x.Status)
        .Add("period_start", x => x.PeriodStart)
        .Add("period_end", x => x.PeriodEnd)
        .Add("currency", x => x.Currency);
}
