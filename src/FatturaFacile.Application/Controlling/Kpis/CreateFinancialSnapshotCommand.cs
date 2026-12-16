// <copyright file="CreateFinancialSnapshotCommand.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

using FatturaFacile.Application.Messaging;

namespace FatturaFacile.Application.Controlling.Kpis;

/// <summary>Stores the snapshot of a date, computed from the books or entered by hand (Laravel "SnapshotRequest"); a second snapshot of the date replaces the first.</summary>
public sealed record CreateFinancialSnapshotCommand : ICommand<FinancialSnapshotDto>, ITransactionalRequest
{
    /// <summary>Gets the date of the snapshot.</summary>
    public Optional<DateOnly?> SnapshotDate { get; init; }

    /// <summary>Gets the mode: compute (the default) or manual.</summary>
    public Optional<string?> Mode { get; init; }

    /// <summary>Gets the accounts receivable, used in the manual mode.</summary>
    public Optional<decimal?> AccountsReceivableBalance { get; init; }

    /// <summary>Gets the overdue receivables, used in the manual mode.</summary>
    public Optional<decimal?> OverdueReceivablesBalance { get; init; }

    /// <summary>Gets the accounts payable, used in the manual mode.</summary>
    public Optional<decimal?> AccountsPayableBalance { get; init; }

    /// <summary>Gets the value of the inventory, used in the manual mode.</summary>
    public Optional<decimal?> InventoryValuationBalance { get; init; }

    /// <summary>Gets the cash and bank balance, used in the manual mode.</summary>
    public Optional<decimal?> CashAndBankBalance { get; init; }

    /// <summary>Gets the credit sales of the month, used in the manual mode.</summary>
    public Optional<decimal?> CreditSalesPeriod { get; init; }

    /// <summary>Gets the credit purchases of the month, used in the manual mode.</summary>
    public Optional<decimal?> CreditPurchasesPeriod { get; init; }

    /// <summary>Gets the cost of goods sold of the month, used in the manual mode.</summary>
    public Optional<decimal?> CogsPeriod { get; init; }
}
