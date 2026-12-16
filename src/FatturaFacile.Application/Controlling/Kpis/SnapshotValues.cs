// <copyright file="SnapshotValues.cs" company="Fattura Facile">
// Copyright (c) Fattura Facile. All rights reserved.
// </copyright>

namespace FatturaFacile.Application.Controlling.Kpis;

/// <summary>The balances of a snapshot; a null value leaves the stored one as it is.</summary>
public sealed record SnapshotValues
{
    /// <summary>Gets the accounts receivable.</summary>
    public decimal? AccountsReceivableBalance { get; init; }

    /// <summary>Gets the overdue receivables.</summary>
    public decimal? OverdueReceivablesBalance { get; init; }

    /// <summary>Gets the accounts payable.</summary>
    public decimal? AccountsPayableBalance { get; init; }

    /// <summary>Gets the value of the inventory.</summary>
    public decimal? InventoryValuationBalance { get; init; }

    /// <summary>Gets the cash and bank balance.</summary>
    public decimal? CashAndBankBalance { get; init; }

    /// <summary>Gets the credit sales of the month.</summary>
    public decimal? CreditSalesPeriod { get; init; }

    /// <summary>Gets the credit purchases of the month.</summary>
    public decimal? CreditPurchasesPeriod { get; init; }

    /// <summary>Gets the cost of goods sold of the month.</summary>
    public decimal? CogsPeriod { get; init; }
}
